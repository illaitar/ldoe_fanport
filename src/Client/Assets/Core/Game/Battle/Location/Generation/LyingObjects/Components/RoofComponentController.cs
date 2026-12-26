// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.RoofComponentController
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Any.Addressable;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers;
using Assets.Core.Manager;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class RoofComponentController : LocationObjectModelComponentController<RoofObjectComponentDescription>
    {
        private bool _hasTrigger;
        private string _triggerId;
        private float _delay;
        private RoofObjectComponentDescription _description;
        private readonly List<GameObject> _roof = new List<GameObject>();
        private ITimer _timer = EmptyTimer.Instance;

        // PORTED_RVA: 0x4b1bf48
        public RoofComponentController(BattleContext context, ILocationObjectContainer container, LocationObjectModel locationObject, RoofObjectComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
        }

        // PORTED_RVA: 0x4b1c080
        protected override void OnInit()
        {
            _description = ResolveDescription();
            _delay = (_description.DeclaresDelay ? _description : ComponentDescription).Delay;
            Transform parent = ((MonoBehaviour)_locationObjectContainer).transform;
            BundleLoader loader = _context.ManagerModelView.LoadManager.GetLoader(LoaderType.Builder);
            GameObject prefab = loader.Get<GameObject>(_description.PrefabAddressables);
            foreach (RoofPart part in _description.Parts)
            {
                GameObject instance = Object.Instantiate(prefab, parent);
                Transform transform = instance.transform;
                transform.localPosition = part.Position;
                transform.localScale = part.Scale;
                _roof.Add(instance);
            }

            loader.ReleaseAsset(_description.PrefabAddressables);
            string triggerId = (_description.DeclaresTriggerId ? _description : ComponentDescription).TriggerId;
            string componentWithTriggerId = (_description.DeclaresComponentWithTriggerId ? _description : ComponentDescription).ComponentWithTriggerId;
            if (!string.IsNullOrEmpty(triggerId))
            {
                _triggerId = triggerId;
            }
            else
            {
                if (!_locationObject.Description.Components.ContainsKey(componentWithTriggerId))
                {
                    _hasTrigger = false;
                    return;
                }

                _triggerId = _locationObject.Description.Components.Get<ITriggerComponentDescription>(componentWithTriggerId).GetTriggerId(_context.LocationModel, _locationObject);
            }

            _hasTrigger = true;
            _context.LocationModel.TriggerChanged += OnTriggerChanged;
            SetActiveRoof(!_context.LocationModel.CheckTrigger(_triggerId));
        }

        // PORTED_RVA: 0x4b1c650
        private RoofObjectComponentDescription ResolveDescription()
        {
            if (!string.IsNullOrEmpty(_locationObject.RoofComponentId)
                && _context.References.LocationObjectComponents.TryGetValue(_locationObject.RoofComponentId, out IObjectComponentDescription component)
                && component is RoofObjectComponentDescription roofDescription)
            {
                return roofDescription;
            }

            return ComponentDescription;
        }

        // PORTED_RVA: 0x4b1c860
        private void OnTriggerChanged(string triggerId, bool value)
        {
            if (triggerId != _triggerId)
            {
                return;
            }

            _timer.Stop();
            _timer = EmptyTimer.Instance;
            if (!value || _delay <= 0f)
            {
                SetActiveRoof(!value);
                return;
            }

            _timer = _context.ManagerModelView.Timers.BuildTimer(_delay, DelayedHideRoof);
        }

        // PORTED_RVA: 0x4b1cacc
        private void DelayedHideRoof(ITimer _)
        {
            SetActiveRoof(false);
        }

        // PORTED_RVA: 0x4b1c72c
        private void SetActiveRoof(bool isActive)
        {
            foreach (GameObject roofObject in _roof)
            {
                roofObject.SetSafeActive(isActive);
            }
        }

        // PORTED_RVA: 0x4b1cad4
        protected override void OnDispose()
        {
            _timer.Stop();
            _timer = EmptyTimer.Instance;
            if (_hasTrigger)
            {
                _context.LocationModel.TriggerChanged -= OnTriggerChanged;
            }

            foreach (GameObject roofObject in _roof)
            {
                Object.Destroy(roofObject);
            }

            _roof.Clear();
        }
    }
}
