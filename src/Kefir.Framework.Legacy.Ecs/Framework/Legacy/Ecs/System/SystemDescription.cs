// PORTED_CLASS: Framework.Legacy.Ecs.System.SystemDescription
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Typed;

namespace Framework.Legacy.Ecs.System
{
    public abstract class SystemDescription : Typed, ISystemDescription, ITyped, IIdentified
    {
        // PORTED_RVA: 0x88f3c6c
        protected SystemDescription(string id, string type)
            : base(id, type)
        {
        }
    }
}
