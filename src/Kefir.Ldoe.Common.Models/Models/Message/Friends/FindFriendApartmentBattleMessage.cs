// PORTED_CLASS: Models.Message.Friends.FindFriendApartmentBattleMessage
using Framework.Legacy.Core.Property;

namespace Models.Message.Friends
{
    public class FindFriendApartmentBattleMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _index = new StringProperty("index");
        private readonly StringProperty _cluster = new StringProperty("cluster");

        // PORTED_RVA: 0x8b27878
        public FindFriendApartmentBattleMessage(string index, string cluster)
            : base("find_friend_apartment_battle")
        {
            AddProperties();
            _index.Value = index;
            _cluster.Value = cluster;
        }

        // PORTED_RVA: 0x8b279c0
        private void AddProperties()
        {
            _data.AddProperty(_index);
            _data.AddProperty(_cluster);
        }
    }
}
