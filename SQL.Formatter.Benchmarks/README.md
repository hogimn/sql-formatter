# SQL Formatter performance benchmarks

These benchmarks measure the public `SqlFormatter.Format` path, including tokenization, formatting, and result-string creation. `MemoryDiagnoser` reports allocated bytes and GC activity alongside elapsed time.

## Run

From the repository root, run:

```bash
dotnet run -c Release --project SQL.Formatter.Benchmarks -- --filter '*SqlFormatter*'
```

BenchmarkDotNet writes detailed results under `BenchmarkDotNet.Artifacts/results`. The run includes:

- `SqlFormatterBenchmark`: the original representative join/query case, repeated 1, 10, and 100 times so its measurements can be compared with the existing baseline.
- `SqlFormatterSizeBenchmark`: one call on SQL inputs near 64, 512, 4,096, and 16,384 characters to show how time and allocation scale with query size.

For comparable before/after numbers, use the same .NET runtime, build configuration, machine, and BenchmarkDotNet version. Avoid running another CPU-heavy job at the same time.

## Results from this workspace

The measurements below use BenchmarkDotNet 0.15.8 on .NET 10.0.15 and an AMD Ryzen 5 7500F. The representative-query baseline came from the benchmark output already present before the changes; the current figures were measured after them.

| Workload | Before | After |
| --- | ---: | ---: |
| Representative query, one call | 409.6 µs / 482.5 KB | 127.6 µs / 57.79 KB |
| SQL near 64 characters | 324.8 µs / 458.81 KB | 53.93 µs / 39.74 KB |
| SQL near 512 characters | 505.7 µs / 511.45 KB | 236.72 µs / 83.34 KB |
| SQL near 4,096 characters | 1,805.4 µs / 935.13 KB | 1,627.62 µs / 436.56 KB |
| SQL near 16,384 characters | 6,891.6 µs / 2,452.4 KB | 6,672.71 µs / 1,728.51 KB |

On the representative query, the measured call was about 69% faster and allocated about 88% less memory. The SQL size-sweep `Before` figures were remeasured with the formatter reverted to its pre-optimization state.

## Built-in tokenizer reuse and keyword matching

The built-in formatter reuses its dialect tokenizer after the first call.
For plain ASCII keyword lists, the tokenizer narrows the regular-expression
alternatives by the first character. These measurements compare that change
with commit `f4053e6` in the same workspace on .NET 10.0.15 with
BenchmarkDotNet 0.15.8. They measure warmed-up formatting calls.

```bash
dotnet run -c Release --project SQL.Formatter.Benchmarks -- --filter '*SqlFormatter*' --inProcess --job short --warmupCount 3 --iterationCount 5
```

| Workload | Before | After |
| --- | ---: | ---: |
| Representative query, one call | 127.1 µs / 57.81 KB | 69.88 µs / 27.77 KB |
| Representative query, 10 calls | 1,291.4 µs / 578.16 KB | 662.02 µs / 277.66 KB |
| Representative query, 100 calls | 13,447.2 µs / 5,781.53 KB | 6,916.04 µs / 2,776.63 KB |
| SQL near 64 characters | 53.78 µs / 39.80 KB | 24.58 µs / 9.74 KB |
| SQL near 512 characters | 239.88 µs / 83.40 KB | 139.40 µs / 53.34 KB |
| SQL near 4,096 characters | 1,818.20 µs / 436.63 KB | 1,016.40 µs / 406.56 KB |
| SQL near 16,384 characters | 7,332.68 µs / 1,728.60 KB | 3,996.07 µs / 1,698.51 KB |
