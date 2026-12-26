// PORTED_CLASS: Assets.Core.Game.Dialogs.FurnitureSpecializationDialog.FurnitureSpecializationRewardDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Dialogs.FurnitureSpecializationDialog
{
    public class FurnitureSpecializationRewardDescription : Description
    {
        public string Icon;
        public string Name;
        public bool IsRecipe;
        public int Amount;
        public string NotificationLabel;
        public string NotificationDescription;

        // PORTED_RVA: 0x5179dac
        public FurnitureSpecializationRewardDescription(IDictionary<string, object> descrNode)
            : base("", descrNode)
        {
            Icon = descrNode.GetString("icon", "");
            Name = descrNode.GetString("name", "");
            IsRecipe = descrNode.GetBool("is_recipe", false);
            Amount = descrNode.GetInt("amount", 0);
            NotificationLabel = descrNode.GetString("notification_label", "");
            NotificationDescription = descrNode.GetString("notification_description", "");
        }
    }
}
