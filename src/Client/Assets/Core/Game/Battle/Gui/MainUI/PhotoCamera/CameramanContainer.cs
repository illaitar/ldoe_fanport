// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.PhotoCamera.CameramanContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Gui.MainUI.PhotoCamera
{
    public class CameramanContainer : global::UnityEngine.MonoBehaviour
    {
        public global::UnityEngine.GameObject Root;
        public global::UnityEngine.UI.Button PhotoButton;
        public global::UnityEngine.UI.Button EmotionButton;
        public global::UnityEngine.UI.Button CloseButton;
        public global::UnityEngine.GameObject EmotionsPanel;
        public global::UnityEngine.UI.Image EmotionButtonIcon;
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Gui.MainUI.PhotoCamera.PhotoEmptionButton> PhotoEmptionButtons;

        // PORTED_RVA: 0x4ccfab8
        public CameramanContainer()
        {
        }
    }
}
