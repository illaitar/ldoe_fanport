// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LocationMultiTriggerController
using Assets.Core.Game.Battle.Target;
using Assets.Core.Models.DecorObjects.Views;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation
{
    public class LocationMultiTriggerController : global::Assets.Core.Game.Battle.Location.Generation.LocationDecorController
    {
        private bool _inited;
        private bool _changed;
        private bool _lastState;
        private int _activeColliders;

        // PORTED_RVA: 0x4ad2b94
        public override void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Models.Users.LocationModel location, global::Assets.Core.Models.DecorObjects.Views.LocationDecorObjectView view)
        {
            base.Init(manager, battleController, location, view);
            foreach (LocationMultiTriggerItemView collider in ((LocationMultiTriggerView)View).Colliders)
            {
                BoxCollider boxCollider = Container.GameObject.AddComponent<BoxCollider>();
                boxCollider.isTrigger = true;
                boxCollider.center = collider.Center;
                boxCollider.size = collider.Size;
            }
            _inited = true;
        }

        // PORTED_RVA: 0x4ad2dc4
        private void OnTriggerEnter(global::UnityEngine.Collider other)
        {
            if (!_inited)
            {
                return;
            }
            DoorTriggerController component = other.GetComponent<DoorTriggerController>();
            if (component != null && !component.CharacterModel.IsDead && View.TriggerAvatars.Contains(component.CharacterModel.AvatarDescription.Id))
            {
                _changed = true;
                _activeColliders++;
            }
        }

        // PORTED_RVA: 0x4ad2edc
        private void OnTriggerExit(global::UnityEngine.Collider other)
        {
            if (!_inited)
            {
                return;
            }
            DoorTriggerController component = other.GetComponent<DoorTriggerController>();
            if (component != null && View.TriggerAvatars.Contains(component.CharacterModel.AvatarDescription.Id))
            {
                _changed = true;
                _activeColliders--;
            }
        }

        // PORTED_RVA: 0x4ad2fd8
        private void Update()
        {
            if (_inited && _changed)
            {
                _changed = false;
                bool flag = _activeColliders > 0;
                if (_lastState != flag)
                {
                    _lastState = flag;
                    LocationModel.SetTrigger(View.TriggerId, flag);
                }
            }
        }

        // PORTED_RVA: 0x4ad3044
        public override void Dispose()
        {
            _inited = false;
            base.Dispose();
        }

        // PORTED_RVA: 0x4ad304c
        public LocationMultiTriggerController()
        {
        }
    }
}
