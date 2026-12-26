// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.SetBoolFlagReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class SetBoolFlagReward : Reward
    {
        private readonly string _flag;
        private readonly bool _value;

        // PORTED_RVA: 0x472310c
        public SetBoolFlagReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _flag = descrNode.GetString("flag", "");
            _value = descrNode.GetBool("value", false);
        }

        // PORTED_RVA: 0x47231d8
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            entity.Get<BoolFlags.BoolFlags>("bool_flags")[_flag].SetActive(_value);
            return new EmptyRewardResult(Type);
        }
    }
}
