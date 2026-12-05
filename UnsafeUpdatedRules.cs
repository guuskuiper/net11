#!/usr/bin/env dotnet
#:property TargetFramework=net11.0
#:property LangVersion=preview
#:property AllowUnsafeBlocks=true
#:property Features=$(Features);updated-memory-safety-rules

int[] samples = [18, 20, 22];

// Updated rules allow pointer setup, pinning, and the call in safe code.
fixed (int* first = samples)
{
    Console.WriteLine($"Unsafe sum: {Sum(first, samples.Length)}");
}

// Pointer types in the signature don't require the method itself to be unsafe.
static int Sum(int* values, int length)
{
    int total = 0;
    // Pointer access itself remains unsafe, so isolate the dereference.
    unsafe
    {
        for (int index = 0; index < length; index++)
        {
            total += values[index];
        }
    }

    return total;
}
