// PORTED_CLASS: Framework.Legacy.Resource.Static.StaticResourceDescription
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Typed;
using Framework.Legacy.Ecs.Resource;

namespace Framework.Legacy.Resource.Static
{
    public class StaticResourceDescription : ResourceDescription, IStaticResourceDescription, IResourceDescription, ITyped, IIdentified
    {
        // PORTED_RVA: 0x8903ab4
        public StaticResourceDescription(string id, string type)
            : base(id, type)
        {
        }
    }
}
