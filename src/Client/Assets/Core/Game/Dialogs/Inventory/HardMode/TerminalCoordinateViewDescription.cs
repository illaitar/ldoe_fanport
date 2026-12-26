// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.HardMode.TerminalCoordinateViewDescription
namespace Assets.Core.Game.Dialogs.Inventory.HardMode
{
    public class TerminalCoordinateViewDescription
    {
        public string EventId
        {
            // PORTED_RVA: 0x50c5a34
            get;
            // PORTED_RVA: 0x50c5a3c
            private set;
        }

        public float N
        {
            // PORTED_RVA: 0x50c5a44
            get;
            // PORTED_RVA: 0x50c5a4c
            private set;
        }

        public float E
        {
            // PORTED_RVA: 0x50c5a54
            get;
            // PORTED_RVA: 0x50c5a5c
            private set;
        }

        public int Time
        {
            // PORTED_RVA: 0x50c5a64
            get;
            // PORTED_RVA: 0x50c5a6c
            private set;
        }

        // PORTED_RVA: 0x50c5a74
        public TerminalCoordinateViewDescription(global::System.Collections.Generic.IDictionary<string, object> node)
        {
            EventId = global::Extensions.RawNodeExtension.GetString(node, "event_id", string.Empty);
            N = global::Extensions.RawNodeExtension.GetFloat(node, "n");
            E = global::Extensions.RawNodeExtension.GetFloat(node, "e");
            Time = global::Extensions.RawNodeExtension.GetInt(node, "time");
        }
    }
}
