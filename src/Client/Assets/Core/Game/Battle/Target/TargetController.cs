// PORTED_CLASS: Assets.Core.Game.Battle.Target.TargetController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Target
{
    public class TargetController : global::Assets.Core.Game.ControllerBase
    {
        private static readonly int _targetManualTrigger;
        private static readonly int _targetAutoTrigger;
        private static readonly int _resetTrigger;
        public global::Assets.Core.Game.Battle.Target.TargetContainer Container;
        private global::UnityEngine.Transform _targetTransform;
        private global::System.Nullable<bool> _isManualMode;

        // PORTED_RVA: 0x4a74c88
        // PORTED_RVA: 0x4a74c90
        public bool ShowOnTarget { get; private set; }

        // PORTED_RVA: 0x4a75408
        static TargetController()
        {
            _targetManualTrigger = global::UnityEngine.Animator.StringToHash("TargetManual");
            _targetAutoTrigger = global::UnityEngine.Animator.StringToHash("TargetAuto");
            _resetTrigger = global::UnityEngine.Animator.StringToHash("Reset");
        }

        // PORTED_RVA: 0x4a74c98
        public void SetManualMode(bool isManual)
        {
            if (Container.Animator == null || _isManualMode == isManual)
            {
                return;
            }

            Container.Animator.ResetTrigger(_resetTrigger);
            Container.Animator.ResetTrigger(isManual ? _targetAutoTrigger : _targetManualTrigger);
            Container.Animator.SetTrigger(isManual ? _targetManualTrigger : _targetAutoTrigger);
            _isManualMode = isManual;
        }

        // PORTED_RVA: 0x4a74e70
        public void Show(global::UnityEngine.Vector3 position)
        {
            _targetTransform = null;
            Container.Transform.position = position;
            Container.SetGameObjectsActiveState(true);
            ShowOnTarget = true;
        }

        // PORTED_RVA: 0x4a74ef8
        public void Show(global::UnityEngine.Vector3 position, global::UnityEngine.Vector3 scale)
        {
            Container.Transform.localScale = scale;
            Show(position);
            ShowOnTarget = true;
        }

        // PORTED_RVA: 0x4a74f68
        public void Show(global::Assets.Core.Game.Battle.Target.ITargetController targetController, global::UnityEngine.Vector3 scale)
        {
            ApplySelectionStyle(targetController);
            _targetTransform = targetController.Transform;
            Container.Transform.localScale = scale;
            Container.SetGameObjectsActiveState(true);
            UpdateTargetTransformPosition();
            ShowOnTarget = true;
        }

        // PORTED_RVA: 0x4a7504c
        private void ApplySelectionStyle(global::Assets.Core.Game.Battle.Target.ITargetController targetController)
        {
            if (Container.State == null)
            {
                return;
            }

            int state = targetController is global::Assets.Core.Game.Battle.Target.IUseTargetSelectionStyleOwner styleOwner
                ? (int)styleOwner.Style
                : 0;
            Container.State.State = state;
        }

        // PORTED_RVA: 0x4a75174
        public void Show(global::UnityEngine.Transform transform, global::UnityEngine.Vector3 scale)
        {
            _targetTransform = transform;
            Container.Transform.localScale = scale;
            Container.SetGameObjectsActiveState(true);
            UpdateTargetTransformPosition();
            ShowOnTarget = true;
        }

        // PORTED_RVA: 0x4a75238
        public void StopFollow()
        {
            _targetTransform = null;
        }

        // PORTED_RVA: 0x4a75244
        public void Hide()
        {
            _targetTransform = null;
            ResetAnimatorParams();
            Container.SetGameObjectsActiveState(false);
            ShowOnTarget = false;
        }

        // PORTED_RVA: 0x4a7538c
        public void Update()
        {
            if (_targetTransform != null)
            {
                UpdateTargetTransformPosition();
            }
        }

        // PORTED_RVA: 0x4a75200
        private void UpdateTargetTransformPosition()
        {
            Container.Transform.position = _targetTransform.position;
        }

        // PORTED_RVA: 0x4a75280
        private void ResetAnimatorParams()
        {
            if (Container.Animator != null)
            {
                Container.Animator.ResetTrigger(_targetManualTrigger);
                Container.Animator.ResetTrigger(_targetAutoTrigger);
                Container.Animator.SetTrigger(_resetTrigger);
            }
            _isManualMode = null;
        }

        // PORTED_RVA: 0x4a75404
        public override void Dispose()
        {
            Hide();
        }

        // PORTED_RVA: 0x4a7306c
        public TargetController()
        {
        }
    }
}
