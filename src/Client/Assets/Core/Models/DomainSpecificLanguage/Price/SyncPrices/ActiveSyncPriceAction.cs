// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices.ActiveSyncPriceAction
using System;
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Users;
using Client.Models.References;
using Core.Models.Typed;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Message;
using Models.Message;
using Models.Prices;
using Models.SyncActions;

namespace Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices
{
    public sealed class ActiveSyncPriceAction : TypedDescription, ISyncPriceAction, ITypedDescription, IDescription, IIdentified, ITyped
    {
        private readonly IRequirement _requirement;
        private readonly IReward _reward;
        private readonly IReward _failReward;
        private readonly IReward _analyticsReward;
        private readonly IPrice _clientPrice;
        private ISyncPrice _syncPrice;

        // PORTED_RVA: 0x450e898
        public ISyncPrice SyncPrice
        {
            get
            {
                if (_syncPrice == null)
                {
                    _syncPrice = new SyncPrice(Id, GetCurrency(), new ActiveSyncActionAmountPresenter(ServerAction));
                }

                return _syncPrice;
            }
        }

        // PORTED_RVA: 0x450ebe4
        public string ClientResourceId { get; }

        // PORTED_RVA: 0x450ebec
        public IAmount ClientPriceAmount { get; }

        // PORTED_RVA: 0x450ebf4
        public string ServerAction { get; }

        // PORTED_RVA: 0x450ebfc
        public string ItemAnalytics { get; }

        // PORTED_RVA: 0x450ec04
        public bool SendAnalyticsInClientCommand { get; }

        // PORTED_RVA: 0x450ec0c
        public IReward Reward => _reward;

        // PORTED_RVA: 0x450ec14
        public ActiveSyncPriceAction(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            IDictionary<string, object> dictionary = descrNode.TryGetNode("requirement");
            IDictionary<string, object> dictionary2 = descrNode.TryGetNode("reward");
            IDictionary<string, object> dictionary3 = descrNode.TryGetNode("fail_reward");
            IDictionary<string, object> dictionary4 = descrNode.TryGetNode("analytics_reward");
            _requirement = FactoryManager.Factory.Build<IRequirement>(dictionary.GetString("type"), dictionary);
            _reward = FactoryManager.Factory.Build<IReward>(dictionary2.GetString("type"), dictionary2);
            _failReward = FactoryManager.Factory.Build<IReward>(dictionary3.GetString("type"), dictionary3);
            _analyticsReward = FactoryManager.Factory.Build<IReward>(dictionary4.GetString("type"), dictionary4);
            IDictionary<string, object> dictionary5 = descrNode.TryGetNode("client_price");
            _clientPrice = BuildTypedDescription<IPrice>(dictionary5);
            ClientResourceId = dictionary5.GetString("resource");
            ClientPriceAmount = BuildTypedDescription<IAmount>(dictionary5.GetValue("amount", 0));
            ServerAction = descrNode.GetString("server_action");
            ItemAnalytics = descrNode.GetString("item_analytics");
            SendAnalyticsInClientCommand = descrNode.GetBool("send_analytics", true);
        }

        // PORTED_RVA: 0x450e978
        public string GetCurrency()
        {
            if (References.Instance.SyncReferences.Get<ISyncAction>("actions")[ServerAction].Price is global::Models.Prices.ResourcePrice resourcePrice)
            {
                return resourcePrice.ResourceId;
            }

            return string.Empty;
        }

        // PORTED_RVA: 0x450f2b0
        public bool Make(string placeAnalytics, Player player, Action executeCallback = default, Action failExecuteCallback = default, IArguments arguments = default)
        {
            bool isEmpty = player.ServerCommandModel.IsEmpty;
            if (isEmpty)
            {
                string itemAmountAnalytics = arguments != null ? arguments.GetString("reward_count") : string.Empty;
                SyncClientCommand action = new SyncClientCommand(placeAnalytics, player, this, executeCallback, failExecuteCallback, ItemAnalytics, itemAmountAnalytics);
                player.ServerCommandModel.AddAction(action);
            }

            return isEmpty;
        }

        // PORTED_RVA: 0x450f55c
        public async IAwaiter<bool> MakeAsync(string placeAnalytics, Player player, Action executeCallback = default, Action failExecuteCallback = default, IArguments arguments = default)
        {
            if (!player.ServerCommandModel.IsEmpty)
            {
                return false;
            }

            string itemAmountAnalytics = arguments != null ? arguments.GetString("reward_count") : string.Empty;
            SyncClientCommand action = new SyncClientCommand(placeAnalytics, player, this, executeCallback, failExecuteCallback, ItemAnalytics, itemAmountAnalytics);
            return (await player.ServerCommandModel.AddAction(action)).Item1.IsRight;
        }

        // PORTED_RVA: 0x450f6a8
        public void Execute(Player player)
        {
            _clientPrice.Pay(player);
            IArguments arguments = player.Context.Arguments;
            _reward.Award(player, arguments);
            _analyticsReward.Award(player, arguments);
        }

        // PORTED_RVA: 0x450f868
        public void FailExecute(Player player)
        {
            IArguments arguments = player.Context.Arguments;
            _failReward.Award(player, arguments);
        }

        // PORTED_RVA: 0x450f930
        public bool Check(Player player, IArguments args = default)
        {
            if (CheckPrice(player, args) && CheckClientPrice(player, args))
            {
                return CheckRequirement(player, args);
            }

            return false;
        }

        // PORTED_RVA: 0x450f988
        public bool CheckPrice(Player player, IArguments args = default)
        {
            return SyncPrice.Check(player, args);
        }

        // PORTED_RVA: 0x450fa4c
        public bool CheckClientPrice(Player player, IArguments args = default)
        {
            return _clientPrice.Check(player, args);
        }

        // PORTED_RVA: 0x450fb0c
        public bool CheckRequirement(Player player, IArguments args = default)
        {
            return _requirement.Check(player, args);
        }

        // PORTED_RVA: 0x450fbc4
        public string GetResourceIcon(References references)
        {
            return references.ServerResourceViewDescriptions[SyncPrice.ResourceId].IconSmall;
        }

        // PORTED_RVA: 0x450fcac
        public IRewardInfo GetRewardInfo(GameManager manager)
        {
            return FactoryManager.Factory.Build<IRewardInfo>(_reward.Type, manager, _reward);
        }

        // PORTED_RVA: 0x450fe60
        public IMessage GetMessage(IEntity entity)
        {
            return new InvokeSimpleServerActionMessage(ServerAction);
        }
    }
}
