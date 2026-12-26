// PORTED_CLASS: Assets.Core.Game.Dialogs.Overlay.PatchNote.PatchNoteDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.Overlay.PatchNote
{
    public sealed class PatchNoteDescription
    {
        private const string TitleKey = "title";
        private const string DescriptionKey = "description";
        private const string ImageKey = "image";
        private const string NeedToTranslateKey = "need_to_translate";
        private const string DevBlogButtonKey = "is_shown_dev_blog_button";

        // PORTED_RVA: 0x4dc939c
        public string Title { get; }

        // PORTED_RVA: 0x4dc93a4
        public string Description { get; }

        // PORTED_RVA: 0x4dc93ac
        public string ImageId { get; }

        // PORTED_RVA: 0x4dc93b4
        public bool NeedToTranslate { get; }

        // PORTED_RVA: 0x4dc93bc
        public bool IsDevBlogButtonShown { get; }

        // PORTED_RVA: 0x4dc93c4
        public PatchNoteDescription(IDictionary<string, object> node)
        {
            Title = node.GetString(TitleKey, string.Empty);
            Description = node.GetString(DescriptionKey, string.Empty);
            ImageId = node.GetString(ImageKey, string.Empty);
            NeedToTranslate = node.GetBool(NeedToTranslateKey, true);
            IsDevBlogButtonShown = node.GetBool(DevBlogButtonKey, false);
        }
    }
}
