#!/usr/bin/env dotnet
#:property TargetFramework=net11.0
#:property Features=$(Features);runtime-async=on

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
    // Runtime Async keeps the logical awaited callers visible in this trace.
    Console.WriteLine("Live stack trace inside InnerAsync:");
    Console.WriteLine(new StackTrace(fNeedFileInfo: true));
}
