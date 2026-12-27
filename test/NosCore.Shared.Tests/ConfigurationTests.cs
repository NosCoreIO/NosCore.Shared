//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------
using System.Data.Common;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NosCore.Shared.Configuration;

namespace NosCore.Shared.Tests
{
    [TestClass]
    public class ConfigurationTests
    {
        [TestMethod]
        public void AServerIsShownAsHostAndPort()
        {
            var server = new ServerConfiguration { Host = "127.0.0.1", Port = 4000 };

            Assert.AreEqual("127.0.0.1:4000", server.ToString());
        }

        [TestMethod]
        public void TheConnectionStringCarriesEveryField()
        {
            var sql = new SqlConnectionConfiguration
            {
                Host = "db",
                Port = 5432,
                Database = "noscore",
                Username = "user",
                Password = "secret",
            };

            Assert.AreEqual("Host=db;Port=5432;Database=noscore;Username=user;Password=secret;", sql.ConnectionString);
        }

        [TestMethod]
        [DataRow("se;cret")]
        [DataRow("se=cret")]
        [DataRow(" secret ")]
        [DataRow("'secret'")]
        [DataRow("se\"cr'et")]
        [DataRow("secret;Host=elsewhere")]
        public void APasswordIsReadBackFromTheConnectionStringAsItWasSet(string password)
        {
            var sql = new SqlConnectionConfiguration { Host = "db", Port = 5432, Database = "noscore", Username = "user", Password = password };

            var read = new DbConnectionStringBuilder { ConnectionString = sql.ConnectionString };

            Assert.AreEqual(password, read["Password"]);
            Assert.AreEqual("db", read["Host"]);
        }
    }
}
