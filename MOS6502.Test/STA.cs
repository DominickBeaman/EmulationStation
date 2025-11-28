using static MOS6502.Test.JsonSerialization;
using static CPU6502.Test.Common;
using Xunit.Abstractions;

namespace CPU6502.Test
{
    public class STA
    {
        private readonly ITestOutputHelper output;

        public STA(ITestOutputHelper output)
        {
            this.output = output;
        }


        public static IEnumerable<object[]> LoadData(string location)
        {
            return LoadTestData(location);
        }

        [Theory]
        [MemberData(nameof(LoadData), "85")]
        public void ZPG(Root root)
        {
            RunTest(output, root);
        }

        [Theory]
        [MemberData(nameof(LoadData), "95")]
        public void ZPGX(Root root)
        {
            RunTest(output, root);
        }

        [Theory]
        [MemberData(nameof(LoadData), "8d")]
        public void ABS(Root root)
        {
            RunTest(output, root);
        }

        [Theory]
        [MemberData(nameof(LoadData), "9d")]
        public void ABSX(Root root)
        {
            RunTest(output, root);
        }

        [Theory]
        [MemberData(nameof(LoadData), "99")]
        public void ABSY(Root root)
        {
            RunTest(output, root);
        }

        [Theory]
        [MemberData(nameof(LoadData), "81")]
        public void INDX(Root root)
        {
            RunTest(output, root);
        }

        [Theory]
        [MemberData(nameof(LoadData), "91")]
        public void INDY(Root root)
        {
            RunTest(output, root);
        }
    }
}