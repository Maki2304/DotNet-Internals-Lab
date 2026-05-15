using BenchmarkDotNet.Attributes;

namespace Week01_Memory.Lab.Week1;

[MemoryDiagnoser]
public class BoxingBench
{
    private const int Value = 42;

    [Benchmark]
    public object WithBoxing()
    {
        // store an int as an object — this boxes it
        object boxed = Value;
        return boxed;
    }

    [Benchmark]
    public int WithoutBoxing()
    {
        // just return the int directly — no boxing
        return Value;
    }
}