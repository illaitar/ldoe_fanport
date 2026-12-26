// PORTED_CLASS: LdoeClient.Models.Chat.MessageValue.TagValues.TagValue
namespace LdoeClient.Models.Chat.MessageValue.TagValues
{
    public class TagValue
    {
        public enum OwnerType
        {
            OtherPlayer = 0,
            Player = 1,
            System = 2,
        }

        private readonly string _battleTag;
        private readonly string _name;
        private readonly long _index;
        private readonly OwnerType _owner;

        // PORTED_RVA: 0x89e2048
        public string BattleTag => _battleTag;

        // PORTED_RVA: 0x89e2050
        public string Name => _name;

        // PORTED_RVA: 0x89e2058
        public long Index => _index;

        // PORTED_RVA: 0x89e2060
        public OwnerType Owner => _owner;

        // PORTED_RVA: 0x89d424c
        public bool IsPlayer => _owner == OwnerType.Player;

        // PORTED_RVA: 0x89dbd80
        public TagValue(string battleTag, string name, long index, OwnerType owner)
        {
            _battleTag = battleTag;
            _name = name;
            _index = index;
            _owner = owner;
        }
    }
}
