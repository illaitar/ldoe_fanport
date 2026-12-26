// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.RepairStation.RepairDialogViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory.RepairStation
{
    public sealed class RepairDialogViewDescription : global::Assets.Core.Models.Description.Description
    {
        public string SingleSkipResourceId
        {
            // PORTED_RVA: 0x50a5b44
            get;
        }

        public string SkipResourceIcon
        {
            // PORTED_RVA: 0x50a5b4c
            get;
        }

        public string HeaderDescriptionTerm
        {
            // PORTED_RVA: 0x50a5b54
            get;
        }

        // PORTED_RVA: 0x50a13d0
        public RepairDialogViewDescription(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base("repair_dialog_view_description", descrNode)
        {
            SingleSkipResourceId = global::Extensions.RawNodeExtension.GetString(descrNode, "single_skip_resource", "");
            SkipResourceIcon = global::Extensions.RawNodeExtension.GetString(descrNode, "skip_resource_icon", "");
            HeaderDescriptionTerm = global::Extensions.RawNodeExtension.GetString(descrNode, "header_description_term", "");
        }
    }
}
