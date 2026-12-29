// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.HysteresisZoneLocationObjectController
using Assets.Core.Game.Battle.Location.Generation.LocationTerrain;
using Assets.Core.Models.Property;
using UnityEngine;

namespace Assets.Core.Models.Users.LocationObject
{
    public class HysteresisZoneLocationObjectController : LocationObjectController
    {
        private GameObject _zone;
        private ActualProperty<bool> _activeProperty;

        // PORTED_RVA: 0x60767f0
        public HysteresisZoneLocationObjectController(ILocationObject locationObject, BattleContext context, LocationControllerGenerator generator)
            : base(locationObject, context)
        {
            _activeProperty = locationObject.GetProperty<ActualProperty<bool>>("active");
            _zone = generator?.ExitColliderObject;
        }

        // PORTED_RVA: 0x6076ab8
        protected override void OnInit()
        {
            OnPropertyChanged(_activeProperty);
            _activeProperty.Changed += OnPropertyChanged;
        }

        // PORTED_RVA: 0x6076b54
        private void OnPropertyChanged(IProperty property)
        {
            if (_zone == null)
            {
                return;
            }

            if (global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.IsEnabled
                && global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.Instance?.Manager?.Player?.GlobalMapMovement?.CurrentLevel == 0)
            {
                if (_zone.activeSelf)
                {
                    _zone.SetActive(false);
                }
                return;
            }

            bool active = _activeProperty.Value;
            if (_zone.activeSelf != active)
            {
                _zone.SetActive(active);
            }
        }

        // PORTED_RVA: 0x6076bf4
        protected override void OnDispose()
        {
            _activeProperty.Changed -= OnPropertyChanged;
        }
    }
}
