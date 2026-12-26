// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.StatsDialogDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class StatsDialogDescription : Description
    {
        // PORTED_RVA: 0x507d0dc
        public IRequirement LevelUpAvailable { get; }

        // PORTED_RVA: 0x5078f74
        public StatsDialogDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            LevelUpAvailable = BuildTypedDescription<IRequirement>(descrNode.GetNode("level_up_available"));
        }
    }
}
