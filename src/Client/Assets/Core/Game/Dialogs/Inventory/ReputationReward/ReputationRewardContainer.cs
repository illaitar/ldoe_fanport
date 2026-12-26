// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.ReputationReward.ReputationRewardContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory.ReputationReward
{
    public class ReputationRewardContainer : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.RectTransform RootTransform;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.UI.Image BackgroundImage;
        public global::UnityEngine.UI.Image RewardIcon;
        public global::TMPro.CustomText AmountLabel;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.UI.Button Button;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Sprite ActiveSprite;
        public global::UnityEngine.Sprite InactiveSprite;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Color32 ActiveColor;
        public global::UnityEngine.Color32 InactiveColor;

        // PORTED_RVA: 0x509eb20
        public ReputationRewardContainer()
        {
        }
    }
}
