// PORTED_CLASS: Models.Message.SetRankUserClanMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class SetRankUserClanMessage : global::Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _target = new StringProperty("uid");
        private readonly StringProperty _rank = new StringProperty("rank");

        // PORTED_RVA: 0x8b224bc
        public SetRankUserClanMessage(string target, string rank) : base("set_rank_user_clan")
        {
            AddProperties();
            _target.Value = target;
            _rank.Value = rank;
        }

        // PORTED_RVA: 0x8b22604
        private void AddProperties()
        {
            _data.AddProperty(_target);
            _data.AddProperty(_rank);
        }
    }
}
