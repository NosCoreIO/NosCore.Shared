//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System.Text;
using NosCore.Shared.Enumerations;

namespace NosCore.Shared.I18N
{
    /// <summary>
    /// The Windows code page each language's client writes its text files and packets in.
    /// </summary>
    public static class RegionTypeEncoding
    {
        /// <summary>
        /// Gets the code page the client of <paramref name="region"/> uses for text.
        /// </summary>
        public static Encoding GetEncoding(this RegionType region) => region switch
        {
            RegionType.PL or RegionType.CS => CodePage(1250),
            RegionType.RU => CodePage(1251),
            RegionType.TR => CodePage(1254),
            _ => CodePage(1252),
        };

        private static Encoding CodePage(int page) => CodePagesEncodingProvider.Instance.GetEncoding(page)
            ?? Encoding.GetEncoding(page);
    }
}
