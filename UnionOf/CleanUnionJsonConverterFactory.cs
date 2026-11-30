using System;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
#nullable enable

namespace UnionOf;

public sealed class CleanUnionJsonConverterFactory : JsonConverterFactory
{
    public override bool CanConvert(Type typeToConvert) =>
        typeToConvert.IsValueType &&
        typeof(IUnionOf).IsAssignableFrom(typeToConvert);

    public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
    {
        var converterType = typeof(CleanUnionJsonConverter<>).MakeGenericType(typeToConvert);
        return (JsonConverter)Activator.CreateInstance(converterType)!;
    }

    private sealed class CleanUnionJsonConverter<TUnion> : JsonConverter<TUnion> where TUnion : struct, IUnionOf
    {
        private static readonly (Type Type, ConstructorInfo? Ctor)[] Cases = BuildCases();

        private static (Type Type, ConstructorInfo? Ctor)[] BuildCases()
        {
            var type = typeof(TUnion);

            // Busca la interfaz IUnionOf<T0, T1, ...> implementada por el struct (sirve para genéricos y tipos concretos como IntOrString)
            var unionInterface = type.GetInterfaces()
                .FirstOrDefault(i => i.IsGenericType && i.Name.StartsWith("IUnionOf`", StringComparison.Ordinal));

            if (unionInterface is null)
                return [];

            var caseTypes = unionInterface.GetGenericArguments();
            var result = new (Type, ConstructorInfo?)[caseTypes.Length];

            for (int i = 0; i < caseTypes.Length; i++)
            {
                var caseType = caseTypes[i];
                // Busca primero constructor exacto (ej. Ctor(string) o Ctor(int)),
                // y si es ValueType y no existe, busca Ctor(Nullable<T>) (ej. Ctor(int?)) generado por el Source Generator anterior
                var ctor = type.GetConstructor([caseType]);
                if (ctor is null && caseType.IsValueType)
                {
                    var nullableType = typeof(Nullable<>).MakeGenericType(caseType);
                    ctor = type.GetConstructor([nullableType]);
                }

                result[i] = (caseType, ctor);
            }

            return result;
        }

        public override TUnion Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Null)
                return CreateDefault();

            if (reader.TokenType != JsonTokenType.StartObject)
                throw new JsonException();

            int caseIndex = -1;
            JsonElement? valueElement = null;

            while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
            {
                if (reader.TokenType != JsonTokenType.PropertyName)
                    throw new JsonException();

                string prop = reader.GetString()!;
                reader.Read();

                if (prop == "$case")
                    caseIndex = reader.GetInt32();
                else if (prop == "$value")
                    valueElement = JsonElement.ParseValue(ref reader);
                else
                    reader.Skip();
            }

            if (caseIndex < 0 || caseIndex >= Cases.Length || valueElement is null)
                return CreateDefault();

            var (targetType, ctor) = Cases[caseIndex];
            var deserialized = valueElement.Value.Deserialize(targetType, options);

            return deserialized is not null && ctor is not null
                ? (TUnion)ctor.Invoke([deserialized])
                : CreateDefault();
        }

        public override void Write(Utf8JsonWriter writer, TUnion value, JsonSerializerOptions options)
        {
            var inner = value.Value;
            if (inner is null)
            {
                writer.WriteNullValue();
                return;
            }

            int index = Array.FindIndex(Cases, c => c.Type.IsInstanceOfType(inner));
            writer.WriteStartObject();
            writer.WriteNumber("$case", index);
            writer.WritePropertyName("$value");
            JsonSerializer.Serialize(writer, inner, inner.GetType(), options);
            writer.WriteEndObject();
        }

        private static TUnion CreateDefault()
        {
            if (typeof(TUnion).IsGenericType && typeof(TUnion).GetGenericTypeDefinition() == typeof(Optional<>))
            {
                var emptyCtor = typeof(TUnion).GetConstructor([typeof(Empty)]);
                if (emptyCtor is not null)
                    return (TUnion)emptyCtor.Invoke([Empty.Default]);
            }

            return default;
        }
    }
}