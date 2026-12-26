// PORTED_CLASS: Assets.Core.Game.Battle.Location.Bunker.Triggers.StateTriggerController
using Assets.Core.Game.Battle.Target;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Bunker.Triggers
{
    public class StateTriggerController : TriggerController
    {
        public bool IsPlayerTrigger;

        // PORTED_RVA: 0x4b864ec
        private void OnTriggerEnter(Collider other)
        {
            if (!Inited)
            {
                return;
            }
            if (IsPlayerTrigger)
            {
                DoorTriggerController component = other.GetComponent<DoorTriggerController>();
                if (component == null || component.ControllerTag != "player" || component.CharacterController.IsDead)
                {
                    return;
                }
            }
            if (Requirement == null || Requirement.Check(Location))
            {
                Location.SetTrigger(Trigger, true);
            }
        }

        // PORTED_RVA: 0x4b86678
        private void OnTriggerExit(Collider other)
        {
            if (!Inited)
            {
                return;
            }
            if (IsPlayerTrigger)
            {
                DoorTriggerController component = other.GetComponent<DoorTriggerController>();
                if (component == null || component.ControllerTag != "player" || component.CharacterController.IsDead)
                {
                    return;
                }
            }
            if (Requirement == null || Requirement.Check(Location))
            {
                Location.SetTrigger(Trigger, false);
            }
        }

        // PORTED_RVA: 0x4b86804
        public override void Dispose()
        {
        }

        // PORTED_RVA: 0x4b86808
        public StateTriggerController()
        {
        }
    }
}
