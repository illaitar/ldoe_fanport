// PORTED_CLASS: Framework.Legacy.Ecs.System.ISystem
namespace Framework.Legacy.Ecs.System
{
    public interface ISystem : global::Framework.Legacy.Core.Identified.IIdentified
    {
        void Add(global::Framework.Legacy.Ecs.Entity.IEntity entity);
        void Remove(global::Framework.Legacy.Ecs.Entity.IEntity entity);
    }
}
