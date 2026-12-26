// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices.SyncPriceAction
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

namespace Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices
{
    public class SyncPriceAction : TypedDescription, ISyncPriceAction, ITypedDescription, IDescription, IIdentified, ITyped
    {
        protected readonly IRequirement _requirement;
        protected readonly IReward _reward;
        protected readonly IReward _failReward;
        protected readonly IReward _analyticsReward;
        protected readonly IPrice _clientPrice;

        // PORTED_RVA: 0x4512e80
        public ISyncPrice SyncPrice { get; }

        // PORTED_RVA: 0x4512e88
        public string ClientResourceId { get; }

        // PORTED_RVA: 0x4512e90
        public IAmount ClientPriceAmount { get; }

        // PORTED_RVA: 0x4512e98
        public string ServerAction { get; }

        // PORTED_RVA: 0x4512ea0
        public bool SendAnalyticsInClientCommand { get; }

        // PORTED_RVA: 0x4512ea8
        public string ItemAnalytics { get; }

        // PORTED_RVA: 0x4512eb0
        public IReward Reward => _reward;

        // PORTED_RVA: 0x45111bc
        public SyncPriceAction(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            IDictionary<string, object> node = descrNode.GetNode("requirement");
            IDictionary<string, object> node2 = descrNode.GetNode("reward");
            IDictionary<string, object> dictionary = descrNode.TryGetNode("fail_reward");
            IDictionary<string, object> dictionary2 = descrNode.TryGetNode("analytics_reward");
            IDictionary<string, object> node3 = descrNode.GetNode("price");
            SyncPrice = FactoryManager.Factory.Build<ISyncPrice>(node3.GetString("type"), Id, node3);
            _requirement = FactoryManager.Factory.Build<IRequirement>(node.GetString("type"), node);
            _reward = FactoryManager.Factory.Build<IReward>(node2.GetString("type"), node2);
            _failReward = FactoryManager.Factory.Build<IReward>(dictionary.GetString("type"), dictionary);
            _analyticsReward = FactoryManager.Factory.Build<IReward>(dictionary2.GetString("type"), dictionary2);
            IDictionary<string, object> dictionary3 = descrNode.TryGetNode("client_price");
            _clientPrice = BuildTypedDescription<IPrice>(dictionary3);
            ClientResourceId = dictionary3.GetString("resource");
            ClientPriceAmount = BuildTypedDescription<IAmount>(dictionary3.GetValue("amount", 0));
            ServerAction = node3.GetString("server_action");
            ItemAnalytics = descrNode.GetString("item_analytics");
            SendAnalyticsInClientCommand = descrNode.GetBool("send_analytics", true);
        }

        // PORTED_RVA: 0x4512eb8
        public virtual bool Make(string placeAnalytics, Player player, Action executeCallback = default, Action failExecuteCallback = default, IArguments arguments = default)
        {
            bool isEmpty = player.ServerCommandModel.IsEmpty;
            if (isEmpty)
            {
                if (SyncPrice.IsFree(player))
                {
                    Execute(player);
                    executeCallback?.Invoke();
                }
                else
                {
                    string itemAnalytics = arguments != null ? arguments.GetString("item_analytics", ItemAnalytics) : ItemAnalytics;
                    string itemAmountAnalytics = arguments != null ? arguments.GetString("reward_count") : string.Empty;
                    SyncClientCommand action = new SyncClientCommand(placeAnalytics, player, this, executeCallback, failExecuteCallback, itemAnalytics, itemAmountAnalytics);
                    player.ServerCommandModel.AddAction(action);
                }
            }

            return isEmpty;
        }

        // PORTED_RVA: 0x4513250
        public virtual async IAwaiter<bool> MakeAsync(string placeAnalytics, Player player, Action executeCallback = default, Action failExecuteCallback = default, IArguments arguments = default)
        {
            if (!player.ServerCommandModel.IsEmpty)
            {
                return false;
            }

            if (SyncPrice.IsFree(player))
            {
                Execute(player);
                executeCallback?.Invoke();
                return true;
            }

            string itemAnalytics = arguments != null ? arguments.GetString("item_analytics", ItemAnalytics) : ItemAnalytics;
            string itemAmountAnalytics = arguments != null ? arguments.GetString("reward_count") : string.Empty;
            SyncClientCommand action = new SyncClientCommand(placeAnalytics, player, this, executeCallback, failExecuteCallback, itemAnalytics, itemAmountAnalytics);
            return (await player.ServerCommandModel.AddAction(action)).Item1.IsRight;
        }

        // PORTED_RVA: 0x4511fcc
        public void Execute(Player player)
        {
            _clientPrice.Pay(player);
            IArguments arguments = player.Context.Arguments;
            _reward.Award(player, arguments);
            _analyticsReward.Award(player, arguments);
        }

        // PORTED_RVA: 0x451339c
        public void FailExecute(Player player)
        {
            IArguments arguments = player.Context.Arguments;
            _failReward.Award(player, arguments);
        }

        // PORTED_RVA: 0x4513464
        public bool Check(Player player, IArguments args = default)
        {
            if (CheckPrice(player, args) && CheckClientPrice(player, args))
            {
                return CheckRequirement(player, args);
            }

            return false;
        }

        // PORTED_RVA: 0x45134bc
        public bool CheckPrice(Player player, IArguments args = default)
        {
            return SyncPrice.Check(player, args);
        }

        // PORTED_RVA: 0x4513578
        public bool CheckClientPrice(Player player, IArguments args = default)
        {
            return _clientPrice.Check(player, args);
        }

        // PORTED_RVA: 0x4513638
        public bool CheckRequirement(Player player, IArguments args = default)
        {
            return _requirement.Check(player, args);
        }

        // PORTED_RVA: 0x45136f0
        public string GetCurrency()
        {
            return SyncPrice.ResourceId;
        }

        // PORTED_RVA: 0x4513790
        public string GetResourceIcon(References references)
        {
            return references.ServerResourceViewDescriptions[SyncPrice.ResourceId].IconSmall;
        }

        // PORTED_RVA: 0x4513870
        public IRewardInfo GetRewardInfo(GameManager manager)
        {
            return FactoryManager.Factory.Build<IRewardInfo>(_reward.Type, manager, _reward);
        }

        // PORTED_RVA: 0x4513a24
        public virtual IMessage GetMessage(IEntity entity)
        {
            return new DecreaseResourceMessage(SyncPrice.ResourceId, (int)SyncPrice.GetAmount(entity));
        }
    }
}
