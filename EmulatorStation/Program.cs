
using CPU6502;
using General;

var ram = new RAM();
var bus = new Bus();

bus.AddAddressable(ram);

var cpu = new MOS6502(bus);

cpu.RunInstruction(MOS6502.OpCode.LDA, MOS6502.AddressMode.X_Ind);

Console.ReadLine();