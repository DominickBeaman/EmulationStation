using static MOS6502.Test.JsonSerialization;
using static CPU6502.Test.Common;
using Xunit.Abstractions;

namespace CPU6502.Test
{
    public class LDX
    {
        private readonly ITestOutputHelper output;

        public LDX(ITestOutputHelper output)
        {
            this.output = output;
        }


        public static IEnumerable<object[]> LoadData(string location)
        {
            return LoadTestData(location);
        }

        [Theory]
        [MemberData(nameof(LoadData), "a2")]
        public void IMD(Root root)
        {
            RunTest(output, root);
        }

        [Theory]
        [MemberData(nameof(LoadData), "a6")]
        public void ZPG(Root root)
        {
            RunTest(output, root);
        }

        [Theory]
        [MemberData(nameof(LoadData), "b6")]
        public void ZPGY(Root root)
        {
            RunTest(output, root);
        }

        [Theory]
        [MemberData(nameof(LoadData), "ae")]
        public void ABS(Root root)
        {
            RunTest(output, root);
        }

        [Theory]
        [MemberData(nameof(LoadData), "be")]
        public void ABSY(Root root)
        {
            RunTest(output, root);
        }
    }
}
