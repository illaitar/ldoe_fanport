// PORTED_CLASS: Models.Message.OpenRewardsBoxMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class OpenRewardsBoxMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _rewardsBoxId = new StringProperty("id");

        // PORTED_RVA: 0x8b1f2dc
        public OpenRewardsBoxMessage(string rewardsBoxId)
            : base("open_rewards_box")
        {
            AddProperty();
            _rewardsBoxId.Value = rewardsBoxId;
        }

        // PORTED_RVA: 0x8b1f3c4
        private void AddProperty()
        {
            _data.AddProperty(_rewardsBoxId);
        }
    }
}
