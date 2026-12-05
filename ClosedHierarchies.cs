#!/usr/bin/env dotnet
#:property TargetFramework=net11.0

DoorState[] states =
[
    new Shut(),
    new Open(45),
];

foreach (DoorState state in states)
{
    Console.WriteLine(Describe(state));
}

// Every direct subtype is covered, so the compiler can check this switch for completeness.
static string Describe(DoorState state) => state switch
{
    Shut => "Shut",
    Open(var percent) => $"Open {percent}%",
};

// A closed base type can only be directly derived from within this assembly.
public closed record class DoorState;
public record class Shut : DoorState;
public record class Open(float Percent) : DoorState;
