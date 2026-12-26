// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.DailyLogin.Week.DailyLoginWeekContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.OverlayDialogs.DailyLogin.Week
{
    public class DailyLoginWeekContainer : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SerializeField]
        private global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.OverlayDialogs.DailyLogin.Week.RewardCell.DailyLoginRewardController> _rewards;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.GameObject _root;

        public global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.OverlayDialogs.DailyLogin.Week.RewardCell.DailyLoginRewardController> Rewards
        {
            // PORTED_RVA: 0x4f9e338
            get => _rewards;
        }

        // PORTED_RVA: 0x4f9e340
        public void SetActive(bool value)
        {
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_root, value);
        }

        // PORTED_RVA: 0x4f9e34c
        public DailyLoginWeekContainer()
        {
        }
    }
}
