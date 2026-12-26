// PORTED_CLASS: Assets.Core.Game.Dialogs.Overlay.PatchNote.PatchNoteDialogModel
using Assets.Core.Game.Dialogs.Base;
using Assets.Core.Models.Dialogs;
using Common.ReactCoreExtensions.Awaiters;
using Common.ReactCoreExtensions.Awaiters.Trigger;
using Extensions;
using Framework.Legacy.Core.Awaiter;

namespace Assets.Core.Game.Dialogs.Overlay.PatchNote
{
    public sealed class PatchNoteDialogModel : DialogModel
    {
        public const string DialogId = "patch_notes_dialog";
        private const string DevBlogUrlParam = "dev_blog_url";
        private readonly AwaitComponent _waiter = new AwaitComponent();
        private bool _isConfirmed;

        // PORTED_RVA: 0x4dca23c
        public PatchNoteDescription PatchNote { get; }

        // PORTED_RVA: 0x4dca244
        public string DevBlogUrl { get; }

        // PORTED_RVA: 0x4dca24c
        public PatchNoteDialogModel(OverlayDialogDescription description, PatchNoteDescription patchNote)
            : base(description)
        {
            PatchNote = patchNote;
            DevBlogUrl = description.Params.GetString(DevBlogUrlParam, string.Empty);
        }

        // PORTED_RVA: 0x4dc9e48
        public void Confirm()
        {
            _isConfirmed = true;
            Hide();
        }

        // PORTED_RVA: 0x4dca330
        protected override async IAwaiter<(bool, object)> GetResult()
        {
            await _waiter.WaitForTrigger(((IDialogModel)this).CloseDialog);
            return (_isConfirmed, null);
        }
    }
}
