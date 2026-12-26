// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.SelectableRewardsBoxRewardInfoContext
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Assets.Core.Game.Shop.RewardInfo
{
    public class SelectableRewardsBoxRewardInfoContext : IEquatable<SelectableRewardsBoxRewardInfoContext>
    {
        // PORTED_RVA: 0x48d0f30
        protected virtual Type EqualityContract => typeof(SelectableRewardsBoxRewardInfoContext);

        // PORTED_RVA: 0x48d0f90
        // PORTED_RVA: 0x48d0f98
        public int InfinityRewardIndex { get; set; }

        // PORTED_RVA: 0x48d0f20
        public SelectableRewardsBoxRewardInfoContext(int InfinityRewardIndex)
        {
            this.InfinityRewardIndex = InfinityRewardIndex;
        }

        // PORTED_RVA: 0x48d0fa0
        public override string ToString()
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Append("SelectableRewardsBoxRewardInfoContext");
            stringBuilder.Append(" { ");
            if (PrintMembers(stringBuilder))
            {
                stringBuilder.Append(' ');
            }
            stringBuilder.Append('}');
            return stringBuilder.ToString();
        }

        // PORTED_RVA: 0x48d1088
        protected virtual bool PrintMembers(StringBuilder builder)
        {
            RuntimeHelpers.EnsureSufficientExecutionStack();
            builder.Append("InfinityRewardIndex = ");
            builder.Append(InfinityRewardIndex.ToString());
            return true;
        }

        // PORTED_RVA: 0x48d1120
        public static bool operator !=(SelectableRewardsBoxRewardInfoContext left, SelectableRewardsBoxRewardInfoContext right)
        {
            return !(left == right);
        }

        // PORTED_RVA: 0x48d115c
        public static bool operator ==(SelectableRewardsBoxRewardInfoContext left, SelectableRewardsBoxRewardInfoContext right)
        {
            return left == (object)right || (left != null && left.Equals(right));
        }

        // PORTED_RVA: 0x48d117c
        public override int GetHashCode()
        {
            return EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295
                + EqualityComparer<int>.Default.GetHashCode(InfinityRewardIndex);
        }

        // PORTED_RVA: 0x48d1238
        public override bool Equals(object obj)
        {
            return Equals(obj as SelectableRewardsBoxRewardInfoContext);
        }

        // PORTED_RVA: 0x48d12c0
        public virtual bool Equals(SelectableRewardsBoxRewardInfoContext other)
        {
            return this == (object)other
                || (other != null && EqualityContract == other.EqualityContract && EqualityComparer<int>.Default.Equals(InfinityRewardIndex, other.InfinityRewardIndex));
        }

        // PORTED_RVA: 0x48d1414
        protected SelectableRewardsBoxRewardInfoContext(SelectableRewardsBoxRewardInfoContext original)
        {
            InfinityRewardIndex = original.InfinityRewardIndex;
        }

        // PORTED_RVA: 0x48d1448
        public void Deconstruct(out int InfinityRewardIndex)
        {
            InfinityRewardIndex = this.InfinityRewardIndex;
        }
    }
}
