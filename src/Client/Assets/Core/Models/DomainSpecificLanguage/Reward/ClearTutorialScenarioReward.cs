// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.ClearTutorialScenarioReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class ClearTutorialScenarioReward : Reward
    {
        private readonly string _scenario;

        // PORTED_RVA: 0x46cf6b0
        public ClearTutorialScenarioReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _scenario = descrNode.GetString("scenario", "");
        }

        // PORTED_RVA: 0x46cf740
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            entity.Context.TutorialScenarioModelView.ClearScenario(_scenario);
            return new EmptyRewardResult(Type);
        }
    }
}
