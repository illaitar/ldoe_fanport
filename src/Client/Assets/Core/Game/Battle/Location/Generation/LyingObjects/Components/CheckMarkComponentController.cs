// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.CheckMarkComponentController
using Assets.Core.Any.Addressable;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers;
using Assets.Core.Manager;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class CheckMarkComponentController : LocationObjectModelComponentController<CheckMarkObjectComponentDescription>
    {
        private GameObject _markerGo;
        private string _triggerComponentId;
        private readonly MonoBehaviour _container;
        private MinimapIconMarkContainer _markConroller;

        // PORTED_RVA: 0x4b09f28
        public CheckMarkComponentController(BattleContext context, ILocationObjectContainer container, LocationObjectModel locationObject, CheckMarkObjectComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
            _container = (MonoBehaviour)container;
        }

        // PORTED_RVA: 0x4b0a024
        protected override void OnInit()
        {
            _triggerComponentId = ComponentDescription.GetTriggerId(_context.LocationModel, _locationObject);
            _context.LocationModel.TriggerChanged += OnLocationTriggerChanged;
            BundleLoader loader = _context.ManagerModelView.LoadManager.GetLoader(LoaderType.Sfx);
            GameObject prefab = loader.Get<GameObject>(ComponentDescription.PrefabAddressables);
            _markerGo = Object.Instantiate(prefab, _container.transform);
            _markConroller = _markerGo.GetComponent<MinimapIconMarkContainer>();
            _markConroller.Init();
            UpdateMarker(true, ComponentDescription.CheckTrigger(_context.LocationModel, _locationObject));
        }

        // PORTED_RVA: 0x4b0a28c
        private void OnLocationTriggerChanged(string triggerId, bool value)
        {
            if (triggerId == _triggerComponentId)
            {
                UpdateMarker(false, value);
            }
        }

        // PORTED_RVA: 0x4b0a240
        private void UpdateMarker(bool immediately, bool value)
        {
            if (immediately)
            {
                if (_markConroller.Root.activeSelf != value)
                {
                    _markConroller.Root.SetActive(value);
                }
            }
            else if (value)
            {
                _markConroller.Show();
            }
            else
            {
                _markConroller.Hide();
            }
        }

        // PORTED_RVA: 0x4b0a2d8
        protected override void OnDispose()
        {
            if (_markConroller != null)
            {
                _markConroller.Dispose();
            }
            if (_context != null)
            {
                _context.LocationModel.TriggerChanged -= OnLocationTriggerChanged;
            }
            if (_markerGo != null)
            {
                Object.Destroy(_markerGo);
            }
        }
    }
}
