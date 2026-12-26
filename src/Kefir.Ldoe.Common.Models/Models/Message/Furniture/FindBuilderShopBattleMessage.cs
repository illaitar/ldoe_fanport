// PORTED_CLASS: Models.Message.Furniture.FindBuilderShopBattleMessage
using Framework.Legacy.Core.Property;

namespace Models.Message.Furniture
{
    public class FindBuilderShopBattleMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _cluster = new StringProperty("cluster");

        // PORTED_RVA: 0x8b27334
        public FindBuilderShopBattleMessage(string cluster)
            : base("find_builder_shop_battle")
        {
            AddProperties();
            _cluster.Value = cluster;
        }

        // PORTED_RVA: 0x8b2741c
        private void AddProperties()
        {
            _data.AddProperty(_cluster);
        }
    }
}
