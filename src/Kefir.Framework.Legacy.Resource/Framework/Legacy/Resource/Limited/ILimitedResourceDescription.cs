// PORTED_CLASS: Framework.Legacy.Resource.Limited.ILimitedResourceDescription
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Typed;
using Framework.Legacy.Ecs.Resource;
using Framework.Legacy.Resource.Maximum;

namespace Framework.Legacy.Resource.Limited
{
    public interface ILimitedResourceDescription : IMaximumResourceDescription, IResourceDescription, ITyped, IIdentified
    {
    }
}
