// PORTED_CLASS: Assets.Core.Game.Battle.Gui.WheelOfFortune.VipSectorViewDescription
namespace Assets.Core.Game.Battle.Gui.WheelOfFortune
{
    public sealed class VipSectorViewDescription : global::Assets.Core.Models.Description.TypedDescription
    {
        // PORTED_RVA: 0x4c830d0
        public bool IsJackpot { get; }

        // PORTED_RVA: 0x4c830d8
        public global::Assets.Core.Models.DomainSpecificLanguage.Labels.ILabel SectorLabel { get; }

        // PORTED_RVA: 0x4c830e0
        public VipSectorViewDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            IsJackpot = global::Extensions.RawNodeExtension.GetBool(descrNode, "is_jackpot", false);
            SectorLabel = global::Assets.Core.Models.Description.Description.BuildTypedDescription<global::Assets.Core.Models.DomainSpecificLanguage.Labels.ILabel>(
                global::Extensions.RawNodeExtension.GetNode(descrNode, "sector_label"));
        }
    }
}
