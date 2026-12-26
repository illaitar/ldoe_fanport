// PORTED_CLASS: Framework.Legacy.Resource.Maximum.IMaximumResourceDescription
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Typed;
using Framework.Legacy.Ecs.Resource;

namespace Framework.Legacy.Resource.Maximum
{
    public interface IMaximumResourceDescription : IResourceDescription, ITyped, IIdentified
    {
        long Maximum { get; }
    }
}
