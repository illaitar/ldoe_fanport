// PORTED_CLASS: Assets.Core.Game.Battle.Character.HealerCharacterController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character
{
    public class HealerCharacterController : global::Assets.Core.Game.Battle.Character.TraderCharacterController
    {
        // PORTED_RVA: 0x4bbedbc
        protected override void ResetAgression()
        {
        }

        // PORTED_RVA: 0x4bbedc0
        protected override void InitAggression()
        {
            Model.AggressionLevel = 0;
        }

        // PORTED_RVA: 0x4bbedd8
        public HealerCharacterController()
        {
        }
    }
}
