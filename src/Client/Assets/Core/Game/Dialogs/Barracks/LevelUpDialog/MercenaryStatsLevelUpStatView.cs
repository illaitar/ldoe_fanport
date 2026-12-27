// PORTED_CLASS: Assets.Core.Game.Dialogs.Barracks.LevelUpDialog.MercenaryStatsLevelUpStatView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Barracks.LevelUpDialog
{
    public class MercenaryStatsLevelUpStatView : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.UI.Image icon;
        [global::UnityEngine.SerializeField]
        private global::TMPro.CustomText statNameLabel;
        [global::UnityEngine.SerializeField]
        private global::TMPro.CustomText statPrevValueLabel;
        [global::UnityEngine.SerializeField]
        private global::TMPro.CustomText statDiffValueLabel;
        [global::UnityEngine.SerializeField]
        private global::TMPro.CustomText statNewValueLabel;

        // PORTED_RVA: 0x52c333c
        public void ReloadView(global::Assets.Core.Manager.GameManager manager, double oldValue, double newValue, string statKey)
        {
            if (!manager.References.NewMercenariesDescription.StatViewDescriptions.TryGetValue(statKey, out var statView))
            {
                return;
            }
            icon.sprite = manager.LoadManager.GetSprite(statView.Icon);
            statNameLabel.text = statView.Caption;
            statPrevValueLabel.text = oldValue.ToString();
            statDiffValueLabel.text = string.Format("+{0}", global::System.Math.Round(newValue - oldValue, 2));
            statNewValueLabel.text = newValue.ToString();
        }

        public MercenaryStatsLevelUpStatView() { }
    }
}
