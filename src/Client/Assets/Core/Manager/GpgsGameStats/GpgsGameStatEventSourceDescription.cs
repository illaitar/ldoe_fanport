// PORTED_CLASS: Assets.Core.Manager.GpgsGameStats.GpgsGameStatEventSourceDescription
using Extensions;

namespace Assets.Core.Manager.GpgsGameStats
{
    public abstract class GpgsGameStatEventSourceDescription : global::Assets.Core.Manager.GpgsGameStats.IGpgsGameStatEventSourceDescription, global::Core.Models.Typed.ITyped
    {
        // PORTED_RVA: 0x5868b44
        public string Type { get; }

        public abstract global::System.Collections.Generic.IReadOnlyList<global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatProperty> Properties { get; }

        // PORTED_RVA: 0x5866f38
        protected GpgsGameStatEventSourceDescription(global::System.Collections.Generic.IDictionary<string, object> descrNode)
        {
            Type = descrNode.GetString("type", "");
        }

        public abstract global::Assets.Core.Manager.GpgsGameStats.IGpgsGameStatEventTracker CreateTracker(global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEventDescription description);
    }
}
