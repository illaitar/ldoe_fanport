// PORTED_CLASS: Framework.Legacy.Resource.Limited.LimitedResourceDescription
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Typed;
using Framework.Legacy.Ecs.Resource;
using Framework.Legacy.Resource.Maximum;

namespace Framework.Legacy.Resource.Limited
{
    public class LimitedResourceDescription : MaximumResourceDescription, ILimitedResourceDescription, IMaximumResourceDescription, IResourceDescription, ITyped, IIdentified
    {
        // PORTED_RVA: 0x8903d64
        public LimitedResourceDescription(string id, string type, long maximum)
            : base(id, type, maximum)
        {
        }
    }
}
