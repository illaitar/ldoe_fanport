// PORTED_CLASS: Assets.Core.Game.Battle.Location.Triggers.ColliderLocationTriggerController
using Assets.Core.Game.Battle.Target;
using Assets.Core.Models.Characters;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Triggers
{
    public class ColliderLocationTriggerController : LocationTriggerController
    {
        [SerializeField]
        private bool _playerOnly;

        // PORTED_RVA: 0x4ac1888
        private void OnTriggerEnter(Collider other)
        {
            if (!_playerOnly || CheckPlayer(other))
            {
                Location.SetTrigger(Trigger, true);
            }
        }

        // PORTED_RVA: 0x4ac19a8
        private void OnTriggerExit(Collider other)
        {
            if (!_playerOnly || CheckPlayer(other))
            {
                Location.SetTrigger(Trigger, false);
            }
        }

        // PORTED_RVA: 0x4ac18cc
        private bool CheckPlayer(Collider other)
        {
            DoorTriggerController component = other.GetComponent<DoorTriggerController>();
            return component != null && component.CharacterModel.AvatarDescription.Id != "player";
        }

        // PORTED_RVA: 0x4ac19ec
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

        // PORTED_RVA: 0x4ac1ac8
        public override void Dispose()
        {
        }

        // PORTED_RVA: 0x4ac1acc
        public ColliderLocationTriggerController()
        {
        }
    }
}
