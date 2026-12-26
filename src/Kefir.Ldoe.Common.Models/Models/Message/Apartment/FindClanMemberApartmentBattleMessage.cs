// PORTED_CLASS: Models.Message.Apartment.FindClanMemberApartmentBattleMessage
using Framework.Legacy.Core.Property;

namespace Models.Message.Apartment
{
    public class FindClanMemberApartmentBattleMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _member = new StringProperty("member");
        private readonly StringProperty _cluster = new StringProperty("cluster");

        // PORTED_RVA: 0x8b2a878
        public FindClanMemberApartmentBattleMessage(string member, string cluster)
            : base("find_clan_member_apartment_battle")
        {
            AddProperties();
            _member.Value = member;
            _cluster.Value = cluster;
        }

        // PORTED_RVA: 0x8b2a9c0
        private void AddProperties()
        {
            _data.AddProperty(_member);
            _data.AddProperty(_cluster);
        }
    }
}
