```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.7840/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i7-13700K 3.40GHz, 1 CPU, 24 logical and 16 physical cores
.NET SDK 10.0.100-rc.2.25502.107
  [Host]     : .NET 10.0.0 (10.0.0-rc.2.25502.107, 10.0.25.50307), X64 RyuJIT x86-64-v3 [AttachedDebugger]
  DefaultJob : .NET 10.0.0 (10.0.0-rc.2.25502.107, 10.0.25.50307), X64 RyuJIT x86-64-v3



```
Even though the compiler knows what type you want to use, using the 'object' type is slower. Why?
Well, mainly because the compiler sees the 'object' type as a reference type, and these types live
on heap. While value types are stored on the stack. So you shouldn't use the 'object' type unless you
really need it, or you are sure that you know what you are expecting, or you are expecting a variety of
methods to be calling it with a different type. One note is also that when using value types in an interface,
the compiler will have to box it even though it looks nothing like a reference type, same heap allocation, 
same overhead. ie:
_IComparable x = 42;_

| Method        | Mean      | Error     | StdDev    | Gen0   | Allocated |
|-------------- |----------:|----------:|----------:|-------:|----------:|
| WithBoxing    | 2.3080 ns | 0.0477 ns | 0.0423 ns | 0.0015 |      24 B |
| WithoutBoxing | 0.0013 ns | 0.0016 ns | 0.0013 ns |      - |         - |
