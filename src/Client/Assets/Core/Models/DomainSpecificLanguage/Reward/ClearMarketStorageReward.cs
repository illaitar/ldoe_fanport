// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.ClearMarketStorageReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class ClearMarketStorageReward : Reward
    {
        private const string _poolsParameter = "pools";
        private const string _uniqueItemsParameter = "unique_items";
        private readonly string _market;
        private readonly bool _removeUniqueItems;

        // PORTED_RVA: 0x46daaf4
        public ClearMarketStorageReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _market = descrNode.GetString("market", "");
            _removeUniqueItems = descrNode.GetBool("remove_unique_items");
        }

        // PORTED_RVA: 0x46dabc0
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            PlayerStorageModel model = entity.Get<PlayerStorageModels>("player_storages").GetModel("market_dialog");
            if (model.Storage.ContainsKey(_market))
            {
                IDictionary<string, object> marketNode = model.Storage.GetNode(_market);
                marketNode.Remove(_poolsParameter);
                if (_removeUniqueItems)
                {
                    marketNode.Remove(_uniqueItemsParameter);
                }
                model.SetChanged();
            }
            return new EmptyRewardResult(Type);
        }
    }
}
