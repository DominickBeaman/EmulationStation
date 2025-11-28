using static MOS6502.Test.JsonSerialization;
using static CPU6502.Test.Common;
using Xunit.Abstractions;

namespace CPU6502.Test
{
    public class NOP
    {
        private readonly ITestOutputHelper output;

        public NOP(ITestOutputHelper output)
        {
            this.output = output;
        }


        public static IEnumerable<object[]> LoadData(string location)
        {
            return LoadTestData(location);
        }

        [Theory]
        [MemberData(nameof(LoadData), "ea")]
        public void IMP(Root root)
        {
            RunTest(output, root);
        }
    }
}