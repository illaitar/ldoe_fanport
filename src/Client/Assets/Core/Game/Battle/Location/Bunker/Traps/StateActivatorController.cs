// PORTED_CLASS: Assets.Core.Game.Battle.Location.Bunker.Traps.StateActivatorController
using Assets.Core.Game.Battle.Target;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Traps;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Bunker.Traps
{
    public class StateActivatorController : TypedTrapControllerBase<TrapDescription>
    {
        private StateActivatorDescription _stateActivatorDescription;

        // PORTED_RVA: 0x4b8a99c
        public override void Init(GameManager manager, BattleController battleController, LocationModel location, TrapDescription trapDescription, string requirementId)
        {
            base.Init(manager, battleController, location, trapDescription, requirementId);
            _stateActivatorDescription = (StateActivatorDescription)trapDescription;
        }

        // PORTED_RVA: 0x4b8aaa8
        private void OnTriggerEnter(Collider triggerCollider)
        {
            DoorTriggerController component = triggerCollider.GetComponent<DoorTriggerController>();
            if (Inited && !(component == null))
            {
                CharacterModel characterModel = component.CharacterModel;
                if (_stateActivatorDescription.AvatarsFilter.Contains(characterModel.AvatarDescription.Id))
                {
                    characterModel.States.Activate(_stateActivatorDescription.State);
                }
            }
        }

        // PORTED_RVA: 0x4b8ac1c
        public StateActivatorController()
        {
        }
    }
}
