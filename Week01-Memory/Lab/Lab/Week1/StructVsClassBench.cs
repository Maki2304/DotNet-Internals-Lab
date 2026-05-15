using BenchmarkDotNet.Attributes;

namespace Week01_Memory.Lab.Week1;

[MemoryDiagnoser]
public class StructVsClassBench
{
    [Benchmark] public PersonClass UseClass() => new() { Age = 10 };
    [Benchmark] public PersonStruct UseStruct() => new() { Age = 10 };
}