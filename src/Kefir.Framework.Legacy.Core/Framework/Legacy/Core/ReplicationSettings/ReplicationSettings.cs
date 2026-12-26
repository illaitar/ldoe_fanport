// PORTED_CLASS: Framework.Legacy.Core.ReplicationSettings.ReplicationSettings
namespace Framework.Legacy.Core.ReplicationSettings
{
    public class ReplicationSettings : IReplicationSettings
    {
        // PORTED_RVA: 0x88e44ac
        public static readonly ReplicationSettings Default = new ReplicationSettings(null);
        public static readonly ReplicationSettings Room = new ReplicationSettings("room");
        public static readonly ReplicationSettings Full = new ReplicationSettings("full");
        public static readonly ReplicationSettings Member = new ReplicationSettings("member");

        // PORTED_RVA: 0x88e446c
        public int ClientVersion { get; }

        // PORTED_RVA: 0x88e4474
        public string Group { get; }

        // PORTED_RVA: 0x88e447c
        public ReplicationSettings(string group)
        {
            Group = group;
        }
    }
}
