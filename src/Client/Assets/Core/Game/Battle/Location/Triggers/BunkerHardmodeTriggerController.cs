// PORTED_CLASS: Assets.Core.Game.Battle.Location.Triggers.BunkerHardmodeTriggerController
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Triggers
{
    public class BunkerHardmodeTriggerController : UseTriggerController
    {
        private LocationObjectController _locationObjectController;

        // PORTED_RVA: 0x4ac1024
        public Transform CachedTarget { get; private set; }

        // PORTED_RVA: 0x4ac1034
        public override string ControllerTag => "bunker_hard_mode";

        // PORTED_RVA: 0x4ac1074
        public override void Init(GameManager manager, BattleController battleController, LocationModel location, string triggerId, string requirementId, string playerRequirementId, int coords)
        {
            base.Init(manager, battleController, location, triggerId, requirementId, playerRequirementId, coords);
            _locationObject.SetAsPrimitiveProperty("trigger_id", triggerId);
            _locationObject.SetAsPrimitiveProperty("requirement_id", requirementId);
            _locationObjectController = new LocationObjectController(_locationObject, battleController.BattleContext);
            _locationObjectController.Init();
        }

        // PORTED_RVA: 0x4ac11c8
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

        // PORTED_RVA: 0x4ac12a4
        public override void Dispose()
        {
            base.Dispose();
            _locationObjectController.Dispose();
        }

        // PORTED_RVA: 0x4ac12c8
        public BunkerHardmodeTriggerController()
        {
        }
    }
}
