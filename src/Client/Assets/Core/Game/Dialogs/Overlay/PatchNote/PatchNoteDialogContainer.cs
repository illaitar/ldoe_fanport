// PORTED_CLASS: Assets.Core.Game.Dialogs.Overlay.PatchNote.PatchNoteDialogContainer
using System;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs.Overlay.PatchNote
{
    public sealed class PatchNoteDialogContainer : UiToolkitWindowContainer
    {
        [Serializable]
        public sealed class UxmlSerializedData : VisualElement.UxmlSerializedData
        {
            // PORTED_RVA: 0x4dc980c
            public override object CreateInstance()
            {
                return new PatchNoteDialogContainer();
            }

            // PORTED_RVA: 0x4dc9860
            public UxmlSerializedData()
            {
            }
        }

        private const string TitleName = "txt-title";
        private const string DescriptionName = "txt-description";
        private const string IllustrationName = "image-region";
        private const string ConfirmButtonName = "btn-confirm";
        private const string DevBlogButtonName = "btn-dev-blog";
        private const string ScrollViewName = "scroll-view";

        // PORTED_RVA: 0x4dc9534
        // PORTED_RVA: 0x4dc953c
        public Label Title { get; private set; }

        // PORTED_RVA: 0x4dc954c
        // PORTED_RVA: 0x4dc9554
        public Label Description { get; private set; }

        // PORTED_RVA: 0x4dc9564
        // PORTED_RVA: 0x4dc956c
        public VisualElement Illustration { get; private set; }

        // PORTED_RVA: 0x4dc957c
        // PORTED_RVA: 0x4dc9584
        public Button ConfirmButton { get; private set; }

        // PORTED_RVA: 0x4dc9594
        // PORTED_RVA: 0x4dc959c
        public Button DevBlogButton { get; private set; }

        // PORTED_RVA: 0x4dc95ac
        protected override void OnBind()
        {
            Title = this.Q<Label>(TitleName);
            Description = this.Q<Label>(DescriptionName);
            Illustration = this.Q<VisualElement>(IllustrationName);
            ConfirmButton = this.Q<Button>(ConfirmButtonName);
            DevBlogButton = this.Q<Button>(DevBlogButtonName);
            ScrollView scrollView = this.Q<ScrollView>(ScrollViewName);
            if (scrollView != null)
            {
                scrollView.AddManipulator(new MouseDragScrollManipulator());
            }
        }

        // PORTED_RVA: 0x4dc9804
        public PatchNoteDialogContainer()
        {
        }
    }
}
