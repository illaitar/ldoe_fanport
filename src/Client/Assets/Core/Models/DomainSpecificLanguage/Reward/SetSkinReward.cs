// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.SetSkinReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public abstract class SetSkinReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.Reward
    {
        // PORTED_RVA: 0x472773c
        public string SkinStackId { get; }

        // PORTED_RVA: 0x4722de8
        protected SetSkinReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            SkinStackId = descrNode.GetString("skin_stack_id", string.Empty);
        }

        // PORTED_RVA: 0x4727744
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            string skinId = GetSkinId(entity, arguments);
            SetSkinBoolFlag(entity, skinId);
            SetSkinRewardResult result = new SetSkinRewardResult(Type, GetSkinId(entity, arguments));
            result.SetViewId(ViewId);
            return result;
        }

        // PORTED_RVA: 0x472789c
        public virtual string GetSkinId(IEntity entity, IArguments arguments)
        {
            return SkinStackId;
        }

        protected abstract void SetSkinBoolFlag(IEntity entity, string skinInventoryStackId);
    }
}
