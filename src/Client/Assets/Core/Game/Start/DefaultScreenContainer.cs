// PORTED_CLASS: Assets.Core.Game.Start.DefaultScreenContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Start
{
    public sealed class DefaultScreenContainer : LoadingScreenRoot
    {
        [Serializable]
        public new sealed class UxmlSerializedData : LoadingScreenRoot.UxmlSerializedData
        {
            // PORTED_RVA: 0x480fd38
            public override object CreateInstance()
            {
                return new DefaultScreenContainer();
            }

            // PORTED_RVA: 0x480fd88
            public UxmlSerializedData()
            {
            }
        }

        private SplashImageElement _splash;
        private Label _loadStepLabel;
        private VisualElement _googlePlayCup;
        private VisualElement _progressRoot;
        private Label _loadingInfoLabel;
        private Button _supportButton;
        private Label _alphaVersionLabel;

        // PORTED_RVA: 0x480f8d4
        public SplashImageElement Splash => _splash ??= this.Q<SplashImageElement>("splash");

        // PORTED_RVA: 0x480f828
        public Label LoadStepLabel => _loadStepLabel ??= this.Q<Label>("load-step-label");

        // PORTED_RVA: 0x480f980
        public VisualElement GooglePlayCup => _googlePlayCup ??= this.Q<VisualElement>("google-play-cup");

        // PORTED_RVA: 0x480fa2c
        public VisualElement ProgressRoot => _progressRoot ??= this.Q<VisualElement>("progress-root");

        // PORTED_RVA: 0x480fad8
        public Label LoadingInfoLabel => _loadingInfoLabel ??= this.Q<Label>("loading-info-label");

        // PORTED_RVA: 0x480fb84
        public Button SupportButton => _supportButton ??= this.Q<Button>("support-button");

        // PORTED_RVA: 0x480fc30
        public Label AlphaVersionLabel => _alphaVersionLabel ??= this.Q<Label>("alpha-version-label");

        // PORTED_RVA: 0x480f7b8
        public void SetLoadStepText(string text)
        {
            if (LoadStepLabel.text != text)
            {
                LoadStepLabel.text = text;
            }
        }

        // PORTED_RVA: 0x480fcdc
        public DefaultScreenContainer()
        {
        }
    }
}
