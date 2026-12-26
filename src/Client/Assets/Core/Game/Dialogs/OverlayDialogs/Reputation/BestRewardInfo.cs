// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.BestRewardInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.Description;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.Reputation
{
    public readonly struct BestRewardInfo
    {
        public readonly ValueTuple<int, int> Indexes;
        public readonly ReputationBestRewardDescription Description;

        // PORTED_RVA: 0x4f5e998
        public BestRewardInfo(ValueTuple<int, int> indexes, ReputationBestRewardDescription description)
        {
            Indexes = indexes;
            Description = description;
        }

        // PORTED_RVA: 0x4f5e9a8
        public bool IsGreaterIndexThan(ValueTuple<int, int> otherIndexes)
        {
            return Indexes.Item1 != otherIndexes.Item1
                ? Indexes.Item1 > otherIndexes.Item1
                : Indexes.Item2 > otherIndexes.Item2;
        }
    }
}
