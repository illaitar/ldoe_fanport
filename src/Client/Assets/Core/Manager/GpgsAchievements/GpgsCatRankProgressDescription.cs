// PORTED_CLASS: Assets.Core.Manager.GpgsAchievements.GpgsCatRankProgressDescription
using System;
using System.Collections.Generic;
using Assets.Core.Models.Cats;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Manager.GpgsAchievements
{
    internal sealed class GpgsCatRankProgressDescription : GpgsAchievementProgressDescription
    {
        private sealed class Tracker : GpgsAchievementProgressTrackerBase<GpgsCatRankProgressDescription>
        {
            private CatsModel _catsModel;

            // PORTED_RVA: 0x58945c4
            public Tracker(GpgsAchievementDescription achievement, GpgsCatRankProgressDescription description)
                : base(achievement, description)
            {
            }

            // PORTED_RVA: 0x5894624
            protected override void OnInit()
            {
                _catsModel = Manager?.Player?.CatsModel;
                if (_catsModel == null)
                {
                    return;
                }
                _catsModel.CatAdded += OnCatAdded;
                _catsModel.CatGrownUp += OnCatGrownUp;
                _catsModel.CatChanged += OnCatChanged;
            }

            // PORTED_RVA: 0x58947a4
            protected override void OnRefresh()
            {
                if (_catsModel == null)
                {
                    return;
                }
                foreach (ValueTuple<int, CatInventoryStackBase> catInfo in _catsModel.GetCats())
                {
                    if (IsRankEnough(catInfo.Item2))
                    {
                        SetProgressAtLeast(1);
                        break;
                    }
                }
            }

            // PORTED_RVA: 0x5894b4c
            protected override void OnDispose()
            {
                if (_catsModel == null)
                {
                    return;
                }
                _catsModel.CatAdded -= OnCatAdded;
                _catsModel.CatGrownUp -= OnCatGrownUp;
                _catsModel.CatChanged -= OnCatChanged;
                _catsModel = null;
            }

            // PORTED_RVA: 0x5894cb0
            private void OnCatAdded(ValueTuple<int, CatInventoryStackBase> catInfo)
            {
                TrySetProgress(catInfo.Item2);
            }

            // PORTED_RVA: 0x5894d24
            private void OnCatGrownUp(ValueTuple<int, CatInventoryStackBase> catInfo)
            {
                TrySetProgress(catInfo.Item2);
            }

            // PORTED_RVA: 0x5894d2c
            private void OnCatChanged(CatInventoryStackBase stack)
            {
                TrySetProgress(stack);
            }

            // PORTED_RVA: 0x5894cb8
            private void TrySetProgress(CatInventoryStackBase stack)
            {
                if (IsRankEnough(stack))
                {
                    SetProgressAtLeast(1);
                }
            }

            // PORTED_RVA: 0x5894a78
            private bool IsRankEnough(CatInventoryStackBase stack)
            {
                if (stack == null)
                {
                    return false;
                }
                if (Description.AdultOnly && !(stack is CatInventoryStack))
                {
                    return false;
                }
                return _catsModel.CalculateRank(stack.Experience) >= Description.MinimumRank;
            }
        }

        // PORTED_RVA: 0x5894470
        public int MinimumRank { get; }

        // PORTED_RVA: 0x5894478
        public bool AdultOnly { get; }

        // PORTED_RVA: 0x5894480
        public GpgsCatRankProgressDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            MinimumRank = Math.Max(1, descrNode.GetInt("minimum_rank", 1));
            AdultOnly = descrNode.GetBool("adult_only", true);
        }

        // PORTED_RVA: 0x589455c
        public override IGpgsAchievementProgressTracker CreateTracker(GpgsAchievementDescription achievement)
        {
            return new Tracker(achievement, this);
        }
    }
}
