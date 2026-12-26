// PORTED_CLASS: Assets.Core.Models.Trader.TraderRecipeDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Identified;
using Extensions;

namespace Assets.Core.Models.Trader
{
    public class TraderRecipeDescription : Description.Description, ITraderRecipeDescription, IDescription, IIdentified
    {
        private string _firstTradeBoolFlag;
        private readonly IReward _reward;
        private TraderRecipeItemDescription[] _priceItems;

        // PORTED_RVA: 0x5b9932c
        private string _coinPriceActionId { get; }

        // PORTED_RVA: 0x5b997d4
        public string FirstTradeBoolFlag => _firstTradeBoolFlag;

        // PORTED_RVA: 0x5b997dc
        public IReward Reward => _reward;

        // PORTED_RVA: 0x5b997e4
        public TraderRecipeItemDescription[] PriceItems => _priceItems;

        // PORTED_RVA: 0x5b997ec
        public string CoinPriceActionId => _coinPriceActionId;

        // PORTED_RVA: 0x5b997f4
        public string LockTerm { get; }

        // PORTED_RVA: 0x5b99334
        public TraderRecipeDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _reward = BuildTypedDescription<IReward>(descrNode.GetNode("reward"));
            _firstTradeBoolFlag = descrNode.GetString("first_trade_bool_flag");
            IList<IDictionary<string, object>> nodeList = descrNode.GetNodeList("price");
            _priceItems = new TraderRecipeItemDescription[nodeList.Count];
            for (int i = 0; i < nodeList.Count; i++)
            {
                _priceItems[i] = new TraderRecipeItemDescription(string.Empty, nodeList[i]);
            }
            _coinPriceActionId = descrNode.GetString("coin_price_action");
            LockTerm = descrNode.GetString("lock_term");
        }
    }
}
