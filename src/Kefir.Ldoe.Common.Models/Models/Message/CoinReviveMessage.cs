// PORTED_CLASS: Models.Message.CoinReviveMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class CoinReviveMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _guid = new StringProperty("guid");
        private readonly BoolProperty _isAbTestGroup = new BoolProperty("is_ab_test_group", false);

        // PORTED_RVA: 0x8b1a414
        public CoinReviveMessage(string guid, bool isAbTestGroup)
            : base("coin_revive")
        {
            AddProperties();
            _guid.Value = guid;
            _isAbTestGroup.Value = isAbTestGroup;
        }

        // PORTED_RVA: 0x8b1a588
        private void AddProperties()
        {
            _data.AddProperty(_guid);
            _data.AddProperty(_isAbTestGroup);
        }
    }
}
