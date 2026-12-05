#!/usr/bin/env dotnet
#:property TargetFramework=net11.0

Option<int> present = new Some<int>(42);
Option<int> absent = new None();
Result<int> success = new Ok<int>(200);
Result<int> failure = new Error("not found");

Console.WriteLine(DescribeOption(present));
Console.WriteLine(DescribeOption(absent));
Console.WriteLine(DescribeResult(success));
Console.WriteLine(DescribeResult(failure));

static string DescribeOption(Option<int> option) => option switch
{
    Some<int> some => $"Some({some.Value})",
    None => "None",
};

static string DescribeResult(Result<int> result) => result switch
{
    Ok<int> ok => $"Ok({ok.Value})",
    Error error => $"Error({error.Message})",
};

// Each union fixes its case set, allowing the compiler to check these switches exhaustively.
public record class None;
public record class Some<T>(T Value);
public union Option<T>(None, Some<T>);

public record class Ok<T>(T Value);
public record class Error(string Message);
public union Result<T>(Ok<T>, Error);
