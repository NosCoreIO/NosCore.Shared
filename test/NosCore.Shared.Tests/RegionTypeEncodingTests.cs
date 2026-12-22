//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using Microsoft.VisualStudio.TestTools.UnitTesting;
using NosCore.Shared.Enumerations;
using NosCore.Shared.I18N;

namespace NosCore.Shared.Tests
{
    [TestClass]
    public class RegionTypeEncodingTests
    {
        // Each pair is a letter of the language and the byte its client's text files hold for it.
        [TestMethod]
        [DataRow(RegionType.EN, "£", (byte)0xA3)]
        [DataRow(RegionType.FR, "é", (byte)0xE9)]
        [DataRow(RegionType.ES, "ñ", (byte)0xF1)]
        [DataRow(RegionType.IT, "è", (byte)0xE8)]
        [DataRow(RegionType.IT, "ò", (byte)0xF2)]
        [DataRow(RegionType.DE, "ü", (byte)0xFC)]
        [DataRow(RegionType.DE, "ß", (byte)0xDF)]
        [DataRow(RegionType.PL, "ł", (byte)0xB3)]
        [DataRow(RegionType.CS, "ř", (byte)0xF8)]
        [DataRow(RegionType.TR, "ş", (byte)0xFE)]
        [DataRow(RegionType.TR, "ı", (byte)0xFD)]
        [DataRow(RegionType.RU, "ж", (byte)0xE6)]
        public void EachLanguageReadsItsClientLetters(RegionType region, string letter, byte code)
        {
            var encoding = region.GetEncoding();

            Assert.AreEqual(letter, encoding.GetString(new[] { code }));
            CollectionAssert.AreEqual(new[] { code }, encoding.GetBytes(letter));
        }
    }
}
