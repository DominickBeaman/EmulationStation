using static MOS6502.Test.JsonSerialization;
using static CPU6502.Test.Common;
using Xunit.Abstractions;

namespace CPU6502.Test
{
    public class PLA
    {
        private readonly ITestOutputHelper output;

        public PLA(ITestOutputHelper output)
        {
            this.output = output;
        }


        public static IEnumerable<object[]> LoadData(string location)
        {
            return LoadTestData(location);
        }

        [Theory]
        [MemberData(nameof(LoadData), "68")]
        public void IMP(Root root)
        {
            RunTest(output, root);
        }
    }
}