// PORTED_CLASS: Assets.Core.Manager.GpgsGameStats.GpgsGameStatEvent
namespace Assets.Core.Manager.GpgsGameStats
{
    public sealed class GpgsGameStatEvent
    {
        // PORTED_RVA: 0x58682e8
        public string Name { get; }

        // PORTED_RVA: 0x58682f0
        public global::System.Collections.Generic.IReadOnlyDictionary<string, object> Properties { get; }

        // PORTED_RVA: 0x58682f8
        public GpgsGameStatEvent(string name, global::System.Collections.Generic.IReadOnlyDictionary<string, object> properties)
        {
            Name = name;
            Properties = properties;
        }
    }
}
