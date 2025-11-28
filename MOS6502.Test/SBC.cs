using static MOS6502.Test.JsonSerialization;
using static CPU6502.Test.Common;
using Xunit.Abstractions;

namespace CPU6502.Test
{
    public class SBC
    {
        private readonly ITestOutputHelper output;

        public SBC(ITestOutputHelper output)
        {
            this.output = output;
        }


        public static IEnumerable<object[]> LoadData(string location)
        {
            return LoadTestData(location);
        }

        [Theory]
        [MemberData(nameof(LoadData), "e9")]
        public void IMD(Root root)
        {
            RunTest(output, root);
        }

        [Theory]
        [MemberData(nameof(LoadData), "e5")]
        public void ZPG(Root root)
        {
            RunTest(output, root);
        }

        [Theory]
        [MemberData(nameof(LoadData), "f5")]
        public void ZPGX(Root root)
        {
            RunTest(output, root);
        }

        [Theory]
        [MemberData(nameof(LoadData), "ed")]
        public void ABS(Root root)
        {
            RunTest(output, root);
        }

        [Theory]
        [MemberData(nameof(LoadData), "fd")]
        public void ABSX(Root root)
        {
            RunTest(output, root);
        }

        [Theory]
        [MemberData(nameof(LoadData), "f9")]
        public void ABSY(Root root)
        {
            RunTest(output, root);
        }

        [Theory]
        [MemberData(nameof(LoadData), "e1")]
        public void INDX(Root root)
        {
            RunTest(output, root);
        }

        [Theory]
        [MemberData(nameof(LoadData), "f1")]
        public void INDY(Root root)
        {
            RunTest(output, root);
        }
    }
}