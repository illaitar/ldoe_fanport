// PORTED_CLASS: Assets.Core.Models.WeaponStats.WeaponStatDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;

namespace Assets.Core.Models.WeaponStats
{
    public class WeaponStatDescription : TypedDescription
    {
        // PORTED_RVA: 0x5b74784
        public WeaponStatDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }
    }
}
