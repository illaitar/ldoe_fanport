// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.HardMode.TerminalCoordinatesViewDescription
namespace Assets.Core.Game.Dialogs.Inventory.HardMode
{
    public class TerminalCoordinatesViewDescription
    {
        public string ActionId
        {
            // PORTED_RVA: 0x50c5b98
            get;
            // PORTED_RVA: 0x50c5ba0
            private set;
        }

        public string CoordsResourseId
        {
            // PORTED_RVA: 0x50c5ba8
            get;
            // PORTED_RVA: 0x50c5bb0
            private set;
        }

        public string NoDataText
        {
            // PORTED_RVA: 0x50c5bb8
            get;
            // PORTED_RVA: 0x50c5bc0
            private set;
        }

        public string HasDataText
        {
            // PORTED_RVA: 0x50c5bc8
            get;
            // PORTED_RVA: 0x50c5bd0
            private set;
        }

        public string CoordsText
        {
            // PORTED_RVA: 0x50c5bd8
            get;
            // PORTED_RVA: 0x50c5be0
            private set;
        }

        public string LoadingText
        {
            // PORTED_RVA: 0x50c5be8
            get;
            // PORTED_RVA: 0x50c5bf0
            private set;
        }

        public string ConnectDeviceText
        {
            // PORTED_RVA: 0x50c5bf8
            get;
            // PORTED_RVA: 0x50c5c00
            private set;
        }

        public global::System.Collections.Generic.List<string> PriceStackIds
        {
            // PORTED_RVA: 0x50c5c08
            get;
            // PORTED_RVA: 0x50c5c10
            private set;
        }

        public global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Game.Dialogs.Inventory.HardMode.TerminalCoordinateViewDescription> Coords
        {
            // PORTED_RVA: 0x50c5c18
            get;
            // PORTED_RVA: 0x50c5c20
            private set;
        }

        // PORTED_RVA: 0x50c5c28
        public TerminalCoordinatesViewDescription(global::System.Collections.Generic.IDictionary<string, object> node)
        {
            ActionId = global::Extensions.RawNodeExtension.GetString(node, "coords_action_id", string.Empty);
            CoordsResourseId = global::Extensions.RawNodeExtension.GetString(node, "coords_resourse_id", string.Empty);
            NoDataText = global::Extensions.RawNodeExtension.GetString(node, "no_data_text", string.Empty);
            HasDataText = global::Extensions.RawNodeExtension.GetString(node, "has_data_text", string.Empty);
            CoordsText = global::Extensions.RawNodeExtension.GetString(node, "coords_text", string.Empty);
            LoadingText = global::Extensions.RawNodeExtension.GetString(node, "loading_text", string.Empty);
            ConnectDeviceText = global::Extensions.RawNodeExtension.GetString(node, "connect_device_text", string.Empty);
            PriceStackIds = global::Extensions.RawNodeExtension.GetStringList(node, "price_stack_ids");
            Coords = new global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Game.Dialogs.Inventory.HardMode.TerminalCoordinateViewDescription>();
            global::System.Collections.Generic.IDictionary<string, object> coordsNode = global::Extensions.RawNodeExtension.GetNode(node, "coords");
            foreach (global::System.Collections.Generic.KeyValuePair<string, object> kvp in coordsNode)
            {
                Coords[kvp.Key] = new global::Assets.Core.Game.Dialogs.Inventory.HardMode.TerminalCoordinateViewDescription(global::Extensions.RawNodeExtension.GetNode(coordsNode, kvp.Key));
            }
        }
    }
}
