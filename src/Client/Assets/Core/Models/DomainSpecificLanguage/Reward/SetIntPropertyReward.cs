// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.SetIntPropertyReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Property;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class SetIntPropertyReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.Reward
    {
        private readonly string _property;
        private readonly IAmount _amount;

        // PORTED_RVA: 0x4724538
        public SetIntPropertyReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _property = descrNode.GetString("property", string.Empty);
            _amount = BuildTyped<IAmount>(descrNode.GetValue("amount", 0));
        }

        // PORTED_RVA: 0x47246c0
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            entity.SetProperty(_property, new IntProperty((int)_amount.Generate(entity, arguments)));
            return EmptyRewardResult.Instance;
        }
    }
}
