// PORTED_CLASS: Framework.Legacy.Ecs.Engine.IEngine
namespace Framework.Legacy.Ecs.Engine
{
    public interface IEngine : global::Framework.Legacy.Ecs.Systems.ISystems
    {
        void Add(global::Framework.Legacy.Ecs.System.ISystem system);
        void Remove(global::Framework.Legacy.Ecs.System.ISystem system);
        void Add(global::Framework.Legacy.Ecs.System.IUpdateSystem system);
        void Remove(global::Framework.Legacy.Ecs.System.IUpdateSystem system);
        void Update(global::Framework.Legacy.Core.Tick.ITick tick);
    }
}
