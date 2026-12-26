// PORTED_CLASS: Assets.Core.Manager.GpgsGameStats.GpgsGameStatProperty
namespace Assets.Core.Manager.GpgsGameStats
{
    public readonly struct GpgsGameStatProperty
    {
        public readonly string Name;
        public readonly global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatPropertyType Type;

        // PORTED_RVA: 0x5867584
        public GpgsGameStatProperty(string name, global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatPropertyType type)
        {
            Name = name;
            Type = type;
        }
    }
}
