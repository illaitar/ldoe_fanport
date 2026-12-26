// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.MidSeasonPremiumAnalyticsReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class MidSeasonPremiumAnalyticsReward : Reward
    {
        private readonly IList<string> _resources;
        private readonly string _playerInventoryId;
        private readonly string _stackAnalyticsParamId;
        private readonly int _premiumType;

        // PORTED_RVA: 0x4703a80
        public MidSeasonPremiumAnalyticsReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _premiumType = descrNode.GetInt("premium_type", 0);
            _resources = descrNode.GetStringList("resources");
            _playerInventoryId = descrNode.GetString("player_inventory_id", "");
            _stackAnalyticsParamId = descrNode.GetString("stack_analytics_param_id", "analytics_id");
        }

        // PORTED_RVA: 0x4703bc8
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            Dictionary<string, int> counters = new Dictionary<string, int>(30);
            Player player = entity.Context.Player;
            foreach (string resourceId in _resources)
            {
                IResource resource = player.Resources[resourceId];
                counters[resource.Id] = (int)resource.GetAmount();
            }

            foreach (IInventoryStack stack in player.PlayerInventories.Get(_playerInventoryId).Stacks)
            {
                string key = stack.AdditionalData.TryGetValue(_stackAnalyticsParamId, out object paramVal)
                    ? paramVal.ToString()
                    : stack.Id;
                counters.TryGetValue(key, out int existing);
                counters[key] = existing + stack.GetAmount();
            }

            entity.Context.AnalyticsManager.SendMidSeasonPremiumBoughtTrack(_premiumType, counters);
            return new EmptyRewardResult(Type);
        }
    }
}
