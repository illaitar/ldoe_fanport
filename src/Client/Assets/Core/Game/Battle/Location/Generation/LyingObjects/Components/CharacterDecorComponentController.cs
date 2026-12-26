// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.CharacterDecorComponentController
using System.Collections.Generic;
using Assets.Core.Any.Addressable;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers;
using Assets.Core.Manager;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class CharacterDecorComponentController : LocationObjectModelComponentController<CharacterDecorObjectComponentDescription>
    {
        private string _triggerComponentId;
        private readonly CharacterContainer _container;
        private readonly List<GameObject> _objects;

        // PORTED_RVA: 0x4b08b6c
        public CharacterDecorComponentController(BattleContext context, ILocationObjectContainer container, LocationObjectModel locationObject, CharacterDecorObjectComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
            _objects = new List<GameObject>();
            _container = (CharacterContainer)container;
        }

        // PORTED_RVA: 0x4b08cbc
        protected override void OnInit()
        {
            _triggerComponentId = ComponentDescription.GetTriggerId(_context.LocationModel, _locationObject);
            _context.LocationModel.TriggerChanged += OnLocationTriggerChanged;
            Transform root = _container.AnimatorController.gameObject.transform;
            BundleLoader loader = _context.ManagerModelView.LoadManager.GetLoader(LoaderType.Equip);
            foreach (KeyValuePair<string, string> pair in ComponentDescription.ItemsAddressables)
            {
                GameObject prefab = loader.Get<GameObject>(pair.Value);
                Transform parent = root.Find(pair.Key);
                GameObject instance = Object.Instantiate(prefab, parent);
                loader.ReleaseAsset(pair.Value);
                _objects.Add(instance);
            }
            UpdateMarker(ComponentDescription.CheckTrigger(_context.LocationModel, _locationObject));
        }

        // PORTED_RVA: 0x4b09270
        private void OnLocationTriggerChanged(string triggerId, bool value)
        {
            if (triggerId == _triggerComponentId)
            {
                UpdateMarker(value);
            }
        }

        // PORTED_RVA: 0x4b09090
        private void UpdateMarker(bool value)
        {
            foreach (GameObject obj in _objects)
            {
                obj.SetSafeActive(value);
            }
            if (!value)
            {
                return;
            }
            _container.AnimatorController.StopActionStance();
            _container.AnimatorController.ActivateWeapon(false);
            _container.AnimatorController.ActivateTool(false);
            int hash = Animator.StringToHash(ComponentDescription.AnimationId);
            _container.AnimatorController.StartAction(hash, ComponentDescription.AnimationIndex, 1f);
        }

        // PORTED_RVA: 0x4b092b8
        protected override void OnDispose()
        {
            if (_context != null)
            {
                _context.LocationModel.TriggerChanged -= OnLocationTriggerChanged;
            }
            foreach (GameObject obj in _objects)
            {
                Object.Destroy(obj);
            }
        }
    }
}
