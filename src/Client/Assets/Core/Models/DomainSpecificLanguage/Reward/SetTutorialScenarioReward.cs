// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.SetTutorialScenarioReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class SetTutorialScenarioReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.Reward
    {
        private readonly string _scenario;

        // PORTED_RVA: 0x46cf9cc
        public SetTutorialScenarioReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _scenario = descrNode.GetString("scenario", string.Empty);
        }

        // PORTED_RVA: 0x46cfa5c
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            entity.Context.TutorialScenarioModelView.SetScenario(_scenario);
            return new EmptyRewardResult(Type);
        }
    }
}
