// PORTED_CLASS: Framework.Legacy.Ecs.Entity.EntityDescription
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Typed;
using Framework.Legacy.Ecs.Strategy;

namespace Framework.Legacy.Ecs.Entity
{
    public abstract class EntityDescription : Typed, IEntityDescription, ITyped, IIdentified
    {
        // PORTED_RVA: 0x88f773c
        public IStrategy Replication { get; }

        // PORTED_RVA: 0x88f770c
        protected EntityDescription(string id, string type, IStrategy replication)
            : base(id, type)
        {
            Replication = replication;
        }
    }
}
