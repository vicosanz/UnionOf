using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
#nullable disable

namespace UnionOf;

public interface IErrOr : IUnionOf
{
    Exception ValueException { get; }
}

//Predefined ErrOr type
/// <summary>
/// UnionOf a type with an exception
/// </summary>
/// <typeparam name="T0">Type of valid value</typeparam>
#if NET11_0_OR_GREATER
[System.Text.Json.Serialization.JsonConverter(typeof(CleanUnionJsonConverterFactory))]
public union ErrOr<T0>(T0, Exception) : IUnionOf<T0, Exception>, IErrOr
{
    [Obsolete("Only for serializer", true)]
    public ErrOr() : this((T0)default) { }
    public readonly object ParseNull() => throw new InvalidCastException("Null not allowed");

    public readonly T0 ValueT0 { get => Value is T0 v ? v : default; init { if (value != null) this = new(value); } }
    public static ErrOr<T0> Create(T0 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T0(ErrOr<T0> s) => s.Value is T0 v ? v : throw new InvalidCastException();

    public readonly Exception ValueException { get => Value is Exception v ? v : default; init { if (value != null) this = new(value); } }
    public readonly Exception ValueT1 { get => ValueException; init => ValueException = value; }
    public static ErrOr<T0> Create(Exception value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator Exception(ErrOr<T0> s) => s.Value is Exception v ? v : throw new InvalidCastException();
}
#else
[UnionOf]
public readonly partial struct ErrOr<T0> : IUnionOf<T0, Exception>, IErrOr
{
}
#endif

/// <summary>
/// UnionOf valid types with an exception
/// </summary>
/// <typeparam name="T0">Type of valid value</typeparam>
/// <typeparam name="T1">Type of valid value</typeparam>
#if NET11_0_OR_GREATER
[System.Text.Json.Serialization.JsonConverter(typeof(CleanUnionJsonConverterFactory))]
public union ErrOr<T0, T1>(T0, T1, Exception) : IUnionOf<T0, T1, Exception>, IErrOr
#else
[UnionOf]
public readonly partial struct ErrOr<T0, T1> : IUnionOf<T0, T1, Exception>, IErrOr
#endif
{
#if NET11_0_OR_GREATER
    [Obsolete("Only for serializer", true)]
    public ErrOr() : this((T0)default) { }
    public readonly object ParseNull() => throw new InvalidCastException("Null not allowed");

    public readonly T0 ValueT0 { get => Value is T0 v ? v : default; init { if (value != null) this = new(value); } }
    public static ErrOr<T0, T1> Create(T0 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T0(ErrOr<T0, T1> s) => s.Value is T0 v ? v : throw new InvalidCastException();

    public readonly T1 ValueT1 { get => Value is T1 v ? v : default; init { if (value != null) this = new(value); } }
    public static ErrOr<T0, T1> Create(T1 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T1(ErrOr<T0, T1> s) => s.Value is T1 v ? v : throw new InvalidCastException();

    public readonly Exception ValueException { get => Value is Exception v ? v : default; init { if (value != null) this = new(value); } }
    public readonly Exception ValueT2 { get => ValueException; init => ValueException = value; }
    public static ErrOr<T0, T1> Create(Exception value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator Exception(ErrOr<T0, T1> s) => s.Value is Exception v ? v : throw new InvalidCastException();
#endif

    /// <summary>
    /// Get Inner type using a predicate
    /// </summary>
    public readonly TResult Match<TResult>(Func<T0, TResult> mapT0, Func<T1, TResult> mapT1, Func<Exception, TResult> mapError) => Value switch
    {
        Exception error => mapError(error),
        T0 valueT0 => mapT0(valueT0),
        T1 valueT1 => mapT1(valueT1),
        _ => throw new InvalidCastException()
    };
}

/// <summary>
/// UnionOf valid types with an exception
/// </summary>
#if NET11_0_OR_GREATER
[System.Text.Json.Serialization.JsonConverter(typeof(CleanUnionJsonConverterFactory))]
public union ErrOr<T0, T1, T2>(T0, T1, T2, Exception) : IUnionOf<T0, T1, T2, Exception>, IErrOr
#else
[UnionOf]
public readonly partial struct ErrOr<T0, T1, T2> : IUnionOf<T0, T1, T2, Exception>, IErrOr
#endif
{
#if NET11_0_OR_GREATER
    [Obsolete("Only for serializer", true)]
    public ErrOr() : this((T0)default) { }
    public readonly object ParseNull() => throw new InvalidCastException("Null not allowed");

    public readonly T0 ValueT0 { get => Value is T0 v ? v : default; init { if (value != null) this = new(value); } }
    public static ErrOr<T0, T1, T2> Create(T0 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T0(ErrOr<T0, T1, T2> s) => s.Value is T0 v ? v : throw new InvalidCastException();

    public readonly T1 ValueT1 { get => Value is T1 v ? v : default; init { if (value != null) this = new(value); } }
    public static ErrOr<T0, T1, T2> Create(T1 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T1(ErrOr<T0, T1, T2> s) => s.Value is T1 v ? v : throw new InvalidCastException();

    public readonly T2 ValueT2 { get => Value is T2 v ? v : default; init { if (value != null) this = new(value); } }
    public static ErrOr<T0, T1, T2> Create(T2 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T2(ErrOr<T0, T1, T2> s) => s.Value is T2 v ? v : throw new InvalidCastException();

    public Exception ValueException { get => Value is Exception v ? v : default; init { if (value != null) this = new(value); } }
    public Exception ValueT3 { get => ValueException; init => ValueException = value; }
    public static ErrOr<T0, T1, T2> Create(Exception value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator Exception(ErrOr<T0, T1, T2> s) => s.Value is Exception v ? v : throw new InvalidCastException();
#endif

    /// <summary>
    /// Get Inner type using a predicate
    /// </summary>
    public readonly TResult Match<TResult>(Func<T0, TResult> mapT0, Func<T1, TResult> mapT1, Func<T2, TResult> mapT2,
        Func<Exception, TResult> mapError) => Value switch
        {
            Exception error => mapError(error),
            T0 valueT0 => mapT0(valueT0),
            T1 valueT1 => mapT1(valueT1),
            T2 valueT2 => mapT2(valueT2),
            _ => throw new InvalidCastException()
        };
}

/// <summary>
/// UnionOf valid types with an exception
/// </summary>
#if NET11_0_OR_GREATER
[System.Text.Json.Serialization.JsonConverter(typeof(CleanUnionJsonConverterFactory))]
public union ErrOr<T0, T1, T2, T3>(T0, T1, T2, T3, Exception) : IUnionOf<T0, T1, T2, T3, Exception>, IErrOr
#else
[UnionOf]
public readonly partial struct ErrOr<T0, T1, T2, T3> : IUnionOf<T0, T1, T2, T3, Exception>, IErrOr
#endif
{
#if NET11_0_OR_GREATER
    [Obsolete("Only for serializer", true)]
    public ErrOr() : this((T0)default) { }
    public readonly object ParseNull() => throw new InvalidCastException("Null not allowed");

    public readonly T0 ValueT0 { get => Value is T0 v ? v : default; init { if (value != null) this = new(value); } }
    public static ErrOr<T0, T1, T2, T3> Create(T0 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T0(ErrOr<T0, T1, T2, T3> s) => s.Value is T0 v ? v : throw new InvalidCastException();

    public readonly T1 ValueT1 { get => Value is T1 v ? v : default; init { if (value != null) this = new(value); } }
    public static ErrOr<T0, T1, T2, T3> Create(T1 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T1(ErrOr<T0, T1, T2, T3> s) => s.Value is T1 v ? v : throw new InvalidCastException();

    public readonly T2 ValueT2 { get => Value is T2 v ? v : default; init { if (value != null) this = new(value); } }
    public static ErrOr<T0, T1, T2, T3> Create(T2 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T2(ErrOr<T0, T1, T2, T3> s) => s.Value is T2 v ? v : throw new InvalidCastException();

    public readonly T3 ValueT3 { get => Value is T3 v ? v : default; init { if (value != null) this = new(value); } }
    public static ErrOr<T0, T1, T2, T3> Create(T3 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T3(ErrOr<T0, T1, T2, T3> s) => s.Value is T3 v ? v : throw new InvalidCastException();

    public Exception ValueException { get => Value is Exception v ? v : default; init { if (value != null) this = new(value); } }
    public Exception ValueT4 { get => ValueException; init => ValueException = value; }
    public static ErrOr<T0, T1, T2, T3> Create(Exception value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator Exception(ErrOr<T0, T1, T2, T3> s) => s.Value is Exception v ? v : throw new InvalidCastException();
#endif

    /// <summary>
    /// Get Inner type using a predicate
    /// </summary>
    public readonly TResult Match<TResult>(Func<T0, TResult> mapT0, Func<T1, TResult> mapT1, Func<T2, TResult> mapT2,
        Func<T3, TResult> mapT3, Func<Exception, TResult> mapError) => Value switch
        {
            Exception error => mapError(error),
            T0 valueT0 => mapT0(valueT0),
            T1 valueT1 => mapT1(valueT1),
            T2 valueT2 => mapT2(valueT2),
            T3 valueT3 => mapT3(valueT3),
            _ => throw new InvalidCastException()
        };
}

/// <summary>
/// UnionOf valid types with an exception
/// </summary>
#if NET11_0_OR_GREATER
[System.Text.Json.Serialization.JsonConverter(typeof(CleanUnionJsonConverterFactory))]
public union ErrOr<T0, T1, T2, T3, T4>(T0, T1, T2, T3, T4, Exception) : IUnionOf<T0, T1, T2, T3, T4, Exception>, IErrOr
#else
[UnionOf]
public readonly partial struct ErrOr<T0, T1, T2, T3, T4> : IUnionOf<T0, T1, T2, T3, T4, Exception>, IErrOr
#endif
{
#if NET11_0_OR_GREATER
    [Obsolete("Only for serializer", true)]
    public ErrOr() : this((T0)default) { }
    public readonly object ParseNull() => throw new InvalidCastException("Null not allowed");

    public readonly T0 ValueT0 { get => Value is T0 v ? v : default; init { if (value != null) this = new(value); } }
    public static ErrOr<T0, T1, T2, T3, T4> Create(T0 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T0(ErrOr<T0, T1, T2, T3, T4> s) => s.Value is T0 v ? v : throw new InvalidCastException();

    public readonly T1 ValueT1 { get => Value is T1 v ? v : default; init { if (value != null) this = new(value); } }
    public static ErrOr<T0, T1, T2, T3, T4> Create(T1 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T1(ErrOr<T0, T1, T2, T3, T4> s) => s.Value is T1 v ? v : throw new InvalidCastException();

    public readonly T2 ValueT2 { get => Value is T2 v ? v : default; init { if (value != null) this = new(value); } }
    public static ErrOr<T0, T1, T2, T3, T4> Create(T2 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T2(ErrOr<T0, T1, T2, T3, T4> s) => s.Value is T2 v ? v : throw new InvalidCastException();

    public readonly T3 ValueT3 { get => Value is T3 v ? v : default; init { if (value != null) this = new(value); } }
    public static ErrOr<T0, T1, T2, T3, T4> Create(T3 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T3(ErrOr<T0, T1, T2, T3, T4> s) => s.Value is T3 v ? v : throw new InvalidCastException();

    public readonly T4 ValueT4 { get => Value is T4 v ? v : default; init { if (value != null) this = new(value); } }
    public static ErrOr<T0, T1, T2, T3, T4> Create(T4 value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator T4(ErrOr<T0, T1, T2, T3, T4> s) => s.Value is T4 v ? v : throw new InvalidCastException();

    public readonly Exception ValueException { get => Value is Exception v ? v : default; init { if (value != null) this = new(value); } }
    public readonly Exception ValueT5 { get => ValueException; init => ValueException = value; }
    public static ErrOr<T0, T1, T2, T3, T4> Create(Exception value) => value is not null ? new(value) : throw new InvalidCastException("Null not allowed");
    public static explicit operator Exception(ErrOr<T0, T1, T2, T3, T4> s) => s.Value is Exception v ? v : throw new InvalidCastException();
#endif

    /// <summary>
    /// Get Inner type using a predicate
    /// </summary>
    public readonly TResult Match<TResult>(Func<T0, TResult> mapT0, Func<T1, TResult> mapT1, Func<T2, TResult> mapT2,
        Func<T3, TResult> mapT3, Func<T4, TResult> mapT4, Func<Exception, TResult> mapError) => Value switch
        {
            Exception error => mapError(error),
            T0 valueT0 => mapT0(valueT0),
            T1 valueT1 => mapT1(valueT1),
            T2 valueT2 => mapT2(valueT2),
            T3 valueT3 => mapT3(valueT3),
            T4 valueT4 => mapT4(valueT4),
            _ => throw new InvalidCastException()
        };
}

public static class ErrOr
{
    /// <summary>
    /// True if this UnionOf has an exception type as value
    /// </summary>
    public static bool IsFail(this IErrOr value) => value.Value is Exception;

    /// <summary>
    /// True if this UnionOf has an exception type as value
    /// </summary>
    public static bool IsFail(this IErrOr value, out Exception exception)
    {
        exception = default;
        if (value.Value is not Exception ex) return false;
        exception = ex;
        return true;
    }

    /// <summary>
    /// True if this UnionOf has not an exception type as value
    /// </summary>
    public static bool IsValid(this IErrOr value) => value.Value is not Exception;

    /// <summary>
    /// Create a new ErrOr with value wrapped
    /// </summary>
    public static ErrOr<T> Of<T>(T value) => new(value);

    /// <summary>
    /// Create a new ErrOr with an exception wrapped
    /// </summary>
    public static ErrOr<T> Fail<T>(Exception error) => new(error);

    public delegate ErrOr<T1> MapDelegate<T1>(T1 request);



        public delegate ErrOr<T1> MapDelegate<T1>(T1 request);
        public delegate Task<ErrOr<T1>> MapDelegateAsync<T1>(T1 request);

    public static ErrOr<T> Map<T>(this ErrOr<T> errOr, MapDelegate<T> map) =>
        errOr.Is(out T value) ? map(value) : errOr;
        // --- Helpers internos con captura segura de excepciones ---

        private static ErrOr<T> ExecuteSafe<T>(MapDelegate<T> step, T value)
        {
            try
            {
                return step(value);
            }
            catch (Exception ex)
            {
                return ex;
            }
        }

        private static async Task<ErrOr<T>> ExecuteSafeAsync<T>(MapDelegateAsync<T> step, T value)
        {
            try
            {
                return await step(value);
            }
            catch (Exception ex)
            {
                return ex;
            }
        }

        // --- Sobrecargas individuales ---

        public static ErrOr<T> Map<T>(this ErrOr<T> errOr, MapDelegate<T> map) =>
            errOr.Is(out T value) ? ExecuteSafe(map, value) : errOr;

    public static async Task<ErrOr<T>> MapAsync<T>(this Task<ErrOr<T>> errOr, MapDelegate<T> map) =>
        (await errOr).Map(map);

    public delegate Task<ErrOr<T>> MapDelegateAsync<T>(T request);
    public static async Task<ErrOr<T>> MapAsync<T>(this ErrOr<T> errOr, MapDelegateAsync<T> map) =>
        errOr.Is(out T value) ? await map(value) : errOr;
        public static async Task<ErrOr<T>> MapAsync<T>(this ErrOr<T> errOr, MapDelegateAsync<T> map) =>
            errOr.Is(out T value) ? await ExecuteSafeAsync(map, value) : errOr;

    public static async Task<ErrOr<T>> MapAsync<T>(this Task<ErrOr<T>> errOr, MapDelegateAsync<T> map) =>
        await (await errOr).MapAsync(map);

    public delegate void TapDelegate<T>(T request);
        // --- Sobrecargas agrupadas síncronas ---

#if NET9_0_OR_GREATER
    public static ErrOr<T> Map<T>(this ErrOr<T> errOr, params ReadOnlySpan<MapDelegate<T>> steps)
    {
        var current = errOr;
        foreach (var step in steps)
        {
            if (current.IsFail())
                break;

            if (current.Is(out T value))
                current = ExecuteSafe(step, value);
        }
        return current;
    }

    public static async Task<ErrOr<T>> MapAsync<T>(this Task<ErrOr<T>> errOr, params ReadOnlySpan<MapDelegate<T>> steps) =>
        (await errOr).Map(steps);
#else
        public static ErrOr<T> Map<T>(this ErrOr<T> errOr, params MapDelegate<T>[] steps)
        {
            var current = errOr;
            foreach (var step in steps)
            {
                if (current.IsFail())
                    break;

                if (current.Is(out T value))
                    current = ExecuteSafe(step, value);
            }
            return current;
        }

        public static async Task<ErrOr<T>> MapAsync<T>(this Task<ErrOr<T>> errOr, params MapDelegate<T>[] steps) =>
            (await errOr).Map(steps);
#endif

        // --- Sobrecargas agrupadas asíncronas ---

        public static async Task<ErrOr<T>> MapAsync<T>(this ErrOr<T> errOr, params MapDelegateAsync<T>[] steps)
        {
            var current = errOr;
            foreach (var step in steps)
            {
                if (current.IsFail())
                    break;

                if (current.Is(out T value))
                    current = await ExecuteSafeAsync(step, value);
            }
            return current;
        }

        public static async Task<ErrOr<T>> MapAsync<T>(this Task<ErrOr<T>> errOr, params MapDelegateAsync<T>[] steps) =>
            await (await errOr).MapAsync(steps);




        public static MapDelegateAsync<T> ToAsync<T>(MapDelegate<T> syncStep) =>
    request => Task.FromResult(syncStep(request));




        public delegate void TapDelegate<T>(T request);

    public static ErrOr<T> Tap<T>(this ErrOr<T> errOr, TapDelegate<T> tap)
    {
        if (errOr.Is(out T value)) tap(value);
        return errOr;
    }

    public static async Task<ErrOr<T>> TapAsync<T>(this Task<ErrOr<T>> errOr, TapDelegate<T> tap) =>
        (await errOr).Tap(tap);

    public delegate Task TapDelegateAsync<T>(T request);
    public static async Task<ErrOr<T>> TapAsync<T>(this ErrOr<T> errOr, TapDelegateAsync<T> tap)
    {
        if (errOr.Is(out T value)) await tap(value);
        return errOr;
    }

    public static async Task<ErrOr<T>> TapAsync<T>(this Task<ErrOr<T>> errOr, TapDelegateAsync<T> tap) =>
        await (await errOr).TapAsync(tap);

    public delegate ErrOr<TResponse> BindDelegate<TRequest, TResponse>(TRequest request);
    public static ErrOr<T2> Bind<T1, T2>(this ErrOr<T1> errOr, BindDelegate<T1, T2> bind) =>
        errOr.Is(out T1 value) ? bind(value) : errOr.ValueException;




        public delegate ErrOr<TResponse> BindDelegate<TRequest, TResponse>(TRequest request);
        public delegate Task<ErrOr<TResponse>> BindDelegateAsync<TRequest, TResponse>(TRequest request);

        // --- Helpers internos con captura segura de excepciones ---

        private static ErrOr<T2> ExecuteSafe<T1, T2>(BindDelegate<T1, T2> bind, T1 value)
        {
            try
            {
                return bind(value);
            }
            catch (Exception ex)
            {
                return ex;
            }
        }

        private static async Task<ErrOr<T2>> ExecuteSafeAsync<T1, T2>(BindDelegateAsync<T1, T2> bind, T1 value)
        {
            try
            {
                return await bind(value);
            }
            catch (Exception ex)
            {
                return ex;
            }
        }

        // --- Sobrecargas individuales (1 paso) ---

        public static ErrOr<T2> Bind<T1, T2>(this ErrOr<T1> errOr, BindDelegate<T1, T2> bind) =>
            errOr.Is(out T1 value) ? ExecuteSafe(bind, value) : errOr.ValueException;

    public static async Task<ErrOr<T2>> BindAsync<T1, T2>(this Task<ErrOr<T1>> errOr, BindDelegate<T1, T2> bind) =>
        (await errOr).Bind(bind);

    public delegate Task<ErrOr<TResponse>> BindDelegateAsync<TRequest, TResponse>(TRequest request);
    public static async Task<ErrOr<T2>> BindAsync<T1, T2>(this ErrOr<T1> errOr, BindDelegateAsync<T1, T2> bind) =>
        errOr.Is(out T1 value) ? await bind(value) : errOr.ValueException;
        public static async Task<ErrOr<T2>> BindAsync<T1, T2>(this ErrOr<T1> errOr, BindDelegateAsync<T1, T2> bind) =>
            errOr.Is(out T1 value) ? await ExecuteSafeAsync(bind, value) : errOr.ValueException;

    public static async Task<ErrOr<T2>> BindAsync<T1, T2>(this Task<ErrOr<T1>> errOr, BindDelegateAsync<T1, T2> bind) =>
        await (await errOr).BindAsync(bind);

    public delegate ErrOr<TResponse> TryBindDelegate<TResponse>();
    public static ErrOr<T2> TryBind<T1, T2>(this ErrOr<T1> errOr, BindDelegate<T1, T2> bind, TryBindDelegate<T2> @default = null)
    {
        try
        {
            return errOr.Bind(bind);
        }
        catch (Exception ex)
        {
            if (@default == null) return ex;
            return @default();
        }
    }
        // --- Sobrecargas agrupadas de 2 pasos (T1 -> T2 -> T3) ---

        public static ErrOr<T3> Bind<T1, T2, T3>(
            this ErrOr<T1> errOr,
            BindDelegate<T1, T2> bind1,
            BindDelegate<T2, T3> bind2)
        {
            if (!errOr.Is(out T1 v1)) return errOr.ValueException;

            var r2 = ExecuteSafe(bind1, v1);
            if (!r2.Is(out T2 v2)) return r2.ValueException;

            return ExecuteSafe(bind2, v2);
        }

        public static async Task<ErrOr<T3>> BindAsync<T1, T2, T3>(
            this Task<ErrOr<T1>> errOr,
            BindDelegate<T1, T2> bind1,
            BindDelegate<T2, T3> bind2) =>
            (await errOr).Bind(bind1, bind2);

        public static async Task<ErrOr<T3>> BindAsync<T1, T2, T3>(
            this ErrOr<T1> errOr,
            BindDelegateAsync<T1, T2> bind1,
            BindDelegateAsync<T2, T3> bind2)
        {
            if (!errOr.Is(out T1 v1)) return errOr.ValueException;

            var r2 = await ExecuteSafeAsync(bind1, v1);
            if (!r2.Is(out T2 v2)) return r2.ValueException;

            return await ExecuteSafeAsync(bind2, v2);
        }

        public static async Task<ErrOr<T3>> BindAsync<T1, T2, T3>(
            this Task<ErrOr<T1>> errOr,
            BindDelegateAsync<T1, T2> bind1,
            BindDelegateAsync<T2, T3> bind2) =>
            await (await errOr).BindAsync(bind1, bind2);

        // --- Sobrecargas agrupadas de 3 pasos (T1 -> T2 -> T3 -> T4) ---

        public static ErrOr<T4> Bind<T1, T2, T3, T4>(
            this ErrOr<T1> errOr,
            BindDelegate<T1, T2> bind1,
            BindDelegate<T2, T3> bind2,
            BindDelegate<T3, T4> bind3)
        {
            if (!errOr.Is(out T1 v1)) return errOr.ValueException;

            var r2 = ExecuteSafe(bind1, v1);
            if (!r2.Is(out T2 v2)) return r2.ValueException;

            var r3 = ExecuteSafe(bind2, v2);
            if (!r3.Is(out T3 v3)) return r3.ValueException;

            return ExecuteSafe(bind3, v3);
        }

        public static async Task<ErrOr<T4>> BindAsync<T1, T2, T3, T4>(
            this Task<ErrOr<T1>> errOr,
            BindDelegate<T1, T2> bind1,
            BindDelegate<T2, T3> bind2,
            BindDelegate<T3, T4> bind3) =>
            (await errOr).Bind(bind1, bind2, bind3);

        public static async Task<ErrOr<T4>> BindAsync<T1, T2, T3, T4>(
            this ErrOr<T1> errOr,
            BindDelegateAsync<T1, T2> bind1,
            BindDelegateAsync<T2, T3> bind2,
            BindDelegateAsync<T3, T4> bind3)
        {
            if (!errOr.Is(out T1 v1)) return errOr.ValueException;

            var r2 = await ExecuteSafeAsync(bind1, v1);
            if (!r2.Is(out T2 v2)) return r2.ValueException;

            var r3 = await ExecuteSafeAsync(bind2, v2);
            if (!r3.Is(out T3 v3)) return r3.ValueException;

            return await ExecuteSafeAsync(bind3, v3);
        }

        public static async Task<ErrOr<T4>> BindAsync<T1, T2, T3, T4>(
            this Task<ErrOr<T1>> errOr,
            BindDelegateAsync<T1, T2> bind1,
            BindDelegateAsync<T2, T3> bind2,
            BindDelegateAsync<T3, T4> bind3) =>
            await (await errOr).BindAsync(bind1, bind2, bind3);





        public delegate ErrOr<TResponse> TryBindDelegate<TResponse>();
        public static ErrOr<T2> TryBind<T1, T2>(this ErrOr<T1> errOr, BindDelegate<T1, T2> bind, TryBindDelegate<T2> @default = null)
        {
            try
            {
                return errOr.Bind(bind);
            }
            catch (Exception ex)
            {
                if (@default == null) return ex;
                return @default();
            }
        }
    }

    public static async Task<ErrOr<T2>> TryBindAsync<T1, T2>(this Task<ErrOr<T1>> errOr, BindDelegate<T1, T2> bind, TryBindDelegate<T2> @default = null) =>
        (await errOr).TryBind(bind, @default);

    public static async Task<ErrOr<T2>> TryBindAsync<T1, T2>(this Task<ErrOr<T1>> errOr, BindDelegateAsync<T1, T2> bind, TryBindDelegate<T2> @default = null)
    {
        try
        {
            return await (await errOr).BindAsync(bind);
        }
        catch (Exception ex)
        {
            if (@default == null) return ex;
            return @default();
        }
    }

    public delegate Task<ErrOr<TResponse>> TryBindDelegateAsync<TResponse>();
    public static async Task<ErrOr<T2>> TryBindAsync<T1, T2>(this ErrOr<T1> errOr, BindDelegateAsync<T1, T2> bind, TryBindDelegate<T2> @default = null)
    {
        try
        {
            return await errOr.BindAsync(bind);
        }
        catch (Exception ex)
        {
            if (@default == null) return ex;
            return @default();
        }
    }

    public static async Task<ErrOr<T2>> TryBindDefaultAsync<T1, T2>(this ErrOr<T1> errOr, BindDelegate<T1, T2> bind, TryBindDelegateAsync<T2> @default = null)
    {
        try
        {
            return errOr.Bind(bind);
        }
        catch (Exception ex)
        {
            if (@default == null) return ex;
            return await @default();
        }
    }

    public static async Task<ErrOr<T2>> TryBindAllAsync<T1, T2>(this ErrOr<T1> errOr, BindDelegateAsync<T1, T2> bind, TryBindDelegateAsync<T2> @default = null)
    {
        try
        {
            return await errOr.BindAsync(bind);
        }
        catch (Exception ex)
        {
            if (@default == null) return ex;
            return await @default();
        }
    }

    public static async Task<ErrOr<T2>> TryBindAllAsync<T1, T2>(this Task<ErrOr<T1>> errOr, BindDelegateAsync<T1, T2> bind, TryBindDelegateAsync<T2> @default = null) =>
        await (await errOr).TryBindAllAsync(bind, @default);

    public static async Task<ErrOr<T2>> TryBindDefaultAsync<T1, T2>(this Task<ErrOr<T1>> errOr, BindDelegate<T1, T2> bind, TryBindDelegateAsync<T2> @default = null)
    {
        try
        {
            return (await errOr).Bind(bind);
        }
        catch (Exception ex)
        {
            if (@default == null) return ex;
            return await @default();
        }
    }

    public delegate TResult MatchValid<T0, TResult>(T0 value);
    public delegate TResult MatchInvalid<TResult>(Exception value);

    public static TResult Match<T0, TResult>(this ErrOr<T0> errOr,
        MatchValid<T0, TResult> mapT0, MatchInvalid<TResult> mapError) =>
        errOr.Value switch
        {
            Exception error => mapError(error),
            T0 valueT0 => mapT0(valueT0),
            _ => throw new InvalidCastException()
        };

    public static async Task<TResult> MatchAsync<T0, TResult>(this Task<ErrOr<T0>> errOr,
        MatchValid<T0, TResult> mapT0, MatchInvalid<TResult> mapError) =>
        (await errOr).Match(mapT0, mapError);

    public delegate Task<TResult> MatchValidTask<T0, TResult>(T0 value);
    public delegate Task<TResult> MatchInvalidTask<TResult>(Exception value);

    public static async Task<TResult> MatchAllAsync<T0, TResult>(this ErrOr<T0> errOr,
        MatchValidTask<T0, TResult> mapT0, MatchInvalidTask<TResult> mapError) =>
        errOr.Value switch
        {
            Exception error => await mapError(error),
            T0 valueT0 => await mapT0(valueT0),
            _ => throw new InvalidCastException()
        };

    public static async Task<TResult> MatchAllAsync<T0, TResult>(this Task<ErrOr<T0>> errOr,
        MatchValidTask<T0, TResult> mapT0, MatchInvalidTask<TResult> mapError) =>
        await (await errOr).MatchAllAsync(mapT0, mapError);

    public static async Task<TResult> MatchAsync<T0, TResult>(this ErrOr<T0> errOr,
        MatchValidTask<T0, TResult> mapT0, MatchInvalid<TResult> mapError) =>
        errOr.Value switch
        {
            Exception error => mapError(error),
            T0 valueT0 => await mapT0(valueT0),
            _ => throw new InvalidCastException()
        };

    public static async Task<TResult> MatchAsync<T0, TResult>(this Task<ErrOr<T0>> errOr,
        MatchValidTask<T0, TResult> mapT0, MatchInvalid<TResult> mapError) =>
        await (await errOr).MatchAsync(mapT0, mapError);

    public static async Task<TResult> MatchAsync<T0, TResult>(this ErrOr<T0> errOr,
        MatchValid<T0, TResult> mapT0, MatchInvalidTask<TResult> mapError) =>
        errOr.Value switch
        {
            Exception error => await mapError(error),
            T0 valueT0 => mapT0(valueT0),
            _ => throw new InvalidCastException()
        };

    public static async Task<TResult> MatchAsync<T0, TResult>(this Task<ErrOr<T0>> errOr,
        MatchValid<T0, TResult> mapT0, MatchInvalidTask<TResult> mapError) =>
        await (await errOr).MatchAsync(mapT0, mapError);

    public static Task<ErrOr<T0>> TaskFromResult<T0>(this ErrOr<T0> errOr) => Task.FromResult(errOr);
    public static ValueTask<ErrOr<T0>> ValueTaskFromResult<T0>(this ErrOr<T0> errOr) => ValueTask.FromResult(errOr);
}