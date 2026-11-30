using System;
#nullable disable

namespace UnionOf;

#if NET11_0_OR_GREATER

[System.Text.Json.Serialization.JsonConverter(typeof(CleanUnionJsonConverterFactory))]
public readonly union UnionOf<T0, T1>(T0, T1) : IUnionOf<T0, T1>
{
    [Obsolete("Only for serializer", true)]
    public UnionOf() : this((T0)default) { }
    public object ParseNull() => throw new InvalidCastException("Null not allowed");

    public T0 ValueT0 { get => Value is T0 v ? v : default; init { if (value != null) this = new(value); } }
    public static UnionOf<T0, T1> Create(T0 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T0(UnionOf<T0, T1> s) => s.Value is T0 v ? v : throw new InvalidCastException();

    public T1 ValueT1 { get => Value is T1 v ? v : default; init { if (value != null) this = new(value); } }
    public static UnionOf<T0, T1> Create(T1 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T1(UnionOf<T0, T1> s) => s.Value is T1 v ? v : throw new InvalidCastException();
}

[System.Text.Json.Serialization.JsonConverter(typeof(CleanUnionJsonConverterFactory))]
public readonly union UnionOf<T0, T1, T2>(T0, T1, T2) : IUnionOf<T0, T1, T2>
{
    [Obsolete("Only for serializer", true)]
    public UnionOf() : this((T0)default) { }
    public object ParseNull() => throw new InvalidCastException("Null not allowed");

    public T0 ValueT0 { get => Value is T0 v ? v : default; init { if (value != null) this = new(value); } }
    public static UnionOf<T0, T1, T2> Create(T0 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T0(UnionOf<T0, T1, T2> s) => s.Value is T0 v ? v : throw new InvalidCastException();

    public T1 ValueT1 { get => Value is T1 v ? v : default; init { if (value != null) this = new(value); } }
    public static UnionOf<T0, T1, T2> Create(T1 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T1(UnionOf<T0, T1, T2> s) => s.Value is T1 v ? v : throw new InvalidCastException();

    public T2 ValueT2 { get => Value is T2 v ? v : default; init { if (value != null) this = new(value); } }
    public static UnionOf<T0, T1, T2> Create(T2 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T2(UnionOf<T0, T1, T2> s) => s.Value is T2 v ? v : throw new InvalidCastException();
}

[System.Text.Json.Serialization.JsonConverter(typeof(CleanUnionJsonConverterFactory))]
public readonly union UnionOf<T0, T1, T2, T3>(T0, T1, T2, T3) : IUnionOf<T0, T1, T2, T3>
{
    [Obsolete("Only for serializer", true)]
    public UnionOf() : this((T0)default) { }
    public object ParseNull() => throw new InvalidCastException("Null not allowed");

    public T0 ValueT0 { get => Value is T0 v ? v : default; init { if (value != null) this = new(value); } }
    public static UnionOf<T0, T1, T2, T3> Create(T0 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T0(UnionOf<T0, T1, T2, T3> s) => s.Value is T0 v ? v : throw new InvalidCastException();

    public T1 ValueT1 { get => Value is T1 v ? v : default; init { if (value != null) this = new(value); } }
    public static UnionOf<T0, T1, T2, T3> Create(T1 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T1(UnionOf<T0, T1, T2, T3> s) => s.Value is T1 v ? v : throw new InvalidCastException();

    public T2 ValueT2 { get => Value is T2 v ? v : default; init { if (value != null) this = new(value); } }
    public static UnionOf<T0, T1, T2, T3> Create(T2 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T2(UnionOf<T0, T1, T2, T3> s) => s.Value is T2 v ? v : throw new InvalidCastException();

    public T3 ValueT3 { get => Value is T3 v ? v : default; init { if (value != null) this = new(value); } }
    public static UnionOf<T0, T1, T2, T3> Create(T3 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T3(UnionOf<T0, T1, T2, T3> s) => s.Value is T3 v ? v : throw new InvalidCastException();
}

[System.Text.Json.Serialization.JsonConverter(typeof(CleanUnionJsonConverterFactory))]
public readonly union UnionOf<T0, T1, T2, T3, T4>(T0, T1, T2, T3, T4) : IUnionOf<T0, T1, T2, T3, T4>
{
    [Obsolete("Only for serializer", true)]
    public UnionOf() : this((T0)default) { }
    public object ParseNull() => throw new InvalidCastException("Null not allowed");

    public T0 ValueT0 { get => Value is T0 v ? v : default; init { if (value != null) this = new(value); } }
    public static UnionOf<T0, T1, T2, T3, T4> Create(T0 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T0(UnionOf<T0, T1, T2, T3, T4> s) => s.Value is T0 v ? v : throw new InvalidCastException();

    public T1 ValueT1 { get => Value is T1 v ? v : default; init { if (value != null) this = new(value); } }
    public static UnionOf<T0, T1, T2, T3, T4> Create(T1 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T1(UnionOf<T0, T1, T2, T3, T4> s) => s.Value is T1 v ? v : throw new InvalidCastException();

    public T2 ValueT2 { get => Value is T2 v ? v : default; init { if (value != null) this = new(value); } }
    public static UnionOf<T0, T1, T2, T3, T4> Create(T2 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T2(UnionOf<T0, T1, T2, T3, T4> s) => s.Value is T2 v ? v : throw new InvalidCastException();

    public T3 ValueT3 { get => Value is T3 v ? v : default; init { if (value != null) this = new(value); } }
    public static UnionOf<T0, T1, T2, T3, T4> Create(T3 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T3(UnionOf<T0, T1, T2, T3, T4> s) => s.Value is T3 v ? v : throw new InvalidCastException();

    public T4 ValueT4 { get => Value is T4 v ? v : default; init { if (value != null) this = new(value); } }
    public static UnionOf<T0, T1, T2, T3, T4> Create(T4 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T4(UnionOf<T0, T1, T2, T3, T4> s) => s.Value is T4 v ? v : throw new InvalidCastException();
}

[System.Text.Json.Serialization.JsonConverter(typeof(CleanUnionJsonConverterFactory))]
public readonly union UnionOf<T0, T1, T2, T3, T4, T5>(T0, T1, T2, T3, T4, T5) : IUnionOf<T0, T1, T2, T3, T4, T5>
{
    [Obsolete("Only for serializer", true)]
    public UnionOf() : this((T0)default) { }
    public object ParseNull() => throw new InvalidCastException("Null not allowed");

    public T0 ValueT0 { get => Value is T0 v ? v : default; init { if (value != null) this = new(value); } }
    public static UnionOf<T0, T1, T2, T3, T4, T5> Create(T0 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T0(UnionOf<T0, T1, T2, T3, T4, T5> s) => s.Value is T0 v ? v : throw new InvalidCastException();

    public T1 ValueT1 { get => Value is T1 v ? v : default; init { if (value != null) this = new(value); } }
    public static UnionOf<T0, T1, T2, T3, T4, T5> Create(T1 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T1(UnionOf<T0, T1, T2, T3, T4, T5> s) => s.Value is T1 v ? v : throw new InvalidCastException();

    public T2 ValueT2 { get => Value is T2 v ? v : default; init { if (value != null) this = new(value); } }
    public static UnionOf<T0, T1, T2, T3, T4, T5> Create(T2 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T2(UnionOf<T0, T1, T2, T3, T4, T5> s) => s.Value is T2 v ? v : throw new InvalidCastException();

    public T3 ValueT3 { get => Value is T3 v ? v : default; init { if (value != null) this = new(value); } }
    public static UnionOf<T0, T1, T2, T3, T4, T5> Create(T3 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T3(UnionOf<T0, T1, T2, T3, T4, T5> s) => s.Value is T3 v ? v : throw new InvalidCastException();

    public T4 ValueT4 { get => Value is T4 v ? v : default; init { if (value != null) this = new(value); } }
    public static UnionOf<T0, T1, T2, T3, T4, T5> Create(T4 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T4(UnionOf<T0, T1, T2, T3, T4, T5> s) => s.Value is T4 v ? v : throw new InvalidCastException();

    public T5 ValueT5 { get => Value is T5 v ? v : default; init { if (value != null) this = new(value); } }
    public static UnionOf<T0, T1, T2, T3, T4, T5> Create(T5 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T5(UnionOf<T0, T1, T2, T3, T4, T5> s) => s.Value is T5 v ? v : throw new InvalidCastException();
}

[System.Text.Json.Serialization.JsonConverter(typeof(CleanUnionJsonConverterFactory))]
public readonly union UnionOf<T0, T1, T2, T3, T4, T5, T6>(T0, T1, T2, T3, T4, T5, T6) : IUnionOf<T0, T1, T2, T3, T4, T5, T6>
{
    [Obsolete("Only for serializer", true)]
    public UnionOf() : this((T0)default) { }
    public object ParseNull() => throw new InvalidCastException("Null not allowed");

    public T0 ValueT0 { get => Value is T0 v ? v : default; init { if (value != null) this = new(value); } }
    public static UnionOf<T0, T1, T2, T3, T4, T5, T6> Create(T0 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T0(UnionOf<T0, T1, T2, T3, T4, T5, T6> s) => s.Value is T0 v ? v : throw new InvalidCastException();

    public T1 ValueT1 { get => Value is T1 v ? v : default; init { if (value != null) this = new(value); } }
    public static UnionOf<T0, T1, T2, T3, T4, T5, T6> Create(T1 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T1(UnionOf<T0, T1, T2, T3, T4, T5, T6> s) => s.Value is T1 v ? v : throw new InvalidCastException();

    public T2 ValueT2 { get => Value is T2 v ? v : default; init { if (value != null) this = new(value); } }
    public static UnionOf<T0, T1, T2, T3, T4, T5, T6> Create(T2 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T2(UnionOf<T0, T1, T2, T3, T4, T5, T6> s) => s.Value is T2 v ? v : throw new InvalidCastException();

    public T3 ValueT3 { get => Value is T3 v ? v : default; init { if (value != null) this = new(value); } }
    public static UnionOf<T0, T1, T2, T3, T4, T5, T6> Create(T3 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T3(UnionOf<T0, T1, T2, T3, T4, T5, T6> s) => s.Value is T3 v ? v : throw new InvalidCastException();

    public T4 ValueT4 { get => Value is T4 v ? v : default; init { if (value != null) this = new(value); } }
    public static UnionOf<T0, T1, T2, T3, T4, T5, T6> Create(T4 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T4(UnionOf<T0, T1, T2, T3, T4, T5, T6> s) => s.Value is T4 v ? v : throw new InvalidCastException();

    public T5 ValueT5 { get => Value is T5 v ? v : default; init { if (value != null) this = new(value); } }
    public static UnionOf<T0, T1, T2, T3, T4, T5, T6> Create(T5 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T5(UnionOf<T0, T1, T2, T3, T4, T5, T6> s) => s.Value is T5 v ? v : throw new InvalidCastException();

    public T6 ValueT6 { get => Value is T6 v ? v : default; init { if (value != null) this = new(value); } }
    public static UnionOf<T0, T1, T2, T3, T4, T5, T6> Create(T6 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T6(UnionOf<T0, T1, T2, T3, T4, T5, T6> s) => s.Value is T6 v ? v : throw new InvalidCastException();
}

[System.Text.Json.Serialization.JsonConverter(typeof(CleanUnionJsonConverterFactory))]
public readonly union UnionOf<T0, T1, T2, T3, T4, T5, T6, T7>(T0, T1, T2, T3, T4, T5, T6, T7) : IUnionOf<T0, T1, T2, T3, T4, T5, T6, T7>
{
    [Obsolete("Only for serializer", true)]
    public UnionOf() : this((T0)default) { }
    public object ParseNull() => throw new InvalidCastException("Null not allowed");

    public T0 ValueT0 { get => Value is T0 v ? v : default; init { if (value != null) this = new(value); } }
    public static UnionOf<T0, T1, T2, T3, T4, T5, T6, T7> Create(T0 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T0(UnionOf<T0, T1, T2, T3, T4, T5, T6, T7> s) => s.Value is T0 v ? v : throw new InvalidCastException();

    public T1 ValueT1 { get => Value is T1 v ? v : default; init { if (value != null) this = new(value); } }
    public static UnionOf<T0, T1, T2, T3, T4, T5, T6, T7> Create(T1 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T1(UnionOf<T0, T1, T2, T3, T4, T5, T6, T7> s) => s.Value is T1 v ? v : throw new InvalidCastException();

    public T2 ValueT2 { get => Value is T2 v ? v : default; init { if (value != null) this = new(value); } }
    public static UnionOf<T0, T1, T2, T3, T4, T5, T6, T7> Create(T2 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T2(UnionOf<T0, T1, T2, T3, T4, T5, T6, T7> s) => s.Value is T2 v ? v : throw new InvalidCastException();

    public T3 ValueT3 { get => Value is T3 v ? v : default; init { if (value != null) this = new(value); } }
    public static UnionOf<T0, T1, T2, T3, T4, T5, T6, T7> Create(T3 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T3(UnionOf<T0, T1, T2, T3, T4, T5, T6, T7> s) => s.Value is T3 v ? v : throw new InvalidCastException();

    public T4 ValueT4 { get => Value is T4 v ? v : default; init { if (value != null) this = new(value); } }
    public static UnionOf<T0, T1, T2, T3, T4, T5, T6, T7> Create(T4 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T4(UnionOf<T0, T1, T2, T3, T4, T5, T6, T7> s) => s.Value is T4 v ? v : throw new InvalidCastException();

    public T5 ValueT5 { get => Value is T5 v ? v : default; init { if (value != null) this = new(value); } }
    public static UnionOf<T0, T1, T2, T3, T4, T5, T6, T7> Create(T5 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T5(UnionOf<T0, T1, T2, T3, T4, T5, T6, T7> s) => s.Value is T5 v ? v : throw new InvalidCastException();

    public T6 ValueT6 { get => Value is T6 v ? v : default; init { if (value != null) this = new(value); } }
    public static UnionOf<T0, T1, T2, T3, T4, T5, T6, T7> Create(T6 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T6(UnionOf<T0, T1, T2, T3, T4, T5, T6, T7> s) => s.Value is T6 v ? v : throw new InvalidCastException();

    public T7 ValueT7 { get => Value is T7 v ? v : default; init { if (value != null) this = new(value); } }
    public static UnionOf<T0, T1, T2, T3, T4, T5, T6, T7> Create(T7 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T7(UnionOf<T0, T1, T2, T3, T4, T5, T6, T7> s) => s.Value is T7 v ? v : throw new InvalidCastException();
}

[System.Text.Json.Serialization.JsonConverter(typeof(CleanUnionJsonConverterFactory))]
public readonly union UnionOf<T0, T1, T2, T3, T4, T5, T6, T7, T8>(T0, T1, T2, T3, T4, T5, T6, T7, T8) : IUnionOf<T0, T1, T2, T3, T4, T5, T6, T7, T8>
{
    [Obsolete("Only for serializer", true)]
    public UnionOf() : this((T0)default) { }
    public object ParseNull() => throw new InvalidCastException("Null not allowed");

    public T0 ValueT0 { get => Value is T0 v ? v : default; init { if (value != null) this = new(value); } }
    public static UnionOf<T0, T1, T2, T3, T4, T5, T6, T7, T8> Create(T0 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T0(UnionOf<T0, T1, T2, T3, T4, T5, T6, T7, T8> s) => s.Value is T0 v ? v : throw new InvalidCastException();

    public T1 ValueT1 { get => Value is T1 v ? v : default; init { if (value != null) this = new(value); } }
    public static UnionOf<T0, T1, T2, T3, T4, T5, T6, T7, T8> Create(T1 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T1(UnionOf<T0, T1, T2, T3, T4, T5, T6, T7, T8> s) => s.Value is T1 v ? v : throw new InvalidCastException();

    public T2 ValueT2 { get => Value is T2 v ? v : default; init { if (value != null) this = new(value); } }
    public static UnionOf<T0, T1, T2, T3, T4, T5, T6, T7, T8> Create(T2 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T2(UnionOf<T0, T1, T2, T3, T4, T5, T6, T7, T8> s) => s.Value is T2 v ? v : throw new InvalidCastException();

    public T3 ValueT3 { get => Value is T3 v ? v : default; init { if (value != null) this = new(value); } }
    public static UnionOf<T0, T1, T2, T3, T4, T5, T6, T7, T8> Create(T3 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T3(UnionOf<T0, T1, T2, T3, T4, T5, T6, T7, T8> s) => s.Value is T3 v ? v : throw new InvalidCastException();

    public T4 ValueT4 { get => Value is T4 v ? v : default; init { if (value != null) this = new(value); } }
    public static UnionOf<T0, T1, T2, T3, T4, T5, T6, T7, T8> Create(T4 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T4(UnionOf<T0, T1, T2, T3, T4, T5, T6, T7, T8> s) => s.Value is T4 v ? v : throw new InvalidCastException();

    public T5 ValueT5 { get => Value is T5 v ? v : default; init { if (value != null) this = new(value); } }
    public static UnionOf<T0, T1, T2, T3, T4, T5, T6, T7, T8> Create(T5 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T5(UnionOf<T0, T1, T2, T3, T4, T5, T6, T7, T8> s) => s.Value is T5 v ? v : throw new InvalidCastException();

    public T6 ValueT6 { get => Value is T6 v ? v : default; init { if (value != null) this = new(value); } }
    public static UnionOf<T0, T1, T2, T3, T4, T5, T6, T7, T8> Create(T6 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T6(UnionOf<T0, T1, T2, T3, T4, T5, T6, T7, T8> s) => s.Value is T6 v ? v : throw new InvalidCastException();

    public T7 ValueT7 { get => Value is T7 v ? v : default; init { if (value != null) this = new(value); } }
    public static UnionOf<T0, T1, T2, T3, T4, T5, T6, T7, T8> Create(T7 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T7(UnionOf<T0, T1, T2, T3, T4, T5, T6, T7, T8> s) => s.Value is T7 v ? v : throw new InvalidCastException();

    public T8 ValueT8 { get => Value is T8 v ? v : default; init { if (value != null) this = new(value); } }
    public static UnionOf<T0, T1, T2, T3, T4, T5, T6, T7, T8> Create(T8 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T8(UnionOf<T0, T1, T2, T3, T4, T5, T6, T7, T8> s) => s.Value is T8 v ? v : throw new InvalidCastException();
}

#else

[UnionOf]
public readonly partial struct UnionOf<T0, T1> : IUnionOf<T0, T1>
{
}

[UnionOf]
public readonly partial struct UnionOf<T0, T1, T2> : IUnionOf<T0, T1, T2>
{
}

[UnionOf]
public readonly partial struct UnionOf<T0, T1, T2, T3> : IUnionOf<T0, T1, T2, T3>
{
}

[UnionOf]
public readonly partial struct UnionOf<T0, T1, T2, T3, T4> : IUnionOf<T0, T1, T2, T3, T4>
{
}

[UnionOf]
public readonly partial struct UnionOf<T0, T1, T2, T3, T4, T5> : IUnionOf<T0, T1, T2, T3, T4, T5>
{
}

[UnionOf]
public readonly partial struct UnionOf<T0, T1, T2, T3, T4, T5, T6> : IUnionOf<T0, T1, T2, T3, T4, T5, T6>
{
}

[UnionOf]
public readonly partial struct UnionOf<T0, T1, T2, T3, T4, T5, T6, T7> : IUnionOf<T0, T1, T2, T3, T4, T5, T6, T7>
{
}

[UnionOf]
public readonly partial struct UnionOf<T0, T1, T2, T3, T4, T5, T6, T7, T8> : IUnionOf<T0, T1, T2, T3, T4, T5, T6, T7, T8>
{
}

#endif

public static class UnionOfExtensions
{
    public static bool Is<T>(this IUnionOf union, out T value)
    {
        if (union.Value is T result)
        {
            value = result;
            return true;
        }
        value = default!;
        return false;
    }
}