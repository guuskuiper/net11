#!/usr/bin/env dotnet
#:property TargetFramework=net11.0
#:package System.Numerics.Tensors@11.0.0

using System.Numerics.Tensors;

Tensor<float> left = Tensor.CreateFromShape<float>([2, 2]);
left[0, 0] = 1;
left[0, 1] = 2;
left[1, 0] = 3;
left[1, 1] = 4;

Tensor<float> right = Tensor.CreateFromShape<float>([1, 2, 2]);
right[0, 0, 0] = 10;
right[0, 0, 1] = 20;
right[0, 1, 0] = 30;
right[0, 1, 1] = 40;

// .NET 11 aligns away redundant leading singleton dimensions: [2, 2] and [1, 2, 2].
Tensor<float> sum = Tensor.Add(left.AsReadOnlyTensorSpan(), right.AsReadOnlyTensorSpan());

Console.WriteLine($"Input shapes: [{left.Lengths[0]}, {left.Lengths[1]}] and " +
    $"[{right.Lengths[0]}, {right.Lengths[1]}, {right.Lengths[2]}]");
Console.WriteLine($"Result shape: [{sum.Lengths[0]}, {sum.Lengths[1]}, {sum.Lengths[2]}]");
Console.WriteLine($"[{sum[0, 0, 0]}, {sum[0, 0, 1]}]");
Console.WriteLine($"[{sum[0, 1, 0]}, {sum[0, 1, 1]}]");
