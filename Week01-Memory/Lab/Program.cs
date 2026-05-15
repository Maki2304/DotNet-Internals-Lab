using BenchmarkDotNet.Running;
using Week01_Memory.Lab.Week1;

namespace Week01_Memory;

public abstract class Program
{
    public static void Main()
    {
        #region Week 1
        BenchmarkRunner.Run<StructVsClassBench>();
        BenchmarkRunner.Run<BoxingBench>();
        BenchmarkRunner.Run<Span>();
        #endregion
        
    }
}