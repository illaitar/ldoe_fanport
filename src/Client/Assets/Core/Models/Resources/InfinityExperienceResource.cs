// PORTED_CLASS: Assets.Core.Models.Resources.InfinityExperienceResource
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources.Description;

namespace Assets.Core.Models.Resources
{
    public class InfinityExperienceResource : ExperienceResourceBase<InfinityExperienceResourceDescription>
    {
        private InfinityExperienceResourceDescription _infinityDescription;

        // PORTED_RVA: 0x5c15554
        public InfinityExperienceResource(string id, InfinityExperienceResourceDescription description, IDictionary<string, object> initNode, IEntity entity)
            : base(id, description, initNode, entity)
        {
        }

        // PORTED_RVA: 0x5c155cc
        public override int GetLevelIndex(double experienceValue, bool useRequirement = false)
        {
            IList<ExperienceLevelDescription> levels = Description.GetCurrentLevels(Entity, Entity.Context.Arguments);
            int maxIndex = levels.Count - 1;
            for (int i = 0; i < maxIndex; i++)
            {
                if (experienceValue < levels[i].ExperienceAmount)
                {
                    return i;
                }
            }
            return GetInfinityLevelIndex(experienceValue) + maxIndex;
        }

        // PORTED_RVA: 0x5c157ec
        private int GetInfinityLevelIndex(double experienceValue)
        {
            double maxExp = Description.GetCurrentMaxExperienceAmount(Entity, Entity.Context.Arguments);
            if (experienceValue < maxExp)
            {
                return 0;
            }
            double step = Description.InfinityLevelExperienceAmount.Generate(Entity, Entity.Context.Arguments);
            return (int)((experienceValue - maxExp) / step);
        }

        // PORTED_RVA: 0x5c15a0c
        protected override void InnerSetAmount(double value)
        {
            double oldValue = _experienceValue.GetValue();
            _experienceValue.SetValue(value);
            double newValue = _experienceValue.GetValue();
            if (oldValue != newValue)
            {
                CallAmountChanged(oldValue, _experienceValue.GetValue());
            }
            CallExperienceAmountChanged(oldValue, _experienceValue.GetValue(), 0.0);
        }

        // PORTED_RVA: 0x5c15af8
        public override void LevelUp(IEntity entity, int newLevelIndex)
        {
            int oldLevelIndex = _levelValue.GetValue();
            IList<ExperienceLevelDescription> levels = Description.GetCurrentLevels(Entity, Entity.Context.Arguments);
            int current = oldLevelIndex;
            while (current < newLevelIndex)
            {
                int next = current + 1;
                _levelValue.SetValue(next);
                IReward reward = current > levels.Count - 1
                    ? Description.InfinityLevelReward
                    : levels[current].Reward;
                reward.Award(entity, null);
                current = next;
            }
            _levelValue.SetValue(newLevelIndex);
            CallLevelChanged(oldLevelIndex, newLevelIndex);
        }

        // PORTED_RVA: 0x5c15e64
        public override int GetExperienceAmount(int levelIndex)
        {
            if (levelIndex < 0)
            {
                return 0;
            }

            IList<ExperienceLevelDescription> levels = Description.GetCurrentLevels(Entity, Entity.Context.Arguments);
            double maxExp = Description.GetCurrentMaxExperienceAmount(Entity, Entity.Context.Arguments);
            if (levelIndex < levels.Count - 1)
            {
                return levels[levelIndex].ExperienceAmount;
            }

            double step = Description.InfinityLevelExperienceAmount.Generate(Entity, Entity.Context.Arguments);
            return (int)maxExp + (levelIndex - levels.Count + 2) * (int)step;
        }
    }
}
