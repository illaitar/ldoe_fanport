// PORTED_CLASS: Framework.Legacy.Ecs.Resource.ResourceDescription
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Typed;

namespace Framework.Legacy.Ecs.Resource
{
    public abstract class ResourceDescription : Typed, IResourceDescription, ITyped, IIdentified
    {
        // PORTED_RVA: 0x88f74d4
        protected ResourceDescription(string id, string type)
            : base(id, type)
        {
        }
    }
}
