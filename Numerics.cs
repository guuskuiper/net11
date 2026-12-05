#!/usr/bin/env dotnet
#:property TargetFramework=net11.0

using System.Globalization;
using System.Numerics;

const string preciseValue = "1.234567890123456789012345678901234";
CultureInfo invariant = CultureInfo.InvariantCulture;

// Parsing the same input shows each IEEE 754 decimal format's precision.
Decimal32 decimal32 = Decimal32.Parse(preciseValue, invariant);
Decimal64 decimal64 = Decimal64.Parse(preciseValue, invariant);
Decimal128 decimal128 = Decimal128.Parse(preciseValue, invariant);

Console.WriteLine($"Decimal32:  {decimal32.ToString(invariant)}");
Console.WriteLine($"Decimal64:  {decimal64.ToString(invariant)}");
Console.WriteLine($"Decimal128: {decimal128.ToString(invariant)}");

// Decimal128 also satisfies the generic Complex<T> floating-point constraints.
Complex<Decimal128> value = new(
    Decimal128.Parse("3", invariant),
    Decimal128.Parse("4", invariant));
Complex<Decimal128> squared = value * value;

Console.WriteLine($"Complex<Decimal128>: {value} squared is {squared.ToString(invariant)}");
