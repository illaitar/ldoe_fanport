// PORTED_CLASS: Assets.Core.Game.Dialogs.Craft.CraftDialogDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Dialogs.Craft
{
    public class CraftDialogDescription : Description
    {
        public string CraftRewardId
        {
            // PORTED_RVA: 0x5217800
            get;
        }

        public IList<RecipeCategoryDescription> CategoryDescriptions
        {
            // PORTED_RVA: 0x5217808
            get;
        }

        // PORTED_RVA: 0x5217810
        public CraftDialogDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            CraftRewardId = descrNode.GetString("craft_reward_id", string.Empty);
            CategoryDescriptions = CreateDescriptionList(descrNode.GetNodeList("categories"), node => new RecipeCategoryDescription(node));
        }
    }
}
