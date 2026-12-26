// PORTED_CLASS: Assets.Core.Game.Battle.Location.Triggers.ShipTriggerController
using Assets.Core.Game.Battle.Target;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Triggers
{
    public class ShipTriggerController : LocationTriggerController
    {
        // PORTED_RVA: 0x4ac2554
        public override void Init(GameManager manager, BattleController battleController, LocationModel location, string triggerId, string requirementId, string playerRequirementId, int coords)
        {
            base.Init(manager, battleController, location, triggerId, requirementId, playerRequirementId, coords);
            Location.SetTrigger(Trigger, false);
        }

        // PORTED_RVA: 0x4ac258c
        private void OnTriggerEnter(Collider other)
        {
            if (Check(other))
            {
                Location.SetTrigger(Trigger, true);
            }
        }

        // PORTED_RVA: 0x4ac26bc
        private void OnTriggerExit(Collider other)
        {
            if (Check(other))
            {
                Location.SetTrigger(Trigger, false);
            }
        }

        // PORTED_RVA: 0x4ac25c8
        private bool Check(Collider other)
        {
            DoorTriggerController component = other.GetComponent<DoorTriggerController>();
            return component != null && !component.CharacterModel.IsDead && component.CharacterModel.AvatarDescription.Id == "player";
        }

        // PORTED_RVA: 0x4ac26f8
        public override bool CheckUse(CharacterModel model = default)
        {
            return Location.CheckTrigger(Trigger);
        }

        // PORTED_RVA: 0x4ac2718
        public override void Dispose()
        {
        }

        // PORTED_RVA: 0x4ac271c
        public ShipTriggerController()
        {
        }
    }
}
