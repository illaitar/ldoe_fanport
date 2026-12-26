// PORTED_CLASS: Assets.Core.Game.Dialogs.Overlay.TermsPrivacy.TermsPrivacyDialogContainer
using System;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs.Overlay.TermsPrivacy
{
    public sealed class TermsPrivacyDialogContainer : UiToolkitWindowContainer
    {
        [Serializable]
        public sealed class UxmlSerializedData : VisualElement.UxmlSerializedData
        {
            // PORTED_RVA: 0x4dc853c
            public override object CreateInstance()
            {
                return new TermsPrivacyDialogContainer();
            }

            // PORTED_RVA: 0x4dc8590
            public UxmlSerializedData()
            {
            }
        }

        private const string BackdropName = "backdrop";
        private const string TermsButtonName = "terms-button";
        private const string PrivacyButtonName = "privacy-button";
        private const string AnalyticsOptOutButtonName = "analytics-opt-out-button";
        private const string GoogleCmpButtonName = "google-cmp-button";

        // PORTED_RVA: 0x4dc8318
        // PORTED_RVA: 0x4dc8320
        public VisualElement Backdrop { get; private set; }

        // PORTED_RVA: 0x4dc8330
        // PORTED_RVA: 0x4dc8338
        public Button TermsButton { get; private set; }

        // PORTED_RVA: 0x4dc8348
        // PORTED_RVA: 0x4dc8350
        public Button PrivacyButton { get; private set; }

        // PORTED_RVA: 0x4dc8360
        // PORTED_RVA: 0x4dc8368
        public Button AnalyticsOptOutButton { get; private set; }

        // PORTED_RVA: 0x4dc8378
        // PORTED_RVA: 0x4dc8380
        public Button GoogleCmpButton { get; private set; }

        // PORTED_RVA: 0x4dc8390
        protected override void OnBind()
        {
            Backdrop = this.Q<VisualElement>(BackdropName);
            TermsButton = this.Q<Button>(TermsButtonName);
            PrivacyButton = this.Q<Button>(PrivacyButtonName);
            AnalyticsOptOutButton = this.Q<Button>(AnalyticsOptOutButtonName);
            GoogleCmpButton = this.Q<Button>(GoogleCmpButtonName);
        }

        // PORTED_RVA: 0x4dc8534
        public TermsPrivacyDialogContainer()
        {
        }
    }
}
