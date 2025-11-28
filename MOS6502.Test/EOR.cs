using static MOS6502.Test.JsonSerialization;
using static CPU6502.Test.Common;
using Xunit.Abstractions;

namespace CPU6502.Test
{
    public class EOR
    {
        private readonly ITestOutputHelper output;

        public EOR(ITestOutputHelper output)
        {
            this.output = output;
        }


        public static IEnumerable<object[]> LoadData(string location)
        {
            return LoadTestData(location);
        }

        [Theory]
        [MemberData(nameof(LoadData), "49")]
        public void IMD(Root root)
        {
            RunTest(output, root);
        }

        [Theory]
        [MemberData(nameof(LoadData), "45")]
        public void ZPG(Root root)
        {
            RunTest(output, root);
        }

        [Theory]
        [MemberData(nameof(LoadData), "55")]
        public void ZPGX(Root root)
        {
            RunTest(output, root);
        }

        [Theory]
        [MemberData(nameof(LoadData), "4d")]
        public void ABS(Root root)
        {
            RunTest(output, root);
        }

        [Theory]
        [MemberData(nameof(LoadData), "5d")]
        public void ABSX(Root root)
        {
            RunTest(output, root);
        }

        [Theory]
        [MemberData(nameof(LoadData), "41")]
        public void INDX(Root root)
        {
            RunTest(output, root);
        }

        [Theory]
        [MemberData(nameof(LoadData), "51")]
        public void INDY(Root root)
        {
            RunTest(output, root);
        }
    }
}