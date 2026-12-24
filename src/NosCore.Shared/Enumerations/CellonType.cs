//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Shared.Enumerations
{
    // The client reads these numbers in an accessory's e_info.
    public enum CellonType : byte
    {
        Hp,
        Mp,
        HpRecovery,
        MpRecovery,
        MpConsumption,
        CriticalDamageDecrease
    }
}
