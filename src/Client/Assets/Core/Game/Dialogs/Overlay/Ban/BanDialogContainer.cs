// PORTED_CLASS: Assets.Core.Game.Dialogs.Overlay.Ban.BanDialogContainer
using System;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs.Overlay.Ban
{
    public sealed class BanDialogContainer : UiToolkitWindowContainer
    {
        [Serializable]
        public sealed class UxmlSerializedData : VisualElement.UxmlSerializedData
        {
            // PORTED_RVA: 0x4dcaadc
            public override object CreateInstance()
            {
                return new BanDialogContainer();
            }

            // PORTED_RVA: 0x4dcab30
            public UxmlSerializedData()
            {
            }
        }

        public const string NoTimerClass = "period--no-timer";
        private const string DescriptionName = "txt-description";
        private const string TimeName = "txt-time";
        private const string UidCopiedName = "txt-copy-uid-message";
        private const string UidButtonLabelName = "btn-left-label";
        private const string SupportButtonLabelName = "btn-right-label";
        private const string PeriodPanelName = "ban-period-panel";
        private const string UidButtonName = "btn-left";
        private const string SupportButtonName = "btn-right";
        private const string QuitButtonName = "button-close";

        // PORTED_RVA: 0x4dca75c
        // PORTED_RVA: 0x4dca764
        public Label Description { get; private set; }

        // PORTED_RVA: 0x4dca774
        // PORTED_RVA: 0x4dca77c
        public Label Time { get; private set; }

        // PORTED_RVA: 0x4dca78c
        // PORTED_RVA: 0x4dca794
        public Label UidCopiedLabel { get; private set; }

        // PORTED_RVA: 0x4dca7a4
        // PORTED_RVA: 0x4dca7ac
        public Label UidButtonLabel { get; private set; }

        // PORTED_RVA: 0x4dca7bc
        // PORTED_RVA: 0x4dca7c4
        public Label SupportButtonLabel { get; private set; }

        // PORTED_RVA: 0x4dca7d4
        // PORTED_RVA: 0x4dca7dc
        public VisualElement PeriodPanel { get; private set; }

        // PORTED_RVA: 0x4dca7ec
        // PORTED_RVA: 0x4dca7f4
        public Button UidButton { get; private set; }

        // PORTED_RVA: 0x4dca804
        // PORTED_RVA: 0x4dca80c
        public Button SupportButton { get; private set; }

        // PORTED_RVA: 0x4dca81c
        // PORTED_RVA: 0x4dca824
        public Button QuitButton { get; private set; }

        // PORTED_RVA: 0x4dca834
        protected override void OnBind()
        {
            Description = this.Q<Label>(DescriptionName);
            Time = this.Q<Label>(TimeName);
            UidCopiedLabel = this.Q<Label>(UidCopiedName);
            UidButtonLabel = this.Q<Label>(UidButtonLabelName);
            SupportButtonLabel = this.Q<Label>(SupportButtonLabelName);
            PeriodPanel = this.Q<VisualElement>(PeriodPanelName);
            UidButton = this.Q<Button>(UidButtonName);
            SupportButton = this.Q<Button>(SupportButtonName);
            QuitButton = this.Q<Button>(QuitButtonName);
        }

        // PORTED_RVA: 0x4dcaad4
        public BanDialogContainer()
        {
        }
    }
}
