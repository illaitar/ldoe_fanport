// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.PoliceStation.TicketViewDescription
namespace Assets.Core.Game.Dialogs.Inventory.PoliceStation
{
    public class TicketViewDescription
    {
        public string Icon
        {
            // PORTED_RVA: 0x50b18a0
            get;
        }
        public string PriceAmount
        {
            // PORTED_RVA: 0x50b18a8
            get;
        }
        public string RewardAmount
        {
            // PORTED_RVA: 0x50b18b0
            get;
        }
        public string PriceIcon
        {
            // PORTED_RVA: 0x50b18b8
            get;
        }
        public string ActionId
        {
            // PORTED_RVA: 0x50b18c0
            get;
        }

        // PORTED_RVA: 0x50b18c8
        public TicketViewDescription(global::System.Collections.Generic.IDictionary<string, object> descrNode)
        {
            Icon = global::Extensions.RawNodeExtension.GetString(descrNode, "icon", string.Empty);
            PriceAmount = global::Extensions.RawNodeExtension.GetString(descrNode, "price_amount", string.Empty);
            RewardAmount = global::Extensions.RawNodeExtension.GetString(descrNode, "reward_amount", string.Empty);
            PriceIcon = global::Extensions.RawNodeExtension.GetString(descrNode, "price_icon", string.Empty);
            ActionId = global::Extensions.RawNodeExtension.GetString(descrNode, "action_id", string.Empty);
        }
    }
}
