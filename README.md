# .NET 11 single-file demos

Each `.cs` file is a separate, independently runnable file-based app:

| File | Feature |
| --- | --- |
| [ExtensionIndexerRegisterMap.cs](./ExtensionIndexerRegisterMap.cs) | Extension indexer for reading and writing registers by address |
| [UnionTypes.cs](./UnionTypes.cs) | Native unions with `Option<T>` (`Some`/`None`) and `Result<T>` (`Ok`/`Error`), plus exhaustive matching |
| [SensorResultUnion.cs](./SensorResultUnion.cs) | A sensor-reading result union with exhaustive handling for valid, offline, and invalid readings |
| [ClosedHierarchies.cs](./ClosedHierarchies.cs) | Closed record hierarchy with exhaustive switch matching |
| [Numerics.cs](./Numerics.cs) | Generic `Complex<T>` with `Decimal128`, plus the `Decimal32`/`Decimal64`/`Decimal128` precision formats |
| [DenseTensorAdd.cs](./DenseTensorAdd.cs) | Dense tensor addition with .NET 11 alignment of redundant leading singleton dimensions |
| [UnsafeTraditional.cs](./UnsafeTraditional.cs) | Traditional unsafe rules: pointer setup, pinning, calls, and dereferencing are all inside `unsafe` contexts |
| [UnsafeUpdatedRules.cs](./UnsafeUpdatedRules.cs) | Updated memory-safety rules (preview): pointer setup, pinning, pointer-parameter method, and call are safe; dereferencing still needs `unsafe` |
| [RuntimeAsyncTraditional.cs](./RuntimeAsyncTraditional.cs) | Baseline async behavior with compiler-generated state machines |
| [RuntimeAsync.cs](./RuntimeAsync.cs) | .NET 11 Runtime Async with a live stack trace across awaited methods |

Install the .NET 11 SDK. On Linux or macOS, each source file is executable directly:

```bash
./ExtensionIndexerRegisterMap.cs
./UnionTypes.cs
./SensorResultUnion.cs
./ClosedHierarchies.cs
./Numerics.cs
./DenseTensorAdd.cs
./UnsafeTraditional.cs
./UnsafeUpdatedRules.cs
./RuntimeAsyncTraditional.cs
./RuntimeAsync.cs
```

The files use `#!/usr/bin/env dotnet` and have executable permissions. On other platforms, run them with `dotnet run <file.cs>`. `DenseTensorAdd.cs` restores `System.Numerics.Tensors` 11.0.0 through its file-based app package directive.

### Unsafe rules comparison

| Operation | Traditional rules | Updated preview rules |
| --- | --- | --- |
| Declare and pin a pointer | Requires an `unsafe` context | Allowed outside `unsafe` |
| Declare a method with a pointer parameter | Mark the method `unsafe` | The method itself can remain safe |
| Call `Sum` | Inside the method-wide `unsafe` context | No unsafe context needed |
| Call `Unsafe.Add` | Allowed without an `unsafe` context | Requires an `unsafe` context because the API is marked as unsafe |
| Dereference or index a pointer | Allowed in an `unsafe` method body | Still requires an explicit `unsafe` context |

Run [UnsafeTraditional.cs](./UnsafeTraditional.cs) and [UnsafeUpdatedRules.cs](./UnsafeUpdatedRules.cs) to compare the same examples directly. Both use `Unsafe.Add` to read the second element: the index is valid here, but the API doesn't perform bounds checks. Under the original rules this call compiles outside an `unsafe` block; the updated rules require one. In the updated pointer-summing example, pointer setup, pinning, and calling `Sum` are outside `unsafe`; the pointer dereference is inside an `unsafe` block. The updated rules are enabled with the preview language version and the `updated-memory-safety-rules` compiler feature.

For async, run [RuntimeAsyncTraditional.cs](./RuntimeAsyncTraditional.cs) and [RuntimeAsync.cs](./RuntimeAsync.cs) with the same call chain; the latter opts into Runtime Async with `runtime-async=on`. No project file or additional package is needed.

## References

- [What's new in C# 15](https://learn.microsoft.com/dotnet/csharp/whats-new/csharp-15)
- [What's new in .NET 11](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-11/overview)
- [C# union types](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/union)
- [Complex&lt;T&gt;](https://learn.microsoft.com/dotnet/api/system.numerics.complex-1)
- [Decimal32](https://learn.microsoft.com/dotnet/api/system.numerics.decimal32)
- [Decimal64](https://learn.microsoft.com/dotnet/api/system.numerics.decimal64)
- [Decimal128](https://learn.microsoft.com/dotnet/api/system.numerics.decimal128)
- [Tensor shape alignment in .NET 11](https://learn.microsoft.com/dotnet/core/compatibility/core-libraries/11/tensor-shape-alignment)
- [Tensor storage-layout validation in .NET 11](https://learn.microsoft.com/dotnet/core/compatibility/core-libraries/11/tensor-storage-layout-validation)
- [Updated memory-safety rules](https://learn.microsoft.com/dotnet/csharp/language-reference/compiler-options/language#enable-the-updated-memory-safety-rules)
