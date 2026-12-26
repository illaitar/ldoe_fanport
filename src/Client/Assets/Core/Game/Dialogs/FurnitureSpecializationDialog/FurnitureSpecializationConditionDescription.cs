// PORTED_CLASS: Assets.Core.Game.Dialogs.FurnitureSpecializationDialog.FurnitureSpecializationConditionDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;

namespace Assets.Core.Game.Dialogs.FurnitureSpecializationDialog
{
    public class FurnitureSpecializationConditionDescription : Description
    {
        public string Icon;
        public string Name;
        public IAmount CurrentAmount;
        public IAmount MaxAmount;
        public string NotificationLabel;
        public string NotificationDescription;

        // PORTED_RVA: 0x5178a20
        public FurnitureSpecializationConditionDescription(IDictionary<string, object> descrNode)
            : base("", descrNode)
        {
            Icon = descrNode.GetString("icon", "");
            Name = descrNode.GetString("name", "");
            CurrentAmount = BuildTypedDescription<IAmount>(descrNode.GetValue("amount", 0));
            MaxAmount = BuildTypedDescription<IAmount>(descrNode.GetValue("max_amount", 0));
            NotificationLabel = descrNode.GetString("notification_label", "");
            NotificationDescription = descrNode.GetString("notification_description", "");
        }
    }
}
