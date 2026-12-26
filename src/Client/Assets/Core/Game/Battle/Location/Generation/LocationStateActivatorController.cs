// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LocationStateActivatorController
using Assets.Core.Game.Battle.Target;
using Assets.Core.Models.Traps;

namespace Assets.Core.Game.Battle.Location.Generation
{
    public class LocationStateActivatorController : global::Assets.Core.Game.Battle.Location.Generation.LocationDecorController
    {
        private bool _inited;
        private global::Assets.Core.Models.Traps.StateActivatorDescription _stateActivatorDescription;

        // PORTED_RVA: 0x4ad552c
        public override void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Models.Users.LocationModel location, global::Assets.Core.Models.DecorObjects.Views.LocationDecorObjectView view)
        {
            base.Init(manager, battleController, location, view);
            _stateActivatorDescription = (StateActivatorDescription)GameManager.References.Traps[View.Id];
            _inited = true;
        }

        // PORTED_RVA: 0x4ad566c
        private void OnTriggerEnter(global::UnityEngine.Collider other)
        {
            if (!_inited)
            {
                return;
            }
            DoorTriggerController component = other.GetComponent<DoorTriggerController>();
            if (component != null && _stateActivatorDescription.AvatarsFilter.Contains(component.CharacterModel.AvatarDescription.Id))
            {
                component.CharacterModel.States.Activate(_stateActivatorDescription.State);
            }
        }

        // PORTED_RVA: 0x4ad57ec
        private void OnTriggerExit(global::UnityEngine.Collider other)
        {
            if (!_inited)
            {
                return;
            }
            DoorTriggerController component = other.GetComponent<DoorTriggerController>();
            if (component != null && _stateActivatorDescription.AvatarsFilter.Contains(component.CharacterModel.AvatarDescription.Id))
            {
                component.CharacterModel.States.Deactivate(_stateActivatorDescription.State);
            }
        }

        // PORTED_RVA: 0x4ad596c
        public LocationStateActivatorController()
        {
        }
    }
}
