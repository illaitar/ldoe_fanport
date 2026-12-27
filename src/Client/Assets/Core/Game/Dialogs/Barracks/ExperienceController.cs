// PORTED_CLASS: Assets.Core.Game.Dialogs.Barracks.ExperienceController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Barracks
{
    public class ExperienceController : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SerializeField]
        protected global::TMPro.CustomText currentLevel;
        [global::UnityEngine.SerializeField]
        protected global::TMPro.CustomText currentExp;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private global::Client.UI.Common.BarAnimation progressBar;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.UI.Image previewBar;
        [global::UnityEngine.SerializeField]
        protected global::Assets.Core.Game.UI.State.StateGroup MaxLevelStateGroup;

        // PORTED_RVA: 0x52b9400
        public void UpdateViewByExp(global::Models.Resources.ExperienceResource experienceResource, string levelTerm)
        {
            if (MaxLevelStateGroup != null)
            {
                MaxLevelStateGroup.State = experienceResource.IsOnMaximum ? 1 : 0;
            }
            long prevThreshold = experienceResource.CurrentLevel == 0
                ? 0L
                : experienceResource.Description.Levels[experienceResource.CurrentLevel - 1].ExperienceAmount;
            long currentAmount = experienceResource.Amount;
            int nextAmount = GetNextLevelExperienceAmount(experienceResource);
            currentExp.text = experienceResource.IsOnMaximum
                ? "MAX"
                : string.Format("{0}/{1}", currentAmount - prevThreshold, nextAmount);
            currentLevel.text = string.Format(levelTerm, experienceResource.CurrentLevel + 1, experienceResource.MaximumLevel + 1);
            progressBar.SetValue(experienceResource.IsOnMaximum ? 1f : (float)(currentAmount - prevThreshold) / (float)nextAmount);
        }

        // PORTED_RVA: 0x52bca50
        public void UpdatePreviewBar(float value)
        {
            if (previewBar == null)
            {
                return;
            }
            previewBar.fillAmount = global::UnityEngine.Mathf.Clamp01(value);
        }

        // PORTED_RVA: 0x52bc8c8
        protected int GetNextLevelExperienceAmount(global::Models.Resources.ExperienceResource experienceResource)
        {
            int level = experienceResource.CurrentLevel;
            int prev = level == 0 ? 0 : experienceResource.Description.Levels[level - 1].ExperienceAmount;
            return experienceResource.Description.Levels[level].ExperienceAmount - prev;
        }

        // PORTED_RVA: 0x52b9700
        public void SetDefault(string levelTerm)
        {
            currentExp.text = string.Empty;
            currentLevel.text = string.Format(levelTerm, 1, 20);
            progressBar.SetValue(0f);
        }

        public ExperienceController() { }
    }
}
