// PORTED_CLASS: Framework.Legacy.Ecs.Entity.IEntityDescription
namespace Framework.Legacy.Ecs.Entity
{
    public interface IEntityDescription : global::Framework.Legacy.Core.Typed.ITyped, global::Framework.Legacy.Core.Identified.IIdentified
    {
        global::Framework.Legacy.Ecs.Strategy.IStrategy Replication { get; }
    }
}
