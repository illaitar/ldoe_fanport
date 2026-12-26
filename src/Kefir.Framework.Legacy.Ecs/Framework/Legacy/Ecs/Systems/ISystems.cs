// PORTED_CLASS: Framework.Legacy.Ecs.Systems.ISystems
namespace Framework.Legacy.Ecs.Systems
{
    public interface ISystems
    {
        global::Framework.Legacy.Ecs.System.ISystem Get(string key);
    }
}
