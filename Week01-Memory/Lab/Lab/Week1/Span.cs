using BenchmarkDotNet.Attributes;

namespace Week01_Memory.Lab.Week1;

[MemoryDiagnoser]
public class Span
{
    private const string Input = "Malta,Maki,Engineer";

    [Benchmark]
    public string WithSplit()
    {
        var parts = Input.Split(',');
        return parts[1];
    }

    [Benchmark]
    public ReadOnlySpan<char> WithSpan()
    {
        var span = Input.AsSpan();
        var first = span.IndexOf(',');
        span = span[(first + 1)..];
        var second = span.IndexOf(',');
        return span[..second];
    }
}