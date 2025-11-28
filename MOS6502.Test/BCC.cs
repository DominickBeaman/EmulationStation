using static MOS6502.Test.JsonSerialization;
using static CPU6502.Test.Common;
using Xunit.Abstractions;

namespace CPU6502.Test
{
    public class BCC
    {
        private readonly ITestOutputHelper output;

        public BCC(ITestOutputHelper output)
        {
            this.output = output;
        }


        public static IEnumerable<object[]> LoadData(string location)
        {
            return LoadTestData(location);
        }

        [Theory]
        [MemberData(nameof(LoadData), "90")]
        public void REL(Root root)
        {
            RunTest(output, root);
        }
    }
}