//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using Microsoft.VisualStudio.TestTools.UnitTesting;
using NosCore.Shared.Enumerations;

namespace NosCore.Shared.Tests
{
    [TestClass]
    public class CellonTypeTests
    {
        [TestMethod]
        [DataRow(CellonType.Hp, 0)]
        [DataRow(CellonType.Mp, 1)]
        [DataRow(CellonType.HpRecovery, 2)]
        [DataRow(CellonType.MpRecovery, 3)]
        [DataRow(CellonType.MpConsumption, 4)]
        [DataRow(CellonType.CriticalDamageDecrease, 5)]
        public void OptionsAreNumberedAsTheClientReadsThem(CellonType option, int number)
        {
            Assert.AreEqual(number, (int)option);
        }
    }
}
