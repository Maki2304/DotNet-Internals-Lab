 ```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.7840/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i7-13700K 3.40GHz, 1 CPU, 24 logical and 16 physical cores
.NET SDK 10.0.100-rc.2.25502.107
  [Host]     : .NET 10.0.0 (10.0.0-rc.2.25502.107, 10.0.25.50307), X64 RyuJIT x86-64-v3 [AttachedDebugger]
  DefaultJob : .NET 10.0.0 (10.0.0-rc.2.25502.107, 10.0.25.50307), X64 RyuJIT x86-64-v3


```
So this is one of the easier comparisons. Split is 6x slower than Span and also uses 152 bytes 
while Span uses 0 bytes. This means that Split has done four different allocations, while the Span only
pointed at the memory saying where the data is. I am not sure where this can be applied in production
to see the benefits, my guess would be an application that already knows where the data is and just needs
something to point to it and return it.

_UPDATE: Span would matter in any high-throughput parsing scenario — CSV processing, message parsing, bulk DB record handling._
- Parsers
- Serializers (serializers like System.Text.Json use Span internally when reading JSON bytes, which is part of why it outperforms older serializers.)
- Network code (adding bytes off a socket and interpreting them without copying the buffer.)

| Method    |      Mean | Error     | StdDev    | Gen0   | Allocated |
|---------- |----------:|----------:|----------:|-------:|----------:|
| WithSplit | 21.876 ns | 0.2762 ns | 0.2583 ns | 0.0097 |     152 B |
| WithSpan  |  3.327 ns | 0.0088 ns | 0.0078 ns |      - |         - |
