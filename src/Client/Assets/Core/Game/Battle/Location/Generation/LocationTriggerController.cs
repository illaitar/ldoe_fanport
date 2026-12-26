// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LocationTriggerController
using Assets.Core.Game.Battle.Target;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation
{
    public class LocationTriggerController : global::Assets.Core.Game.Battle.Location.Generation.LocationDecorController
    {
        private bool _inited;

        // PORTED_RVA: 0x4ad5974
        public override void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Models.Users.LocationModel location, global::Assets.Core.Models.DecorObjects.Views.LocationDecorObjectView view)
        {
            base.Init(manager, battleController, location, view);
            SetupCollider();
            _inited = true;
        }

        // PORTED_RVA: 0x4ad59a0
        protected virtual void SetupCollider()
        {
            ((BoxCollider)Container.Collider).size = View.TriggerSize;
        }

        // PORTED_RVA: 0x4ad5a38
        private void OnTriggerEnter(global::UnityEngine.Collider other)
        {
            if (!_inited)
            {
                return;
            }
            DoorTriggerController component = other.GetComponent<DoorTriggerController>();
            if (component != null && !component.CharacterModel.IsDead && View.TriggerAvatars.Contains(component.CharacterModel.AvatarDescription.Id))
            {
                TriggerEnter(component);
            }
        }

        // PORTED_RVA: 0x4ad5b5c
        protected virtual void TriggerEnter(global::Assets.Core.Game.Battle.Target.DoorTriggerController controller)
        {
            LocationModel.SetTrigger(View.TriggerId, true);
        }

        // PORTED_RVA: 0x4ad5b8c
        private void OnTriggerExit(global::UnityEngine.Collider other)
        {
            if (!_inited)
            {
                return;
            }
            DoorTriggerController component = other.GetComponent<DoorTriggerController>();
            if (component != null && View.TriggerAvatars.Contains(component.CharacterModel.AvatarDescription.Id))
            {
                TriggerExit(component);
            }
        }

        // PORTED_RVA: 0x4ad5c94
        protected virtual void TriggerExit(global::Assets.Core.Game.Battle.Target.DoorTriggerController controller)
        {
            LocationModel.SetTrigger(View.TriggerId, false);
        }

        // PORTED_RVA: 0x4ad05fc
        public LocationTriggerController()
        {
        }
    }
}
