// PORTED_CLASS: Assets.Core.Manager.GpgsGameStats.GpgsGameStatEventDescription
using Extensions;

namespace Assets.Core.Manager.GpgsGameStats
{
    public sealed class GpgsGameStatEventDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x5868740
        public global::Assets.Core.Manager.GpgsGameStats.IGpgsGameStatEventSourceDescription Source { get; }

        // PORTED_RVA: 0x5868748
        public GpgsGameStatEventDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Source = global::Assets.Core.Factory.FactoryManager.Factory.Build<global::Assets.Core.Manager.GpgsGameStats.IGpgsGameStatEventSourceDescription>(descrNode.GetString("type", ""), descrNode);
        }
    }
}
