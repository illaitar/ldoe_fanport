// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.ForceResetEventModelReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Client.Models.Users.EventModel;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public sealed class ForceResetEventModelReward : Reward
    {
        private readonly string _model;

        // PORTED_RVA: 0x46f30e8
        public ForceResetEventModelReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _model = descrNode.GetString("model", string.Empty);
        }

        // PORTED_RVA: 0x46f3174
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            entity.Context.Player.EventModelStorage.GetModel<IEventModel>(_model).Reset();
            return new EmptyRewardResult(Type);
        }
    }
}
