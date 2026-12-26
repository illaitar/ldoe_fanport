// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.ExperienceBar.ExperienceContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Gui.MainUI.ExperienceBar
{
    public class ExperienceContainer : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.GameObject LevelPanel;
        public global::UnityEngine.GameObject LevelUpPanel;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.UI.Image Bar;
        public global::TMPro.CustomText LevelLabel;
        public global::TMPro.CustomText PercentLabel;
        [global::UnityEngine.SpaceAttribute]
        public global::TMPro.CustomText ExpLabel;
        public global::UnityEngine.Animation ExpAnimation;
        public global::Client.UI.Common.BarAnimation BarAnimation;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.GameObject ExpBoostGo;
        public global::TMPro.CustomText BoostAmountLabel;
        public global::UnityEngine.Animation DelayAnimation;

        // PORTED_RVA: 0x4cd9458
        public ExperienceContainer()
        {
        }
    }
}
