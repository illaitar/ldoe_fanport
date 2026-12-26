// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.LocationInboxMessageReward
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Sync.Mailbox;
using Assets.Core.Models.Sync.Mailbox.Letters;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class LocationInboxMessageReward : Reward
    {
        private readonly string _message;

        // PORTED_RVA: 0x4701fc4
        public LocationInboxMessageReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _message = descrNode.GetString("message", "");
        }

        // PORTED_RVA: 0x4702050
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            EntityContext context = GameManager.Instance.EntityContext;
            long now = (long)context.TsNow.Now;
            Dictionary<string, object> data = new Dictionary<string, object>();
            data.Add("id", _message);
            data.Add("receive_ts", now);
            data.Add("is_checked", false);
            SyncMailboxLetterDescription description = context.References.SyncMailboxLetterDescriptions[_message];
            IMailboxLetter letter = FactoryManager.Factory.Build<IMailboxLetter>(description.Type, context, data);
            context.Player.SyncMailboxModel.PutMessage(letter);
            return new EmptyRewardResult(Type);
        }
    }
}
