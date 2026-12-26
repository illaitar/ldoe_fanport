// PORTED_CLASS: Models.Resources.ExperienceResource
using System;
using Framework.Legacy.Core.Collection;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Models.Rewards;

namespace Models.Resources
{
    public class ExperienceResource : Resource<ExperienceResourceDescription>
    {
        private readonly IntProperty _boostMax = new IntProperty("boost_max", 0);

        // PORTED_RVA: 0x8af4b34
        public bool IsOnMaximum => GetLevelIndex(Amount) >= MaximumLevel;

        // PORTED_RVA: 0x8aeffa4
        public int MaximumLevel => Math.Min(_description.Levels.Count, _description.StartMaximum + _boostMax.Value) - 1;

        // PORTED_RVA: 0x8af4b7c
        public int CurrentLevel => GetLevelIndex(Amount);

        public override long Amount
        {
            // PORTED_RVA: 0x8af4cd4
            get => _amount.Value;
            // PORTED_RVA: 0x8af4d1c
            set
            {
                long oldExperienceAmount = _amount.Value;
                _amount.Value = Math.Min(value, _description.Levels[MaximumLevel].ExperienceAmount);
                Recalculate(oldExperienceAmount, value);
                CallAmountChanged(oldExperienceAmount, value);
            }
        }

        // PORTED_RVA: 0x8adc5e4
        public ExperienceResource(string id, IEntity entity, ExperienceResourceDescription description)
            : base(id, entity, description)
        {
            _data.AddProperty(_boostMax);
        }

        // PORTED_RVA: 0x8aed838
        public void AddBoost(int boost)
        {
            SetBoost(_boostMax.Value + boost);
        }

        // PORTED_RVA: 0x8af50c0
        public void SetBoost(int boost)
        {
            _boostMax.Value = boost;
        }

        // PORTED_RVA: 0x8af4ea0
        private void Recalculate(long oldExperienceAmount, long newExperienceAmount)
        {
            int levelIndex = GetLevelIndex(oldExperienceAmount);
            int levelIndex2 = GetLevelIndex(newExperienceAmount);
            if (levelIndex != levelIndex2)
            {
                EntityContext context = new EntityContext(_entity);
                for (int i = levelIndex; i < levelIndex2; i++)
                {
                    _description.Levels[i].Reward.Award(context);
                }
            }
        }

        // PORTED_RVA: 0x8af4ba8
        public int GetLevelIndex(double experienceValue)
        {
            IReadOnlyCollection<ExperienceLevelDescription> levels = _description.Levels;
            for (int i = 0; i < MaximumLevel; i++)
            {
                if (experienceValue < levels[i].ExperienceAmount)
                {
                    return i;
                }
            }
            return MaximumLevel;
        }
    }
}
