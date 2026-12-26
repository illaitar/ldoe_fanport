// PORTED_CLASS: Assets.Core.Manager.GpgsAchievements.GpgsAmountProgressDescription
using System;
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver;
using Extensions;

namespace Assets.Core.Manager.GpgsAchievements
{
    internal sealed class GpgsAmountProgressDescription : GpgsAchievementProgressDescription
    {
        private sealed class Tracker : GpgsAchievementProgressTrackerBase<GpgsAmountProgressDescription>
        {
            private IAmountObserver _observer;

            // PORTED_RVA: 0x5892a20
            public Tracker(GpgsAchievementDescription achievement, GpgsAmountProgressDescription description)
                : base(achievement, description)
            {
            }

            // PORTED_RVA: 0x5892a80
            protected override void OnInit()
            {
                if (Manager == null || Manager.Player == null)
                {
                    return;
                }
                _observer = FactoryManager.Factory.Build<IAmountObserver>(Description.Amount.Type, Manager.Player, Description.Amount);
                _observer.Changed += OnAmountChanged;
                _observer.Attach();
            }

            // PORTED_RVA: 0x5892dc8
            protected override void OnRefresh()
            {
                if (Manager == null || Manager.Player == null)
                {
                    return;
                }
                int value = (int)Math.Floor(Description.Amount.Generate(Manager.Player, null));
                if (value >= Description.Minimum)
                {
                    SetProgressAtLeast(value);
                }
            }

            // PORTED_RVA: 0x5892f48
            protected override void OnDispose()
            {
                if (_observer == null)
                {
                    return;
                }
                _observer.Changed -= OnAmountChanged;
                _observer.Detach();
                _observer = null;
            }

            // PORTED_RVA: 0x58930c4
            private void OnAmountChanged(IAmountObserver observer)
            {
                Refresh();
            }
        }

        // PORTED_RVA: 0x58927ac
        public IAmount Amount { get; }

        // PORTED_RVA: 0x58927b4
        public int Minimum { get; }

        // PORTED_RVA: 0x58927bc
        public GpgsAmountProgressDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            IDictionary<string, object> amountNode = descrNode.GetNode("amount");
            Amount = FactoryManager.Factory.Build<IAmount>(amountNode.GetString("type", ""), amountNode);
            Minimum = Math.Max(1, descrNode.GetInt("minimum", 1));
        }

        // PORTED_RVA: 0x58929b8
        public override IGpgsAchievementProgressTracker CreateTracker(GpgsAchievementDescription achievement)
        {
            return new Tracker(achievement, this);
        }
    }
}
