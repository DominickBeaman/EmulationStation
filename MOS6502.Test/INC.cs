using static MOS6502.Test.JsonSerialization;
using static CPU6502.Test.Common;
using Xunit.Abstractions;

namespace CPU6502.Test
{
    public class INC
    {
        private readonly ITestOutputHelper output;

        public INC(ITestOutputHelper output)
        {
            this.output = output;
        }


        public static IEnumerable<object[]> LoadData(string location)
        {
            return LoadTestData(location);
        }

        [Theory]
        [MemberData(nameof(LoadData), "e6")]
        public void ZPG(Root root)
        {
            RunTest(output, root);
        }

        [Theory]
        [MemberData(nameof(LoadData), "f6")]
        public void ZPGX(Root root)
        {
            RunTest(output, root);
        }

        [Theory]
        [MemberData(nameof(LoadData), "ee")]
        public void ABS(Root root)
        {
            RunTest(output, root);
        }

        [Theory]
        [MemberData(nameof(LoadData), "fe")]
        public void ABSX(Root root)
        {
            RunTest(output, root);
        }
    }
}