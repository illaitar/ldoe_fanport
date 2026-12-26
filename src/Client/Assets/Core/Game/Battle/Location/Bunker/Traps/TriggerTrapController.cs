// PORTED_CLASS: Assets.Core.Game.Battle.Location.Bunker.Traps.TriggerTrapController
using System.Collections.Generic;
using Assets.Core.Game.Battle.Target;
using Assets.Core.Models.Traps;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Bunker.Traps
{
    public class TriggerTrapController : TypedTrapControllerBase<TriggerTrapDescription>
    {
        private readonly HashSet<DoorTriggerController> _triggeredControllers = new HashSet<DoorTriggerController>();

        // PORTED_RVA: 0x4b8addc
        private void OnTriggerEnter(Collider other)
        {
            DoorTriggerController component = other.GetComponent<DoorTriggerController>();
            if (CheckOnTrigger(component))
            {
                _triggeredControllers.Add(component);
                Description.TargetEnterReward.Award(component.CharacterModel);
                TriggerEnter();
            }
        }

        // PORTED_RVA: 0x4b86c14
        protected virtual void TriggerEnter()
        {
        }

        // PORTED_RVA: 0x4b8af30
        private void OnTriggerExit(Collider other)
        {
            DoorTriggerController component = other.GetComponent<DoorTriggerController>();
            if (Inited && _triggeredControllers.Contains(component))
            {
                _triggeredControllers.Remove(component);
                Description.TargetExitReward.Award(component.CharacterModel);
                TriggerExit();
            }
        }

        // PORTED_RVA: 0x4b8b090
        protected virtual void TriggerExit()
        {
        }

        // PORTED_RVA: 0x4b86c1c
        public TriggerTrapController()
        {
        }
    }
}
