// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.HealthBar.HealthContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Gui.MainUI.HealthBar
{
    public class HealthContainer : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.GameObject RootGo;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.GameObject BotAutoGo;
        [global::UnityEngine.SpaceAttribute]
        public global::TMPro.CustomText CharacterNameLabel;
        public global::TMPro.CustomText HealthAmountLabel;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.UI.Image BarLabel;
        public global::UnityEngine.UI.Image Bar;
        public global::UnityEngine.UI.Image BarBack;
        public global::UnityEngine.UI.Image BarDebuff;
        public global::UnityEngine.UI.Image BarHealOverTime;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Color DamareColor;
        public global::UnityEngine.Color HealColor;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Color AggressiveColorHpBar;
        public global::UnityEngine.Color AggressiveColorHp;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Color NeutralColorHpBar;
        public global::UnityEngine.Color NeutralColorHp;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Color FriendlyColorHpBar;
        public global::UnityEngine.Color FriendlyColorHp;
        [global::UnityEngine.SpaceAttribute]
        public global::Assets.Core.Game.Battle.Gui.MainUI.HealthBar.TweenAnimatedImageContainer RevivalMark;

        // PORTED_RVA: 0x4cd7748
        [field: global::UnityEngine.SerializeField]
        public global::Assets.Core.Game.Battle.Gui.MainUI.HealthBar.ArmorPanelContainer ArmorPanelContainer { get; private set; }

        // PORTED_RVA: 0x4cd7758
        public HealthContainer()
        {
        }
    }
}
