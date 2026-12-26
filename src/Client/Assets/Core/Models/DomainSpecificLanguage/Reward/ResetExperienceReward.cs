// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.ResetExperienceReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class ResetExperienceReward : Reward
    {
        private readonly string _resource;

        // PORTED_RVA: 0x47179ec
        public ResetExperienceReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _resource = descrNode.GetString("resource", "");
        }

        // PORTED_RVA: 0x4717a78
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            IExperienceResource resource = Resource(entity);
            int currentLevelIndex = resource.CurrentLevelIndex;
            resource.SetAmount(0.0);
            int recountedLevelIndex = resource.RecountedLevelIndex;
            if (recountedLevelIndex != currentLevelIndex)
            {
                resource.LevelUp(entity, recountedLevelIndex);
            }

            return new EmptyRewardResult(Type);
        }

        // PORTED_RVA: 0x4717cb0
        private IExperienceResource Resource(IEntity entity)
        {
            return entity.Get<IResourceCollection>("resources").Get<IExperienceResource>(_resource);
        }
    }
}
