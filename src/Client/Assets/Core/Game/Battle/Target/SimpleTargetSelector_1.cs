// PORTED_CLASS: Assets.Core.Game.Battle.Target.SimpleTargetSelector`1
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Target
{
    public class SimpleTargetSelector<TTarget> where TTarget : global::Assets.Core.Game.Battle.Target.ISimpleTargetController<TTarget>
    {
        private readonly global::Assets.Core.Game.Battle.Target.ITargetDetector<TTarget> _detector;
        private readonly global::Assets.Core.Game.Battle.Target.ISelectionRankCalculator<TTarget> _rankCalculator;
        private readonly global::UnityEngine.Transform _self;
        private TTarget _target;
        private global::System.Action _lostAction;

        // PORTED_RVA: 0x7a98d74
        // PORTED_RVA: 0x7a98e24
        public event global::System.Action<TTarget> TargetChanged;

        // PORTED_RVA: 0x7a98ed4
        // PORTED_RVA: 0x7a98edc
        public TTarget Target
        {
            get => _target;
            private set
            {
                _target = value;
                if (TargetChanged != null)
                {
                    TargetChanged(_target);
                }
            }
        }

        // PORTED_RVA: 0x7a98f18
        public SimpleTargetSelector(global::Assets.Core.Game.Battle.Target.ITargetDetector<TTarget> detector, global::Assets.Core.Game.Battle.Target.ISelectionRankCalculator<TTarget> rankCalculator)
        {
            _detector = detector;
            _rankCalculator = rankCalculator;
            _self = detector.Self;
            _detector.ForceChange += Update;
            _lostAction = HideSelection;
        }

        // PORTED_RVA: 0x7a99108
        public void SetEnabled(bool enable)
        {
            if (enable)
            {
                Update();
            }
            else
            {
                _lostAction();
            }
        }

        // PORTED_RVA: 0x7a99128
        public void Update()
        {
            TTarget bestTarget = default;
            float bestRank = float.MinValue;
            foreach (TTarget target in _detector.Targets)
            {
                if (!target.CanCatch)
                {
                    continue;
                }
                float rank = _rankCalculator.Calculate(target, _self);
                if (rank > bestRank)
                {
                    bestTarget = target;
                    bestRank = rank;
                }
            }
            ChangeTarget(bestTarget);
        }

        // PORTED_RVA: 0x7a9942c
        private void ChangeTarget(TTarget target)
        {
            if (target == null)
            {
                _lostAction();
            }
            else
            {
                ShowSelection(target);
            }
        }

        // PORTED_RVA: 0x7a99460
        private void ShowSelection(TTarget target)
        {
            if (!object.ReferenceEquals(_target, target))
            {
                Target = target;
                _lostAction = HideSelection;
            }
        }

        // PORTED_RVA: 0x7a99508
        private void HideSelection()
        {
            Target = default;
            _lostAction = SkipSelectionHiding;
        }

        // PORTED_RVA: 0x7a99590
        private void SkipSelectionHiding()
        {
        }

        // PORTED_RVA: 0x7a99594
        public void Dispose()
        {
            Target = default;
            _detector.ForceChange -= Update;
            TargetChanged = null;
        }
    }
}
