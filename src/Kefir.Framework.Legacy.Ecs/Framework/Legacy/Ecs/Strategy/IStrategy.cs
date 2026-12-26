// PORTED_CLASS: Framework.Legacy.Ecs.Strategy.IStrategy
namespace Framework.Legacy.Ecs.Strategy
{
    public interface IStrategy
    {
        bool Contains(string key, global::Framework.Legacy.Core.ReplicationSettings.IReplicationSettings settings);
    }
}
