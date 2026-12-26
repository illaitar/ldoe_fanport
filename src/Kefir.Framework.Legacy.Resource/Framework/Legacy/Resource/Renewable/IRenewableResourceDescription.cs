// PORTED_CLASS: Framework.Legacy.Resource.Renewable.IRenewableResourceDescription
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Typed;
using Framework.Legacy.Ecs.Resource;
using Framework.Legacy.Resource.Maximum;

namespace Framework.Legacy.Resource.Renewable
{
    public interface IRenewableResourceDescription : IMaximumResourceDescription, IResourceDescription, ITyped, IIdentified
    {
        long RecoveryTime { get; }
        long RecoveryStep { get; }
    }
}
