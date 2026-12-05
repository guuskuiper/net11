#!/usr/bin/env dotnet
#:property TargetFramework=net11.0

SensorResult[] readings =
[
    new Temperature(21.5),
    new SensorOffline("thermometer is disconnected"),
    new InvalidReading("not-a-number")
];

foreach (SensorResult reading in readings)
{
    // Handle every declared case; adding a new case makes this switch incomplete.
    Console.WriteLine(reading switch
    {
        Temperature temperature => $"Temperature: {temperature.Celsius:F1} C",
        SensorOffline offline => $"Unavailable: {offline.Reason}",
        InvalidReading invalid => $"Invalid reading: {invalid.RawValue}",
    });
}

public record class Temperature(double Celsius);
public record class SensorOffline(string Reason);
public record class InvalidReading(string RawValue);
public union SensorResult(Temperature, SensorOffline, InvalidReading);
