// PORTED_CLASS: Assets.Core.Game.Start.LoadingScreenRoot
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Start
{
    public class LoadingScreenRoot : VisualElement
    {
        [Serializable]
        public class UxmlSerializedData : VisualElement.UxmlSerializedData
        {
            // PORTED_RVA: 0x4811034
            public override object CreateInstance()
            {
                return new LoadingScreenRoot();
            }

            // PORTED_RVA: 0x480fd90
            public UxmlSerializedData()
            {
            }
        }

        private VisualElement _progressFill;
        private VisualElement _uidButton;
        private Label _versionLabel;

        // PORTED_RVA: 0x4810edc
        public VisualElement ProgressFill => _progressFill ??= this.Q<VisualElement>("progress-fill");

        // PORTED_RVA: 0x4810f88
        public VisualElement UidButton => _uidButton ??= this.Q<VisualElement>("uid-button");

        // PORTED_RVA: 0x4810304
        public Label VersionLabel => _versionLabel ??= this.Q<Label>("version-label");

        // PORTED_RVA: 0x48100f0
        public static void SetActive(VisualElement element, bool isActive)
        {
            element.style.display = isActive ? DisplayStyle.Flex : DisplayStyle.None;
        }

        // PORTED_RVA: 0x480fce0
        public LoadingScreenRoot()
        {
        }
    }
}
