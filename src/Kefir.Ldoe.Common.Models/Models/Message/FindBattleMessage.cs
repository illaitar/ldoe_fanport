// PORTED_CLASS: Models.Message.FindBattleMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class FindBattleMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _cluster = new StringProperty("cluster");

        // PORTED_RVA: 0x8b1b3a8
        public FindBattleMessage(string cluster)
            : base("find_battle")
        {
            AddProperties();
            _cluster.Value = cluster;
        }

        // PORTED_RVA: 0x8b1b490
        private void AddProperties()
        {
            _data.AddProperty(_cluster);
        }
    }
}
