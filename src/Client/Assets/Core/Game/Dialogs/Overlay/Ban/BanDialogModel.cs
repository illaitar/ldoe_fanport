// PORTED_CLASS: Assets.Core.Game.Dialogs.Overlay.Ban.BanDialogModel
using Assets.Core.Game.Dialogs.Base;
using Assets.Core.Models.Dialogs;
using Common.ReactCore;

namespace Assets.Core.Game.Dialogs.Overlay.Ban
{
    public sealed class BanDialogModel : DialogModel
    {
        public const string DialogId = "ban_dialog";

        // PORTED_RVA: 0x4dcbaf0
        public BanDialogViewDescription ViewDescription { get; }

        // PORTED_RVA: 0x4dcbaf8
        public Property<bool> IsPermanent { get; } = new Property<bool>(false);

        // PORTED_RVA: 0x4dcbb00
        public Property<string> Reason { get; } = new Property<string>(null);

        // PORTED_RVA: 0x4dcbb08
        public Property<long> EndTs { get; } = new Property<long>(0L);

        // PORTED_RVA: 0x4dcbb10
        public BanDialogModel(OverlayDialogDescription description, BanDialogViewDescription viewDescription)
            : base(description)
        {
            ViewDescription = viewDescription;
        }
    }
}
