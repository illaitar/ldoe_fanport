// PORTED_CLASS: Assets.Core.Game.Dialogs.Barracks.GradeUpExperienceController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Extensions;

namespace Assets.Core.Game.Dialogs.Barracks
{
    public sealed class GradeUpExperienceController : global::Assets.Core.Game.Dialogs.Barracks.ExperienceController
    {
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.HeaderAttribute("Items for grade view")]
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.GameObject _addLevelGo;
        [global::UnityEngine.SerializeField]
        private global::TMPro.CustomText _addLevelLabel;
        [global::UnityEngine.SerializeField]
        private global::TMPro.CustomText _addExpValueLabel;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.UI.State.StateElementBase _maxUpgradeLevelStateGroup;

        // PORTED_RVA: 0x52bcaf0
        public void UpdateAdditionalViewByExp(global::Models.Resources.ExperienceResource experienceResource, string levelTerm, int expToAdd)
        {
            if (MaxLevelStateGroup != null)
            {
                MaxLevelStateGroup.State = experienceResource.IsOnMaximum ? 1 : 0;
            }
            long prevThreshold = experienceResource.CurrentLevel == 0
                ? 0L
                : experienceResource.Description.Levels[experienceResource.CurrentLevel - 1].ExperienceAmount;
            long currentAmount = experienceResource.Amount;
            int newLevel = experienceResource.GetLevelIndex((double)(currentAmount + expToAdd));
            int currentLvl = experienceResource.CurrentLevel;
            if (_maxUpgradeLevelStateGroup != null)
            {
                _maxUpgradeLevelStateGroup.State = newLevel == experienceResource.MaximumLevel ? 1 : 0;
            }
            _addLevelGo.SetSafeActive(newLevel - currentLvl > 0);
            _addLevelLabel.SetText(string.Format("+{0}", newLevel - currentLvl));
            _addExpValueLabel.enabled = expToAdd > 0;
            _addExpValueLabel.text = experienceResource.IsOnMaximum
                ? string.Empty
                : string.Format("{0}", (currentAmount - prevThreshold) + (long)expToAdd);
            int nextAmount = GetNextLevelExperienceAmount(experienceResource);
            string expText = expToAdd > 0
                ? string.Format("/{0}", nextAmount)
                : string.Format("{0}/{1}", currentAmount - prevThreshold, nextAmount);
            currentExp.text = experienceResource.IsOnMaximum ? "MAX" : expText;
            currentLevel.text = string.Format(levelTerm, experienceResource.CurrentLevel + 1, experienceResource.MaximumLevel + 1);
        }

        public GradeUpExperienceController() { }
    }
}
