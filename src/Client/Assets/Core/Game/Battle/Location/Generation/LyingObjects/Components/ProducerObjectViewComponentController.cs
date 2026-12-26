// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.ProducerObjectViewComponentController
using Assets.Core.Any.Addressable;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers;
using Assets.Core.Manager;
using Assets.Core.Models.DataItems;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class ProducerObjectViewComponentController : LocationObjectModelComponentController<ProducerObjectViewComponentDescription>
    {
        private DataItem<sbyte> _state;
        private GameObject _visual;
        private Transform _root;

        // PORTED_RVA: 0x4b18d94
        public ProducerObjectViewComponentController(BattleContext context, ILocationObjectContainer container, LocationObjectModel locationObject, ProducerObjectViewComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
        }

        // PORTED_RVA: 0x4b18e0c
        protected override void OnInit()
        {
            _root = _locationObjectContainer.GetTransform();
            CreateVisual();
            if (_locationObject.Description.Components.TryGetValue(ComponentDescription.StateComponentId, out IObjectComponentDescription desc) && desc is LocationSbyteObjectComponentDescription sbyteDesc)
            {
                _state = sbyteDesc.GetLocationResource(_context.LocationModel, _locationObject);
                _state.OnChange += OnStateChanged;
                Apply(_state.GetValue());
            }
        }

        // PORTED_RVA: 0x4b193c4
        protected override void OnDispose()
        {
            if (_state != null)
            {
                _state.OnChange -= OnStateChanged;
            }
            _state = null;
            if (_visual != null)
            {
                Object.Destroy(_visual);
            }
            _visual = null;
        }

        // PORTED_RVA: 0x4b19028
        private void CreateVisual()
        {
            if (string.IsNullOrEmpty(ComponentDescription.VisualAddressable))
            {
                return;
            }
            BundleLoader loader = _context.ManagerModelView.LoadManager.GetLoader(LoaderType.Other);
            GameObject prefab = loader.GetLoadedOrGet<GameObject>(ComponentDescription.VisualAddressable);
            if (prefab == null)
            {
                return;
            }
            _visual = Object.Instantiate(prefab, _root, false);
            _root = _visual.transform;
        }

        // PORTED_RVA: 0x4b194ec
        private void OnStateChanged(sbyte oldValue, sbyte newValue)
        {
            Apply(newValue);
        }

        // PORTED_RVA: 0x4b19184
        private void Apply(sbyte stateIndex)
        {
            string stateName = ComponentDescription.GetStateName(stateIndex);
            foreach (ProducerObjectViewBinding binding in ComponentDescription.Bindings)
            {
                Transform target = string.IsNullOrEmpty(binding.Path) ? _root : _root.Find(binding.Path);
                if (target != null)
                {
                    bool on = stateName != null && binding.States.Contains(stateName);
                    Apply(binding, target, on);
                }
            }
        }

        // PORTED_RVA: 0x4b194f4
        private static void Apply(ProducerObjectViewBinding binding, Transform target, bool on)
        {
            switch (binding.Kind)
            {
                case ProducerObjectBindingKind.Active:
                    target.gameObject.SetActive(on);
                    break;
                case ProducerObjectBindingKind.AnimatorBool:
                    if (target.TryGetComponent(out Animator boolAnimator))
                    {
                        boolAnimator.SetBool(binding.Param, on);
                    }
                    break;
                case ProducerObjectBindingKind.AnimatorTrigger:
                    if (on && target.TryGetComponent(out Animator triggerAnimator))
                    {
                        triggerAnimator.SetTrigger(binding.Param);
                    }
                    break;
                case ProducerObjectBindingKind.Particles:
                    if (target.TryGetComponent(out ParticleSystem ps))
                    {
                        if (on)
                        {
                            ps.Play(true);
                        }
                        else
                        {
                            ps.Stop(true, ParticleSystemStopBehavior.StopEmitting);
                        }
                    }
                    break;
            }
        }
    }
}
