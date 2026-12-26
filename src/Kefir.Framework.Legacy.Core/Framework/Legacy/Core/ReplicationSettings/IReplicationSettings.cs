// PORTED_CLASS: Framework.Legacy.Core.ReplicationSettings.IReplicationSettings
namespace Framework.Legacy.Core.ReplicationSettings
{
    public interface IReplicationSettings
    {
        string Group { get; }
        int ClientVersion { get; }
    }
}
