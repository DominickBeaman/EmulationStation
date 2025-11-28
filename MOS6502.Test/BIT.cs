using static MOS6502.Test.JsonSerialization;
using static CPU6502.Test.Common;
using Xunit.Abstractions;

namespace CPU6502.Test
{
    public class BIT
    {
        private readonly ITestOutputHelper output;

        public BIT(ITestOutputHelper output)
        {
            this.output = output;
        }


        public static IEnumerable<object[]> LoadData(string location)
        {
            return LoadTestData(location);
        }
        [Theory]
        [MemberData(nameof(LoadData), "24")]
        public void ZPG(Root root)
        {
            RunTest(output, root);
        }

        [Theory]
        [MemberData(nameof(LoadData), "2c")]
        public void ABS(Root root)
        {
            RunTest(output, root);
        }
    }
}