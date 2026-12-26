// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.MechanicReputation.MechanicPerkSelectionButtonContainer
namespace Assets.Core.Game.Dialogs.Inventory.MechanicReputation
{
    public class MechanicPerkSelectionButtonContainer : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.GameObject RootGo;
        public global::UnityEngine.CanvasGroup CanvasGroup;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.UI.Image[] SelectionImages;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.UI.Image RibbonImage;
        public global::UnityEngine.UI.Image LeftRibbonImage;
        public global::UnityEngine.UI.Image RightRibbonImage;
        [global::UnityEngine.SpaceAttribute]
        public global::TMPro.CustomText Title;
        public global::TMPro.CustomText Level;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.UI.Image Icon;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Animation Animation;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.UI.Button Button;
        [field: global::UnityEngine.SerializeField]
        public global::Assets.Core.Game.UI.State.StateElementBase Selection
        {
            // PORTED_RVA: 0x50b5470
            get;
            // PORTED_RVA: 0x50b5478
            private set;
        }
        [field: global::UnityEngine.SerializeField]
        [field: global::UnityEngine.RangeAttribute(0f, 1f)]
        public float RibbonColorToBlackCoefForBackground
        {
            // PORTED_RVA: 0x50b5480
            get;
            // PORTED_RVA: 0x50b5488
            private set;
        } = 0.25f;

        // PORTED_RVA: 0x50b5490
        public void PlayAnimation()
        {
            var clipName = Animation.clip.name;
            Animation[clipName].speed = 1f;
            Animation[clipName].time = 0f;
            Animation.Play();
        }

        // PORTED_RVA: 0x50b5520
        public void ResetAnimation()
        {
            var clipName = Animation.clip.name;
            Animation[clipName].speed = -1f;
            Animation[clipName].time = 0f;
            Animation.Play();
        }

        // PORTED_RVA: 0x50b55b0
        public MechanicPerkSelectionButtonContainer()
        {
        }
    }
}
