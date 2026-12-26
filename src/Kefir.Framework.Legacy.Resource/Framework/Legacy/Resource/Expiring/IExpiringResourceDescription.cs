// PORTED_CLASS: Framework.Legacy.Resource.Expiring.IExpiringResourceDescription
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Typed;
using Framework.Legacy.Ecs.Resource;
using Framework.Legacy.Resource.Maximum;

namespace Framework.Legacy.Resource.Expiring
{
    public interface IExpiringResourceDescription : IMaximumResourceDescription, IResourceDescription, ITyped, IIdentified
    {
        long Begin { get; }
        long Period { get; }
    }
}
