// PORTED_CLASS: Framework.Legacy.Ecs.System.IUpdateSystem
namespace Framework.Legacy.Ecs.System
{
    public interface IUpdateSystem : global::Framework.Legacy.Ecs.System.ISystem, global::Framework.Legacy.Core.Identified.IIdentified
    {
        void Update(global::Framework.Legacy.Core.Tick.ITick tick);
    }
}
