// PORTED_CLASS: Models.Message.Apartment.FindRandomApartmentBattleMessage
using Framework.Legacy.Core.Property;

namespace Models.Message.Apartment
{
    public class FindRandomApartmentBattleMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _cluster = new StringProperty("cluster");

        // PORTED_RVA: 0x8b2aa78
        public FindRandomApartmentBattleMessage(string cluster)
            : base("find_random_apartment_battle")
        {
            AddProperties();
            _cluster.Value = cluster;
        }

        // PORTED_RVA: 0x8b2ab60
        private void AddProperties()
        {
            _data.AddProperty(_cluster);
        }
    }
}
