// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.ExperienceAmountReward
using System;
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Resources.Description;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class ExperienceAmountReward : Reward, IResourceReward, IReward, ITyped
    {
        private readonly IAmount _amount;
        private readonly bool _ignoreModifier;
        private readonly string _tag;
        private readonly bool _autoLevelUp;
        private readonly string _source;

        // PORTED_RVA: 0x46eb5d4
        public string Resource { get; }

        // PORTED_RVA: 0x46eb5dc
        public string ResourceId => Resource;

        // PORTED_RVA: 0x46eb5e4
        public ExperienceAmountReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _amount = BuildTyped<IAmount>(descrNode.GetValue("amount", 0));
            Resource = descrNode.GetString("resource", "experience");
            _ignoreModifier = descrNode.GetBool("ignore_modifier", false);
            _tag = descrNode.GetString("tag", string.Empty);
            _autoLevelUp = descrNode.GetBool("auto_level_up", true);
            _source = descrNode.GetString("source", null);
        }

        // PORTED_RVA: 0x46eb860
        public double GetExperienceAmountValue(IEntity entity, IArguments arguments)
        {
            return GetExperienceAmountValue(entity, arguments, Resource);
        }

        // PORTED_RVA: 0x46eb868
        private double GetExperienceAmountValue(IEntity entity, IArguments arguments, string resourceId)
        {
            IArguments targetArguments = arguments == null ? new Arguments.Arguments() : arguments.Clone();
            targetArguments.Set("tag", _tag);
            IExperienceResource experience = entity.Get<IResourceCollection>("resources").Get<IExperienceResource>(resourceId);
            double value = _amount.Generate(entity, targetArguments);
            if (_ignoreModifier)
            {
                return value;
            }
            double modifier = experience.Modifier.Generate(entity, targetArguments);
            double tagModifier = experience.TagModifier.Generate(entity, targetArguments);
            return Math.Floor(value * (modifier + tagModifier));
        }

        // PORTED_RVA: 0x46ebda8
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            double amount = GetExperienceAmountValue(entity, arguments, Resource);
            AddExperience(entity, Resource, amount);
            TrySpillover(entity, amount);
            IExperienceResource experience = entity.Get<IResourceCollection>("resources").Get<IExperienceResource>(Resource);
            return new ExperienceRewardResult(Type, amount, experience.CurrentLevelIndex);
        }

        // PORTED_RVA: 0x46ec01c
        private void AddExperience(IEntity entity, string resourceId, double amount)
        {
            IExperienceResource experience = entity.Get<IResourceCollection>("resources").Get<IExperienceResource>(resourceId);
            int currentLevelIndex = experience.CurrentLevelIndex;
            experience.SetAmount(experience.GetAmount() + amount);
            if (_autoLevelUp && currentLevelIndex != experience.RecountedLevelIndex)
            {
                experience.LevelUp(entity, experience.RecountedLevelIndex);
            }
        }

        // PORTED_RVA: 0x46ec3bc
        private void TrySpillover(IEntity entity, double amount)
        {
            IResourceCollection resources = entity.Get<IResourceCollection>("resources");
            ExperienceResourceDescription description = resources.Get<IExperienceResource>(Resource).GetDescription<ExperienceResourceDescription>();
            string spilloverResource = description.SpilloverResource;
            if (string.IsNullOrEmpty(spilloverResource))
            {
                return;
            }
            if (!string.IsNullOrEmpty(_source) && description.SpilloverBlockedSources.Contains(_source))
            {
                return;
            }
            if (resources.ContainsKey(spilloverResource))
            {
                AddExperience(entity, spilloverResource, amount);
            }
        }

        // PORTED_RVA: 0x46ec6bc
        public double GetAmount(IEntity entity, IArguments arguments = null)
        {
            return GetExperienceAmountValue(entity, arguments, Resource);
        }
    }
}
