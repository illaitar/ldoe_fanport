// PORTED_CLASS: Assets.Core.Models.Resources.ExperienceResourceBase`1
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Manager.GameEvents.Data;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Model;
using Assets.Core.Models.Resources.Description;
using Assets.Core.Models.SerializableModels;
using Core.Models.Typed;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Resources
{
    public class ExperienceResourceBase<TExperienceResourceDescription> : Resource<TExperienceResourceDescription>, IExperienceResource, IResource, IIdentified, ITyped, IModel, ISerializableObject where TExperienceResourceDescription : ExperienceResourceDescription
    {
        protected readonly DoublePrivate _experienceValue;
        private IntPrivate _cachedLevel;

        // PORTED_RVA: 0x6b476d4
        // PORTED_RVA: 0x6b47770
        public event ExperienceResourceHandler LevelChanged;

        // PORTED_RVA: 0x6b4780c
        // PORTED_RVA: 0x6b478a8
        public event ExperienceResourceAmountHandler OnExperienceAmountChanged;

        // PORTED_RVA: 0x6b47944
        public override bool IsDefault => false;

        // PORTED_RVA: 0x6b4794c
        public int RecountedLevelIndex => GetLevelIndex(_experienceValue.GetValue(), false);

        // PORTED_RVA: 0x6b47984
        public int AvailableLevelIndex => GetLevelIndex(_experienceValue.GetValue(), true);

        // PORTED_RVA: 0x6b479bc
        public IList<ExperienceLevelDescription> Levels
        {
            get
            {
                IList<ExperienceLevelsDescription> progression = Description.LevelsProgression;
                foreach (ExperienceLevelsDescription levels in progression)
                {
                    if (levels.Requirement.Check(Entity, Entity.Context.Arguments))
                    {
                        return levels.Levels;
                    }
                }
                return progression.First().Levels;
            }
        }

        // PORTED_RVA: 0x6b47a88
        public IAmount Modifier => Description.Modifier;

        // PORTED_RVA: 0x6b47aa8
        public IAmount TagModifier => Description.TagModifier;

        // PORTED_RVA: 0x6b47ac8
        public int CurrentLevelIndex => _levelValue.GetValue();

        // PORTED_RVA: 0x6b47af0
        public bool IsMaxLevel => CurrentLevelIndex >= MaxLevelIndex + 1;

        // PORTED_RVA: 0x6b47b40
        public double ExperienceAmount => _experienceValue.GetValue();

        // PORTED_RVA: 0x6b47b58
        public int MaxLevelIndex => Levels.Count - 2;

        // PORTED_RVA: 0x6b47c08
        protected IntPrivate _levelValue => _cachedLevel ??= new IntPrivate(RecountedLevelIndex);

        // PORTED_RVA: 0x6b47c98
        protected ExperienceResourceBase(string id, TExperienceResourceDescription description, IDictionary<string, object> initNode, IEntity entity)
            : base(id, description, initNode, entity)
        {
            _experienceValue = new DoublePrivate(initNode.GetDouble("experience", 0.0));
            _cachedLevel = initNode.ContainsKey("current_level")
                ? new IntPrivate(initNode.GetInt("current_level", 0))
                : null;
        }

        // PORTED_RVA: 0x6b47e7c
        public virtual int GetLevelIndex(double experienceValue, bool useRequirement = false)
        {
            IList<ExperienceLevelDescription> levels = Description.GetCurrentLevels(Entity, Entity.Context.Arguments);
            for (int i = 0; i < levels.Count; i++)
            {
                if (useRequirement && !levels[i].LevelRequirement.Check(Entity, null))
                {
                    return i - 1;
                }

                if (experienceValue < levels[i].ExperienceAmount)
                {
                    return i;
                }
            }
            return -1;
        }

        // PORTED_RVA: 0x6b48178
        protected override void InnerSetAmount(double value)
        {
            double oldValue = _experienceValue.GetValue();
            double maxExp = Description.GetCurrentMaxExperienceAmount(Entity, Entity.Context.Arguments);
            _experienceValue.SetValue(Math.Min(value, maxExp));
            double newValue = _experienceValue.GetValue();
            if (Math.Abs(oldValue - newValue) > 0.0010000000474974513)
            {
                CallAmountChanged(oldValue, _experienceValue.GetValue());
            }
            double overdraft = value > maxExp ? value - maxExp : 0.0;
            CallExperienceAmountChanged(oldValue, _experienceValue.GetValue(), overdraft);
        }

        // PORTED_RVA: 0x6b4836c
        public override double GetAmount()
        {
            return _experienceValue.GetValue();
        }

        // PORTED_RVA: 0x6b48384
        public virtual void LevelUp(IEntity entity, int newLevelIndex)
        {
            int oldLevelIndex = _levelValue.GetValue();
            _levelValue.SetValue(newLevelIndex);
            IList<ExperienceLevelDescription> levels = Description.GetCurrentLevels(Entity, Entity.Context.Arguments);
            if (oldLevelIndex < newLevelIndex)
            {
                for (int i = oldLevelIndex; i < newLevelIndex; i++)
                {
                    levels[i].Reward.Award(entity, null);
                }
            }
            Entity.Context.ModelView.GameEventsManager?.TriggerEvent(new LevelUpEventData(Id, oldLevelIndex, newLevelIndex));
            CallLevelChanged(oldLevelIndex, newLevelIndex);
        }

        // PORTED_RVA: 0x6b486d4
        public virtual int GetExperienceAmount(int levelIndex)
        {
            int clampedIndex = Math.Min(levelIndex, MaxLevelIndex);
            IList<ExperienceLevelDescription> levels = Description.GetCurrentLevels(Entity, Entity.Context.Arguments);
            if (clampedIndex >= 0 && clampedIndex < levels.Count)
            {
                return levels[clampedIndex].ExperienceAmount;
            }
            return 0;
        }

        // PORTED_RVA: 0x6b48908
        public (float, float, float, float) GetExperienceProgressToNextLevel(int levelIndex, double? customExperience = null)
        {
            double exp = customExperience ?? GetAmount();
            int prevExp = GetExperienceAmount(levelIndex - 1);
            int nextExp = GetExperienceAmount(levelIndex);
            float currentProgress = (float)Math.Max(exp - prevExp, 0.0);
            float total = nextExp - prevExp;
            float normalized = nextExp - prevExp < 1 ? 1f : Mathf.Clamp01(currentProgress / total);
            return (prevExp, currentProgress, total, normalized);
        }

        // PORTED_RVA: 0x6b48a7c
        public float GetLevelsProgress(double experienceValue)
        {
            int levelIndex = GetLevelIndex(experienceValue, false);
            return GetExperienceProgressToNextLevel(levelIndex, experienceValue).Item4 + levelIndex;
        }

        // PORTED_RVA: 0x6b48b1c
        public (float, int) GetLevelsProgressDifference(double currentExperienceValue, double oldExperienceValue)
        {
            float oldProgress = GetLevelsProgress(oldExperienceValue);
            float currentProgress = GetLevelsProgress(currentExperienceValue);
            return (currentProgress - oldProgress, (int)Math.Floor(currentProgress) - (int)Math.Floor(oldProgress));
        }

        // PORTED_RVA: 0x6b48c5c
        protected void CallLevelChanged(int oldValue, int newValue)
        {
            LevelChanged?.Invoke(this, oldValue, newValue);
        }

        // PORTED_RVA: 0x6b48c88
        protected void CallExperienceAmountChanged(double oldValue, double newValue, double overdraft)
        {
            OnExperienceAmountChanged?.Invoke(oldValue, newValue, overdraft);
        }

        // PORTED_RVA: 0x6b48ca4
        protected override bool OnSerialize(ISerializeWriter writer)
        {
            writer.WriteKeyValue("experience", _experienceValue);
            writer.NextValue();
            writer.WriteKeyValue("current_level", _levelValue.GetValue());
            return true;
        }
    }
}
