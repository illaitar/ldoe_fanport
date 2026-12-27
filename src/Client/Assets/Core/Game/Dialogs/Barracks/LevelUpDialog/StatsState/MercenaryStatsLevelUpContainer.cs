// PORTED_CLASS: Assets.Core.Game.Dialogs.Barracks.LevelUpDialog.StatsState.MercenaryStatsLevelUpContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Extensions;

namespace Assets.Core.Game.Dialogs.Barracks.LevelUpDialog.StatsState
{
    public class MercenaryStatsLevelUpContainer : global::UnityEngine.MonoBehaviour
    {
        public global::UnityEngine.Transform StatsRoots;
        public global::UnityEngine.UI.Button ConfirmButton;
        public global::TMPro.CustomText NewLevelText;
        public global::UnityEngine.GameObject PerkGo;
        public global::I2.Loc.Localize PerkTerm;
        public global::I2.Loc.Localize PerkName;
        public global::UnityEngine.UI.Image PerkIcon;

        // PORTED_RVA: 0x52ca814
        public void UpdatePerk(string perkTerm, string perkName, global::UnityEngine.Sprite spriteItem)
        {
            bool active = !string.IsNullOrEmpty(perkTerm);
            PerkGo.SetSafeActive(active);
            if (!active)
            {
                return;
            }
            PerkTerm.Term = perkTerm;
            PerkName.Term = perkName;
            PerkIcon.sprite = spriteItem;
        }

        public MercenaryStatsLevelUpContainer() { }
    }
}
