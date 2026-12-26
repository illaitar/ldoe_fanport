// PORTED_CLASS: Assets.Core.Game.Battle.Location.Bunker.Triggers.ExitTriggerController
using Assets.Core.Game.Battle.Target;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Bunker.Triggers
{
    public class ExitTriggerController : TriggerController
    {
        public bool IsPlayerTrigger;

        // PORTED_RVA: 0x4b86354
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
                Location.SetTrigger(Trigger, true);
            }
        }

        // PORTED_RVA: 0x4b864e0
        public override void Dispose()
        {
        }

        // PORTED_RVA: 0x4b864e4
        public ExitTriggerController()
        {
        }
    }
}
