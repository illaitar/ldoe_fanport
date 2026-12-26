// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.PoliceStation.TicketsViewDescription
namespace Assets.Core.Game.Dialogs.Inventory.PoliceStation
{
    public class TicketsViewDescription
    {
        public string PanelId
        {
            // PORTED_RVA: 0x50b2904
            get;
        }
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Inventory.PoliceStation.TicketViewDescription> Tickets
        {
            // PORTED_RVA: 0x50b290c
            get;
        }

        // PORTED_RVA: 0x50b2914
        public TicketsViewDescription(global::System.Collections.Generic.IDictionary<string, object> paramsNode)
        {
            PanelId = global::Extensions.RawNodeExtension.GetString(paramsNode, "panel_id", "tickets_exchange");
            Tickets = new global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Inventory.PoliceStation.TicketViewDescription>();
            var ticketsNode = global::Extensions.RawNodeExtension.GetNode(paramsNode, "tickets");
            foreach (var kvp in ticketsNode)
            {
                Tickets.Add(new global::Assets.Core.Game.Dialogs.Inventory.PoliceStation.TicketViewDescription(global::Extensions.RawNodeExtension.GetNode(ticketsNode, kvp.Key)));
            }
        }
    }
}
