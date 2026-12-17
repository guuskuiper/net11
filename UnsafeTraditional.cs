#!/usr/bin/env dotnet
#:property TargetFramework=net11.0
#:property AllowUnsafeBlocks=true

using System.Runtime.CompilerServices;

int[] samples = [18, 20, 22];

// The original rules permit this call in a safe context, even though it skips bounds checks.
Console.WriteLine($"Second sample: {Unsafe.Add(ref samples[0], 1)}");


// Before the updated rules, pointer setup and the call need an unsafe context.
unsafe
{
    fixed (int* first = samples)
    {
        Console.WriteLine($"Unsafe sum: {Sum(first, samples.Length)}");
    }
}

static unsafe int Sum(int* values, int length)
{
    int total = 0;
    for (int index = 0; index < length; index++)
    {
        total += values[index];
    }

    return total;
}
