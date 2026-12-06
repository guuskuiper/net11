#!/usr/bin/env dotnet
#:property TargetFramework=net11.0

RegisterMap registers = new();

registers[RegisterAddresses.Control] = 0b_0000_0101;
registers[RegisterAddresses.Output] = 0b_1010_1100;

Console.WriteLine($"Control: 0x{registers[RegisterAddresses.Control]:X2}");
Console.WriteLine($"Output:  0x{registers[RegisterAddresses.Output]:X2}");

public static class RegisterAddresses
{
    public const ushort Control = 0x0001;
    public const ushort Output = 0x0002;
}

public sealed class RegisterMap
{
    private readonly Dictionary<ushort, byte> _values = [];

    public byte Read(ushort address) => _values.GetValueOrDefault(address);

    public void Write(ushort address, byte value) => _values[address] = value;
}

public static class RegisterMapExtensions
{
    extension(RegisterMap registers)
    {
        public byte this[ushort address]
        {
            get => registers.Read(address);
            set => registers.Write(address, value);
        }
    }
}
