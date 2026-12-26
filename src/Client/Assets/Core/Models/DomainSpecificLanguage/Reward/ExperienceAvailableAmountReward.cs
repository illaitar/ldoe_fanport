// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.ExperienceAvailableAmountReward
using System;
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class ExperienceAvailableAmountReward : Reward
    {
        private readonly IAmount _amount;
        private readonly string _resource;
        private readonly bool _ignoreModifier;
        private readonly string _tag;
        private readonly bool _autoLevelUp;

        // PORTED_RVA: 0x46ec6c4
        public ExperienceAvailableAmountReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _amount = BuildTyped<IAmount>(descrNode.GetValue("amount", 1));
            _ignoreModifier = descrNode.GetBool("ignore_modifier", false);
            _resource = descrNode.GetString("resource", "experience");
            _tag = descrNode.GetString("tag", string.Empty);
            _autoLevelUp = descrNode.GetBool("auto_level_up", true);
        }

        // PORTED_RVA: 0x46ec90c
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            IArguments targetArguments = arguments == null ? new Arguments.Arguments() : arguments.Clone();
            targetArguments.Set("tag", _tag);
            ExperienceResource experience = entity.Get<IResourceCollection>("resources").Get<ExperienceResource>(_resource);
            int levelIndex = experience.CurrentLevelIndex;
            float amount = (float)_amount.Generate(entity, targetArguments);
            if (!_ignoreModifier)
            {
                double modifier = experience.Modifier.Generate(entity, targetArguments);
                double tagModifier = experience.TagModifier.Generate(entity, targetArguments);
                amount = (float)Math.Floor((modifier + tagModifier) * amount);
            }
            int maxExperience = experience.GetExperienceAmount(experience.AvailableLevelIndex);
            double newAmount = Math.Min(experience.GetAmount() + amount, (double)maxExperience);
            experience.SetAmount(newAmount);
            if (_autoLevelUp && levelIndex != experience.RecountedLevelIndex)
            {
                levelIndex = experience.RecountedLevelIndex;
                experience.LevelUp(entity, levelIndex);
            }
            return new ExperienceRewardResult(Type, amount, levelIndex);
        }
    }
}
