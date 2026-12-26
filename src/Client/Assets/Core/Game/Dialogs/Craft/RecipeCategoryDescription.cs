// PORTED_CLASS: Assets.Core.Game.Dialogs.Craft.RecipeCategoryDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Dialogs.Craft
{
    public class RecipeCategoryDescription : Description
    {
        public string Category
        {
            // PORTED_RVA: 0x52180f8
            get;
        }

        public string Icon
        {
            // PORTED_RVA: 0x5218100
            get;
        }

        public bool General
        {
            // PORTED_RVA: 0x5218108
            get;
        }

        // PORTED_RVA: 0x5217a8c
        public RecipeCategoryDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            Category = descrNode.GetString("category", string.Empty);
            Icon = descrNode.GetString("icon", string.Empty);
            General = descrNode.GetBool("general", false);
        }
    }
}
