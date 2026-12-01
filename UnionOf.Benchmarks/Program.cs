using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Running;
using BenchmarkDotNet.Toolchains.InProcess.Emit;
using UnionOf;

var config = DefaultConfig.Instance
    .AddJob(Job.Default.WithToolchain(InProcessEmitToolchain.Instance));

BenchmarkSwitcher.FromAssembly(typeof(PipelineBenchmarks).Assembly).Run(args, config);

[MemoryDiagnoser]
[RankColumn]
public class PipelineBenchmarks
{
    private Request _validRequest = null!;
    private Request _invalidRequest = null!;

    // Cacheamos los delegados para aislar el costo del pipeline vs la creación del delegado
    private ErrOr.MapDelegate<Request> _valNonEmpty = null!;
    private ErrOr.MapDelegate<Request> _toUpper = null!;
    private ErrOr.MapDelegate<Request> _sanitize = null!;

    private ErrOr.MapDelegateAsync<Request> _valNonEmptyAsync = null!;
    private ErrOr.MapDelegateAsync<Request> _toUpperAsync = null!;
    private ErrOr.MapDelegateAsync<Request> _sanitizeAsync = null!;

    private ErrOr.BindDelegateAsync<Request, Step2Dto> _bind1Async = null!;
    private ErrOr.BindDelegateAsync<Step2Dto, Step3Dto> _bind2Async = null!;
    private ErrOr.BindDelegateAsync<Step3Dto, Response> _bind3Async = null!;

    [GlobalSetup]
    public void Setup()
    {
        _validRequest = new Request("hola mundo");
        _invalidRequest = new Request("");

        _valNonEmpty = ValidateNonEmpty;
        _toUpper = ToUpper;
        _sanitize = Sanitize;

        _valNonEmptyAsync = ValidateNonEmptyAsync;
        _toUpperAsync = ToUpperAsync;
        _sanitizeAsync = SanitizeAsync;

        _bind1Async = ToStep2Async;
        _bind2Async = ToStep3Async;
        _bind3Async = ToResponseAsync;
    }

    // ==========================================
    // 1. MAP SÍNCRONO (Encadenado vs ReadOnlySpan)
    // ==========================================

    [Benchmark(Baseline = true)]
    public string Map_Sync_Chained_Success() =>
        ErrOr.Of(_validRequest)
            .Map(_valNonEmpty)
            .Map(_toUpper)
            .Map(_sanitize)
            .Match(r => r.Value, ex => ex.Message);

    [Benchmark]
    public string Map_Sync_Grouped_Success() =>
        ErrOr.Of(_validRequest)
            .Map(_valNonEmpty, _toUpper, _sanitize)
            .Match(r => r.Value, ex => ex.Message);

    [Benchmark]
    public string Map_Sync_Grouped_EarlyFail() =>
        ErrOr.Of(_invalidRequest)
            .Map(_valNonEmpty, _toUpper, _sanitize)
            .Match(r => r.Value, ex => ex.Message);

    // ==========================================
    // 2. MAP ASÍNCRONO (3 Tasks vs 1 Task)
    // ==========================================

    [Benchmark]
    public async Task<string> Map_Async_Chained_Success() =>
        await ErrOr.Of(_validRequest)
            .MapAsync(_valNonEmptyAsync)
            .MapAsync(_toUpperAsync)
            .MapAsync(_sanitizeAsync)
            .MatchAsync(r => r.Value, ex => ex.Message);

    [Benchmark]
    public async Task<string> Map_Async_Grouped_Success() =>
        await ErrOr.Of(_validRequest)
            .MapAsync(_valNonEmptyAsync, _toUpperAsync, _sanitizeAsync)
            .MatchAsync(r => r.Value, ex => ex.Message);

    [Benchmark]
    public async Task<string> Map_Async_Grouped_EarlyFail() =>
        await ErrOr.Of(_invalidRequest)
            .MapAsync(_valNonEmptyAsync, _toUpperAsync, _sanitizeAsync)
            .MatchAsync(r => r.Value, ex => ex.Message);

    // ==========================================
    // 3. BIND ASÍNCRONO (3 Tasks vs Sobrecarga <T1,T2,T3,T4>)
    // ==========================================

    [Benchmark]
    public async Task<string> Bind_Async_Chained_Success() =>
        await ErrOr.Of(_validRequest)
            .BindAsync(_bind1Async)
            .BindAsync(_bind2Async)
            .BindAsync(_bind3Async)
            .MatchAsync(r => r.Result, ex => ex.Message);

    [Benchmark]
    public async Task<string> Bind_Async_Grouped_Success() =>
        await ErrOr.Of(_validRequest)
            .BindAsync(_bind1Async, _bind2Async, _bind3Async)
            .MatchAsync(r => r.Result, ex => ex.Message);

    // --- Métodos simulados (sin Task.Delay para medir el overhead puro del framework) ---

    private static ErrOr<Request> ValidateNonEmpty(Request r) =>
        string.IsNullOrWhiteSpace(r.Value) ? new ArgumentException("Vacío") : r;

    private static ErrOr<Request> ToUpper(Request r) => r with { Value = r.Value.ToUpperInvariant() };
    private static ErrOr<Request> Sanitize(Request r) => r with { Value = r.Value.Trim() };

    private static Task<ErrOr<Request>> ValidateNonEmptyAsync(Request r) =>
        Task.FromResult(ValidateNonEmpty(r));

    private static Task<ErrOr<Request>> ToUpperAsync(Request r) =>
        Task.FromResult(ToUpper(r));

    private static Task<ErrOr<Request>> SanitizeAsync(Request r) =>
        Task.FromResult(Sanitize(r));

    private static Task<ErrOr<Step2Dto>> ToStep2Async(Request r) =>
        Task.FromResult<ErrOr<Step2Dto>>(new Step2Dto(r.Value));

    private static Task<ErrOr<Step3Dto>> ToStep3Async(Step2Dto d) =>
        Task.FromResult<ErrOr<Step3Dto>>(new Step3Dto(d.Data.Length));

    private static Task<ErrOr<Response>> ToResponseAsync(Step3Dto d) =>
        Task.FromResult<ErrOr<Response>>(new Response($"Len:{d.Length}"));

    public sealed record Request(string Value);
    public sealed record Step2Dto(string Data);
    public sealed record Step3Dto(int Length);
    public sealed record Response(string Result);
}