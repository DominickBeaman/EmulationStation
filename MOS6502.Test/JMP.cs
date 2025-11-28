using static MOS6502.Test.JsonSerialization;
using static CPU6502.Test.Common;
using Xunit.Abstractions;

namespace CPU6502.Test
{
    public class JMP
    {
        private readonly ITestOutputHelper output;

        public JMP(ITestOutputHelper output)
        {
            this.output = output;
        }


        public static IEnumerable<object[]> LoadData(string location)
        {
            return LoadTestData(location);
        }

        [Theory]
        [MemberData(nameof(LoadData), "4c")]
        public void ABS(Root root)
        {
            RunTest(output, root);
        }
        [Theory]
        [MemberData(nameof(LoadData), "6c")]
        public void IND(Root root)
        {
            RunTest(output, root);
        }
    }
}