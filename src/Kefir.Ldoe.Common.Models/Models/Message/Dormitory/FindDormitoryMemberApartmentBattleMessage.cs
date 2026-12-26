// PORTED_CLASS: Models.Message.Dormitory.FindDormitoryMemberApartmentBattleMessage
using Framework.Legacy.Core.Property;

namespace Models.Message.Dormitory
{
    public class FindDormitoryMemberApartmentBattleMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _member = new StringProperty("member");
        private readonly StringProperty _cluster = new StringProperty("cluster");

        // PORTED_RVA: 0x8b28398
        public FindDormitoryMemberApartmentBattleMessage(string member, string cluster)
            : base("find_dormitory_member_apartment_battle")
        {
            AddProperties();
            _member.Value = member;
            _cluster.Value = cluster;
        }

        // PORTED_RVA: 0x8b284e0
        private void AddProperties()
        {
            _data.AddProperty(_member);
            _data.AddProperty(_cluster);
        }
    }
}
