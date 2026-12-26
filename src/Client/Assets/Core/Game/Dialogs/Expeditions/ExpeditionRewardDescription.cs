// PORTED_CLASS: Assets.Core.Game.Dialogs.Expeditions.ExpeditionRewardDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Dialogs.Expeditions
{
    public class ExpeditionRewardDescription : Description
    {
        public new string Id { get; }
        public string Image { get; }
        public int Amount { get; }
        public string NotificationLabel { get; }
        public string NotificationDescription { get; }

        // PORTED_RVA: 0x5188b24
        public ExpeditionRewardDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            Id = descrNode.GetString("id", "");
            Image = descrNode.GetString("image", "");
            Amount = descrNode.GetInt("amount", 1);
            NotificationLabel = descrNode.GetString("notification_label", "");
            NotificationDescription = descrNode.GetString("notification_description", "");
        }
    }
}
