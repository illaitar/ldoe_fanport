// PORTED_CLASS: Assets.Core.Game.Battle.Location.Triggers.BunkerTerminalTriggerController
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Triggers
{
    public class BunkerTerminalTriggerController : UseTriggerController
    {
        public Transform Target;

        // PORTED_RVA: 0x4ac15e8
        public Transform CachedTarget { get; private set; }

        // PORTED_RVA: 0x4ac15f8
        public override string ControllerTag => "bunker_terminal";

        // PORTED_RVA: 0x4ac1638
        public override void Init(GameManager manager, BattleController battleController, LocationModel location, string triggerId, string requirementId, string playerRequirementId, int coords)
        {
            base.Init(manager, battleController, location, triggerId, requirementId, playerRequirementId, coords);
            _locationObject.SetAsPrimitiveProperty("trigger_id", triggerId);
            _locationObject.SetAsPrimitiveProperty("requirement_id", requirementId);
            _locationObject.SetAsPrimitiveProperty("player_requirement_id", playerRequirementId);
            _locationObject.SetAsPrimitiveProperty("use_point", Target.position);
        }

        // PORTED_RVA: 0x4ac17ac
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

        // PORTED_RVA: 0x4ac15e0
        public BunkerTerminalTriggerController()
        {
        }
    }
}
