// PORTED_CLASS: Models.Resources.TimeRangeLongResourceDescription
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Typed;
using Framework.Legacy.Ecs.Resource;
using Framework.Legacy.Resource.Maximum;

namespace Models.Resources
{
    public class TimeRangeLongResourceDescription : MaximumResourceDescription, ITimeRangeLongResourceDescription, IMaximumResourceDescription, IResourceDescription, ITyped, IIdentified
    {
        // PORTED_RVA: 0x8af6954
        public long BeginTs { get; }

        // PORTED_RVA: 0x8af695c
        public long EndTs { get; }

        // PORTED_RVA: 0x8ad9ccc
        public TimeRangeLongResourceDescription(string id, string type, long maximum, long beginTs, long endTs)
            : base(id, type, maximum)
        {
            BeginTs = beginTs;
            EndTs = endTs;
        }
    }
}
