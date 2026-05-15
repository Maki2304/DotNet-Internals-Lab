```
BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.7840/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i7-13700K 3.40GHz, 1 CPU, 24 logical and 16 physical cores
.NET SDK 10.0.100-rc.2.25502.107
  [Host]     : .NET 10.0.0 (10.0.0-rc.2.25502.107, 10.0.25.50307), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.0 (10.0.0-rc.2.25502.107, 10.0.25.50307), X64 RyuJIT x86-64-v3
```
## Struct vs Class

UseClass allocated 24 bytes per call on the heap. Gen0 GC was triggered.
UseStruct allocated nothing — the JIT optimized it to essentially zero cost.

The 24 bytes on the class is the object header .NET adds to every heap object,
regardless of how small the object actually is.

When you call a method, .NET creates a little block of memory called a stack frame for that method.
It's like a whiteboard — superfast to write on, and when the method finishes, the whole whiteboard gets wiped instantly. Structs live here.
The heap is different. It's a big shared pool of memory where objects live longer. Creating something on the heap takes more work — .NET has to find space, allocate it, track it, and eventually clean it up via the GC. Classes live here.
So when you called UseClass, .NET had to go find 24 bytes on the heap, create the object, track it, then later the GC had to clean it up. That's why it took 2.75 ns and showed Gen0 activity.
When you called UseStruct, .NET just wrote a number on the stack whiteboard. Method finished, whiteboard wiped. Zero overhead. That's why it was essentially unmeasurable.
The 24 bytes specifically — your PersonClass only has one field (Age), but every class object on the heap carries a mandatory header that .NET uses to track it. That header alone costs 16–24 bytes regardless of what's in the object. Your struct has no such overhead.

**Should you use a struct or a class?**

The default answer: use class
Seriously. 95% of the time, class is the right choice. Don't go restructuring your codebase trying to make everything a struct because you saw it's faster. That's premature optimization, and it'll cause you problems.
When struct actually makes sense
When all of these are true together:
The object is small a few fields maximum. Think a 2D point (X, Y), a currency amount, a colour (R, G, B), a coordinate. Not a User, not an Order, not anything with behaviour and multiple responsibilities.
It's short-lived created, used, and gone within a tight scope. Not stored in a list for the lifetime of the application.
You're creating a LOT of them thousands or millions in a hot path, like a game loop, a financial calculation engine, or a parser. That's where the allocation savings actually matter.
The traps with structs
This is where people get burned. If you pass a large struct into a method, .NET copies the entire thing every field. A struct with 10 fields passed around everywhere can actually be slower than a class because of all the copying. Classes always pass a reference (basically a pointer), which is always the same small size regardless of how big the object is.
Also, structs can't inherit. They can implement interfaces, but the moment they do, and you store them as that interface type, you get boxing which defeats the entire point.

**The one-line rule**
**If you have to think hard about whether it should be a struct, it should be a class.**

| Method    |      Mean |     Error |    StdDev |    Median |   Gen0 | Allocated |
|-----------|----------:|----------:|----------:|----------:|-------:|----------:|
| UseClass  | 2.7506 ns | 0.0742 ns | 0.0658 ns | 2.7680 ns | 0.0015 |      24 B |
| UseStruct | 0.0006 ns | 0.0010 ns | 0.0009 ns | 0.0000 ns |      - |         - |
