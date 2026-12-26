// PORTED_CLASS: Models.Message.Apartment.FindApartmentBattleMessage
using Framework.Legacy.Core.Property;

namespace Models.Message.Apartment
{
    public class FindApartmentBattleMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _cluster = new StringProperty("cluster");

        // PORTED_RVA: 0x8b2a718
        public FindApartmentBattleMessage(string cluster)
            : base("find_apartment_battle")
        {
            AddProperties();
            _cluster.Value = cluster;
        }

        // PORTED_RVA: 0x8b2a800
        private void AddProperties()
        {
            _data.AddProperty(_cluster);
        }
    }
}
