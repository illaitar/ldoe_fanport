// PORTED_CLASS: Assets.Core.Game.Battle.Location.Triggers.BunkerGeneratorTriggerController
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;

namespace Assets.Core.Game.Battle.Location.Triggers
{
    public class BunkerGeneratorTriggerController : UseTriggerController
    {
        protected BunkerBattleController _bunkerBattleController;

        // PORTED_RVA: 0x4ac0c8c
        public override string ControllerTag => "bunker_generator";

        // PORTED_RVA: 0x4ac0ccc
        public override void Init(GameManager manager, BattleController battleController, LocationModel location, string triggerId, string requirementId, string playerRequirementId, int coords)
        {
            base.Init(manager, battleController, location, triggerId, requirementId, playerRequirementId, coords);
            _bunkerBattleController = (BunkerBattleController)battleController;
            if (!string.IsNullOrEmpty(RequirementId) && !Requirement.Check(Manager.Player))
            {
                Repaired();
            }
        }

        // PORTED_RVA: 0x4ac0eec
        public override bool CheckUse(CharacterModel model = default)
        {
            if (Requirement != null)
            {
                return Requirement.Check(Manager.Player);
            }
            return false;
        }

        // PORTED_RVA: 0x4ac0fb8
        public void Repair()
        {
            Repaired();
            Manager.SoundManager.PlaySound("sounds_other_start_engine");
        }

        // PORTED_RVA: 0x4ac0ea8
        public void Repaired()
        {
            if (!string.IsNullOrEmpty(Trigger))
            {
                Location.SetTrigger(Trigger, true);
            }
        }

        // PORTED_RVA: 0x4ac101c
        public BunkerGeneratorTriggerController()
        {
        }
    }
}
