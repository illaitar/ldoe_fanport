// PORTED_CLASS: Models.Message.StartSquadMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class StartSquadMessage : global::Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _squadLocation = new StringProperty("squad_location");
        private readonly StringProperty _cluster = new StringProperty("cluster");

        // PORTED_RVA: 0x8b22c1c
        public StartSquadMessage(string squadLocation, string cluster) : base("start_squad")
        {
            AddProperties();
            _squadLocation.Value = squadLocation;
            _cluster.Value = cluster;
        }

        // PORTED_RVA: 0x8b22d64
        private void AddProperties()
        {
            _data.AddProperty(_squadLocation);
            _data.AddProperty(_cluster);
        }
    }
}
