using static MOS6502.Test.JsonSerialization;
using static CPU6502.Test.Common;
using Xunit.Abstractions;

namespace CPU6502.Test
{
    public class INX
    {
        private readonly ITestOutputHelper output;

        public INX(ITestOutputHelper output)
        {
            this.output = output;
        }


        public static IEnumerable<object[]> LoadData(string location)
        {
            return LoadTestData(location);
        }

        [Theory]
        [MemberData(nameof(LoadData), "e8")]
        public void IMP(Root root)
        {
            RunTest(output, root);
        }
    }
}