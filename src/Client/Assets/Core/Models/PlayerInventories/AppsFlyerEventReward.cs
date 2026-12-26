// PORTED_CLASS: Assets.Core.Models.PlayerInventories.AppsFlyerEventReward
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.PlayerInventories
{
    public class AppsFlyerEventReward : Reward
    {
        private readonly string _eventId;
        private readonly Dictionary<string, string> _eventValues;

        // PORTED_RVA: 0x5c9aec0
        public AppsFlyerEventReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _eventId = descrNode.GetString("event_id", "");
            IDictionary<string, object> eventValuesNode = descrNode.TryGetNode("event_values");
            _eventValues = new Dictionary<string, string>(eventValuesNode.Count);
            foreach (string key in eventValuesNode.Keys)
            {
                _eventValues[key] = eventValuesNode.GetString(key, "");
            }
        }

        // PORTED_RVA: 0x5c9b374
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = default)
        {
            GameManager.Instance.AnalyticsManager.SendAppsflyerEvent(_eventId, _eventValues);
            return new EmptyRewardResult(Type);
        }
    }
}
