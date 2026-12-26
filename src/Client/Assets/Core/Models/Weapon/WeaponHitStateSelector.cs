// PORTED_CLASS: Assets.Core.Models.Weapon.WeaponHitStateSelector
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Models.Weapon
{
    public abstract class WeaponHitStateSelector : TypedDescription
    {
        public List<int> HitStates { get; private set; }
        public int CurrentHitState { get; protected set; }

        // PORTED_RVA: 0x5b78db4
        public WeaponHitStateSelector(IDictionary<string, object> descrNode)
            : base(null, descrNode)
        {
            HitStates = descrNode.GetIntList("states_count");
        }

        public abstract int GetCurrentHitState();
    }
}
