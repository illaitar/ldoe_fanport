// PORTED_CLASS: Models.Message.SetChestClanRanksMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class SetChestClanRanksMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly IntProperty _target = new IntProperty("target", 0);
        private readonly StringProperty _inventory = new StringProperty("inventory");
        private readonly StringSetProperty _ranks = new StringSetProperty("ranks");

        // PORTED_RVA: 0x8b21f4c
        public SetChestClanRanksMessage(int target, string inventory, string[] ranks)
            : base("set_chest_clan_ranks")
        {
            AddProperties();
            _target.Value = target;
            _inventory.Value = inventory;
            for (int i = 0; i < ranks.Length; i++)
            {
                _ranks.Add(ranks[i]);
            }
        }

        // PORTED_RVA: 0x8b22184
        private void AddProperties()
        {
            _data.AddProperty(_target);
            _data.AddProperty(_inventory);
            _data.AddProperty(_ranks);
        }
    }
}
