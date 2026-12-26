// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.UnlockChestLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class UnlockChestLocationActionViewDescription : LocationActionViewDescriptionBase
    {
        // PORTED_RVA: 0x466ecd0
        // PORTED_RVA: 0x466ecd8
        public string LootDialogId { get; private set; }

        // PORTED_RVA: 0x466ece0
        public UnlockChestLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            LootDialogId = descrNode.GetString("loot_dialog_id", "loot");
        }
    }
}
