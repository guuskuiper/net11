#!/usr/bin/env dotnet
#:property TargetFramework=net11.0

using System.Diagnostics;

await OuterAsync();

// Completed awaits keep each caller active while InnerAsync captures the live stack.
static async Task OuterAsync()
{
    await Task.CompletedTask;
    await MiddleAsync();
}

static async Task MiddleAsync()
{
    await Task.CompletedTask;
    await InnerAsync();
}

static async Task InnerAsync()
{
    await Task.CompletedTask;
    // Without Runtime Async, the trace also shows compiler-generated state-machine frames.
    Console.WriteLine("Live stack trace inside InnerAsync (default async):");
    Console.WriteLine(new StackTrace(fNeedFileInfo: true));
}
