//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System.ComponentModel.DataAnnotations;
using System.Data.Common;
using System.Globalization;
using System.Text;

namespace NosCore.Shared.Configuration
{
    public class SqlConnectionConfiguration
    {
        [Required]
        public string? Host { get; set; }

        [Range(1, ushort.MaxValue)]
        public ushort Port { get; set; }

        [Required]

        public string? Database { get; set; }

        [Required]

        public string? Username { get; set; }

        [Required]
        public string? Password { get; set; }

        public string ConnectionString
        {
            get
            {
                var connection = new StringBuilder();
                DbConnectionStringBuilder.AppendKeyValuePair(connection, nameof(Host), Host);
                DbConnectionStringBuilder.AppendKeyValuePair(connection, nameof(Port), Port.ToString(CultureInfo.InvariantCulture));
                DbConnectionStringBuilder.AppendKeyValuePair(connection, nameof(Database), Database);
                DbConnectionStringBuilder.AppendKeyValuePair(connection, nameof(Username), Username);
                DbConnectionStringBuilder.AppendKeyValuePair(connection, nameof(Password), Password);
                return connection.Append(';').ToString();
            }
        }
    }
}