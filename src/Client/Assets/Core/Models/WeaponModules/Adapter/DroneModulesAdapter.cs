// PORTED_CLASS: Assets.Core.Models.WeaponModules.Adapter.DroneModulesAdapter
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.PlayerDrone;
using Assets.Core.Models.Users;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;

namespace Assets.Core.Models.WeaponModules.Adapter
{
    public class DroneModulesAdapter : IWeaponModulesAdapter
    {
        // PORTED_RVA: 0x5b7834c
        public async IAwaiter<IEither<IValue, IValue>> SetModules(Player player, IDictionary<string, string> slotsToSet)
        {
            Dictionary<string, object> dict = slotsToSet.ToDictionary(kvp => kvp.Key, kvp => (object)kvp.Value);
            return await DroneSender.SetModules(player, dict);
        }

        // PORTED_RVA: 0x5b78434
        public DroneModulesAdapter()
        {
        }
    }
}
