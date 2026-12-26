// PORTED_CLASS: Assets.Core.Models.WeaponModules.Adapter.VoidModuleAdapter
using System.Collections.Generic;
using Assets.Core.Models.Users;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;

namespace Assets.Core.Models.WeaponModules.Adapter
{
    public class VoidModuleAdapter : IWeaponModulesAdapter
    {
        // PORTED_RVA: 0x5b78a5c
        public static VoidModuleAdapter Instance { get; } = new VoidModuleAdapter();

        // PORTED_RVA: 0x5b78ab4
#pragma warning disable CS1998
        public async IAwaiter<IEither<IValue, IValue>> SetModules(Player player, IDictionary<string, string> slotsToSet)
        {
            return new Right<IValue, IValue>(new StringValue("ok"));
        }
#pragma warning restore CS1998

        // PORTED_RVA: 0x5b78b64
        public VoidModuleAdapter()
        {
        }
    }
}
