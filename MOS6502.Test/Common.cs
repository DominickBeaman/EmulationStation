using General;
using Microsoft.VisualStudio.TestPlatform.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit.Abstractions;
using static MOS6502.Test.JsonSerialization;

namespace CPU6502.Test
{
    public static class Common
    {
        public static (MOS6502 cpu, RAM ram, Bus bus) SetupCPU(Root root)
        {
            Bus bus = new Bus();
            RAM ram = new RAM();

            bus.AddAddressable(ram);

            MOS6502 cpu = new MOS6502(bus);

            cpu.SetRegister(root.initial.pc, root.initial.p, root.initial.a, root.initial.x, root.initial.y, root.initial.s);

            foreach (var val in root.initial.ram)
            {
                ram.Put((ushort)val[0], (byte)val[1]);
            }
            return (cpu, ram, bus);
        }

        public static void CheckCPU(ITestOutputHelper output, MOS6502 cpu, Root root)
        {

            output.WriteLine("Checking CPU Registers");
            output.WriteLine("Checking PC");
            Assert.Equal(root.final.pc, cpu._registers.PC);
            output.WriteLine("Checking A");
            Assert.Equal(root.final.a, cpu._registers.A);
            output.WriteLine("Checking Flags");
            Assert.Equal(root.final.p, cpu._registers.StatusFlags.ToByte());
            output.WriteLine("Checking X");
            Assert.Equal(root.final.x, cpu._registers.X);
            output.WriteLine("Checking Y");
            Assert.Equal(root.final.y, cpu._registers.Y);
            output.WriteLine("Checking SP");
            Assert.Equal(root.final.s, cpu._registers.SP);
            output.WriteLine("Checking Tick Count");
            Assert.Equal(root.cycles.Count, (int)cpu.TickCounter);
        }

        public static void CheckRam(ITestOutputHelper output, RAM ram, Root root)
        {
            output.WriteLine("Checking Ram");
            foreach (var val in root.final.ram)
            {
                Assert.Equal(val[1], ram.Get((ushort)val[0]));
            }
        }

        public static void RunTest(ITestOutputHelper output, Root root)
        {
            var data = SetupCPU(root);

            data.cpu.Run(root.cycles.Count);

            CheckCPU(output, data.cpu, root);
            CheckRam(output, data.ram, root);
        }

        public static IEnumerable<object[]> LoadTestData(string location)
        {
            var ou = new List<object[]>();
            foreach (var val in GetTests(location))
            {
                ou.Add([val]);
            }
            return ou;
        }
    }
}
