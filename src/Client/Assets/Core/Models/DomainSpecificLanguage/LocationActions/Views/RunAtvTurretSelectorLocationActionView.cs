// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.RunAtvTurretSelectorLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Target;
using Assets.Core.Game.Battle.Transport;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    internal class RunAtvTurretSelectorLocationActionView : LocationActionView<RunAtvTurretSelectorLocationAction, RunAtvTurretSelectorLocationActionViewDescription>
    {
        private const float RotationSpeedModifier = 10f;
        protected readonly GeneralTransportController _transportController;
        protected AtvTurretContainer _root;
        private AtvTurretTargetSelector _selector;

        // PORTED_RVA: 0x4647198
        public RunAtvTurretSelectorLocationActionView(GameManager manager, BattleController battleController, RunAtvTurretSelectorLocationAction action)
            : base(manager, battleController, action)
        {
            _transportController = BattleController.LocationController.ObjectsCollection.LocationTransports[Action.Transport];
            _transportController.TransportStateChanged += OnTransportStateChanged;
            Action.OnUpdate += OnUpdate;
        }

        // PORTED_RVA: 0x4647334
        private void OnTransportStateChanged()
        {
            Quaternion localRotation = Quaternion.identity;
            if (_root != null)
            {
                localRotation = _root.RotationTransform.localRotation;
            }
            _root = null;
            ResolveHarpoonTargetSelector();
            if (_root != null)
            {
                _root.RotationTransform.localRotation = localRotation;
            }
        }

        // PORTED_RVA: 0x46474f4
        protected override void OnInit()
        {
            base.OnInit();
            ResolveHarpoonTargetSelector();
        }

        // PORTED_RVA: 0x4647498
        private void ResolveHarpoonTargetSelector()
        {
            if (CheckStack() && TryResolveSelector(out AtvTurretTargetSelector selector))
            {
                _selector = selector;
                Action.SetSelector(selector);
            }
        }

        // PORTED_RVA: 0x4647694
        private void OnUpdate(double time)
        {
            if (_selector.Target != null)
            {
                LookAtTarget(time);
            }
        }

        // PORTED_RVA: 0x4647704
        private void LookAtTarget(double deltaTime)
        {
            if (!TryGetRoot(out AtvTurretContainer root))
            {
                return;
            }

            float currentWorldY = root.RotationTransform.eulerAngles.y;
            float currentLocalY = root.RotationTransform.localEulerAngles.y;
            Vector3 direction = _selector.Target.Transform.position - root.RotationTransform.position;
            float targetWorldY = Quaternion.LookRotation(direction, Vector3.up).eulerAngles.y;
            float targetLocalY = targetWorldY - (currentWorldY - currentLocalY);
            root.RotationTransform.localRotation = Quaternion.Lerp(root.RotationTransform.localRotation, Quaternion.Euler(Vector3.up * targetLocalY), (float)deltaTime * RotationSpeedModifier);
        }

        // PORTED_RVA: 0x46479d8
        private bool TryGetRoot(out AtvTurretContainer root)
        {
            root = null;
            if (_root != null)
            {
                root = _root;
                return true;
            }

            IPlaceholderOwner placeholderOwner = _transportController.CurrentPlaceholderOwner;
            if (placeholderOwner.TryGetPlaceholder(ViewDescription.PrefabName, out Transform placeholder) && placeholder.TryGetComponent(out root))
            {
                _root = root;
                return true;
            }

            return false;
        }

        // PORTED_RVA: 0x4647544
        private bool CheckStack()
        {
            return Action.Transport.ModuleBox.ContainsId(ViewDescription.StackId);
        }

        // PORTED_RVA: 0x46475a8
        protected bool TryResolveSelector(out AtvTurretTargetSelector selector)
        {
            selector = null;
            if (!TryGetRoot(out AtvTurretContainer root))
            {
                return false;
            }

            if (root.Selector == null)
            {
                return false;
            }

            selector = root.Selector;
            selector.gameObject.SetActive(true);
            return true;
        }

        // PORTED_RVA: 0x4647b6c
        protected override void OnActionComplete(ILocationAction action)
        {
            if (_root != null)
            {
                _root.AnimateReturning();
                _root.Selector.gameObject.SetActive(false);
            }

            Action.OnUpdate -= OnUpdate;
            _transportController.TransportStateChanged -= OnTransportStateChanged;
        }
    }
}
