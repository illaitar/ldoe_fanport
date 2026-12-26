// PORTED_CLASS: Assets.Core.Game.Battle.Location.Bunker.Triggers.TriggerController
using Assets.Core.Game.Battle.Location.Triggers;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;

namespace Assets.Core.Game.Battle.Location.Bunker.Triggers
{
    public class TriggerController : LocationTriggerController
    {
        public TriggerContainer Container;
        protected bool Inited;

        // PORTED_RVA: 0x4b858a4
        public override void Init(GameManager manager, BattleController battleController, LocationModel location, string triggerId, string requirementId, string playerRequirementId, int coords)
        {
            base.Init(manager, battleController, location, triggerId, requirementId, playerRequirementId, coords);
            Inited = true;
        }

        // PORTED_RVA: 0x4b868ec
        public override void Dispose()
        {
        }

        // PORTED_RVA: 0x4b868f0
        public override bool CheckUse(CharacterModel model = default)
        {
            if (Location.CheckTrigger(Trigger))
            {
                return false;
            }
            if (Requirement != null)
            {
                return Requirement.Check(Location);
            }
            return true;
        }

        // PORTED_RVA: 0x4b86260
        public TriggerController()
        {
        }
    }
}
