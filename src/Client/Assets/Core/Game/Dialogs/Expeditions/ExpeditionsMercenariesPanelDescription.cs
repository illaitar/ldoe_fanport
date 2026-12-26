// PORTED_CLASS: Assets.Core.Game.Dialogs.Expeditions.ExpeditionsMercenariesPanelDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Dialogs.Expeditions
{
    public class ExpeditionsMercenariesPanelDescription : Description
    {
        public string DescriptionTerm { get; }
        public string ExpeditionCantStartDilogId { get; }

        // PORTED_RVA: 0x518d518
        public ExpeditionsMercenariesPanelDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            DescriptionTerm = descrNode.GetString("description_term", "");
            ExpeditionCantStartDilogId = descrNode.GetString("expedition_cant_start_dialog_id", "");
        }
    }
}
