// PORTED_CLASS: Assets.Core.Game.Battle.Location.HarpoonTargetSelector
using System;
using Assets.Core.Game.Battle.Target;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location
{
    internal class HarpoonTargetSelector : MonoBehaviour
    {
        [SerializeField]
        private TargetController _targetController;
        [SerializeField]
        private HarpoonTargetDetector _detector;
        private SimpleTargetSelector<IHarpoonTargetController> _targetSelector;
        private bool _suspended;

        // PORTED_RVA: 0x4abb9f8
        public event Action TargetChanged;

        // PORTED_RVA: 0x4abbb30
        public event Action Disabled;

        // PORTED_RVA: 0x4abbc68
        public IHarpoonTargetController Target { get; private set; }

        // PORTED_RVA: 0x4abbc78
        private void Awake()
        {
            _targetSelector = new SimpleTargetSelector<IHarpoonTargetController>(_detector, new HarpoonSelectionRankCalculator<IHarpoonTargetController>());
            _targetSelector.TargetChanged += OnTargetChanged;
        }

        // PORTED_RVA: 0x4abbdc4
        private void OnTargetChanged(IHarpoonTargetController controller)
        {
            Target = _targetSelector.Target;
            if (Target == null)
            {
                _targetController.Hide();
            }
            else
            {
                _targetController.Show(Target.Transform, Vector3.one * Target.Radius);
            }
            TargetChanged?.Invoke();
        }

        // PORTED_RVA: 0x4abbfb8
        public void Suspend()
        {
            _suspended = true;
            _detector.Suspend();
            _targetController.Hide();
            _targetSelector.SetEnabled(false);
        }

        // PORTED_RVA: 0x4abc048
        public void Resume()
        {
            _suspended = false;
            _detector.Resume();
            _targetSelector.SetEnabled(true);
        }

        // PORTED_RVA: 0x4abc0c4
        private void Update()
        {
            if (!_suspended)
            {
                _targetSelector.Update();
            }
        }

        // PORTED_RVA: 0x4abc128
        private void OnEnable()
        {
            _targetSelector.SetEnabled(true);
        }

        // PORTED_RVA: 0x4abc17c
        private void OnDisable()
        {
            _targetController.Hide();
            _targetSelector.SetEnabled(false);
            Disabled?.Invoke();
        }

        // PORTED_RVA: 0x4abc204
        private void OnDestroy()
        {
            _targetSelector.TargetChanged -= OnTargetChanged;
            TargetChanged = null;
            Disabled = null;
            _targetSelector.Dispose();
            _targetController.Dispose();
        }

        // PORTED_RVA: 0x4abc304
        public HarpoonTargetSelector()
        {
        }
    }
}
