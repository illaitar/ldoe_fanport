// PORTED_CLASS: Models.Message.Pvp.FindPvpBattleMessage
using Framework.Legacy.Core.Property;

namespace Models.Message.Pvp
{
    public class FindPvpBattleMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _cluster = new StringProperty("cluster");

        // PORTED_RVA: 0x8b26eb8
        public FindPvpBattleMessage(string cluster)
            : base("find_pvp_battle")
        {
            AddProperties();
            _cluster.Value = cluster;
        }

        // PORTED_RVA: 0x8b26fa0
        private void AddProperties()
        {
            _data.AddProperty(_cluster);
        }
    }
}
