// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult.RewardResult
using System.Collections.Generic;
using Assets.Core.Game.Shop.RewardInfo;
using Core.Models.Typed;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Models.Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult
{
    public abstract class RewardResult : IRewardResult, ITyped
    {
        // PORTED_RVA: 0x473b7f4
        public IEither<IValue, IValue> Success { get; }

        // PORTED_RVA: 0x473b7fc
        public string Type { get; }

        // PORTED_RVA: 0x473b804
        // PORTED_RVA: 0x473b80c
        public string ViewId { get; private set; }

        // PORTED_RVA: 0x473b814
        public List<SingleRewardInfo> RewardData { get; } = new List<SingleRewardInfo>();

        // PORTED_RVA: 0x473adfc
        protected RewardResult(string type, IEither<IValue, IValue> success = null, string viewId = "", List<SingleRewardInfo> rewardData = null)
        {
            Type = type;
            ViewId = viewId;
            Success = success ?? ValueExtensions.Consts.EmptyRight;
            if (rewardData != null)
            {
                RewardData = rewardData;
            }
        }

        // PORTED_RVA: 0x471cd4c
        public void SetViewId(string viewId)
        {
            ViewId = viewId;
        }
    }
}
