// PORTED_CLASS: Assets.Core.Models.Shop.ShopInboxItem.ShopInboxCumulativeBoxItem
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Shop.ShopCumulativeBox;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.Shop.ShopInboxItem
{
    public class ShopInboxCumulativeBoxItem : ShopInboxGachaItem
    {
        private Dictionary<string, List<int>> _boxRewardIds = new Dictionary<string, List<int>>();

        // PORTED_RVA: 0x5bca810
        // PORTED_RVA: 0x5bca8ac
        public event Action OnTaken;

        // PORTED_RVA: 0x5bcad70
        public Dictionary<string, List<int>> BoxRewardsIds => _boxRewardIds;

        // PORTED_RVA: 0x5bca948
        public ShopInboxCumulativeBoxItem(IDictionary<string, object> initNode, ShopInboxItemGroupDescription groupDescription, ShopInboxItemDescription description)
            : base(initNode, groupDescription, description)
        {
            FillDictionary(initNode.TryGetNode("box_rewards"), _boxRewardIds);
        }

        // PORTED_RVA: 0x5bcad78
        public override void Init(IEntity player, long uid)
        {
            base.Init(player, uid);
            player.Get<ShopCumulativeBoxes>("shop_cumulative_boxes")[_description.StackId].TransferRewards(out _boxRewardIds);
        }

        // PORTED_RVA: 0x5bcaea0
        public override bool Check(IEntity player)
        {
            return base.Check(player) && ((Player)player).ServerCommandModel.IsEmpty;
        }

        // PORTED_RVA: 0x5bcb0bc
        public override void Update(IEntity player)
        {
        }

        // PORTED_RVA: 0x5bcb0c0
        public override void Take(IEntity player)
        {
            Player p = (Player)player;
            ShopCumulativeBox.ShopCumulativeBox box = p.Get<ShopCumulativeBoxes>("shop_cumulative_boxes")[_description.StackId];
            int coinsAmount = 0;
            foreach (KeyValuePair<string, List<int>> pair in _boxRewardIds)
            {
                CoinsStageDescription stageDescr = box.Description.GetCoinsStageDescription(pair.Key);
                if (stageDescr != null)
                {
                    coinsAmount += stageDescr.Amount;
                }
            }
            if (coinsAmount <= 0)
            {
                AwardBoxRewards(p);
                return;
            }
            if (p.ServerCommandModel.IsEmpty)
            {
                p.ServerCommandModel.AddAction(new GetCoinsFromCumulativeBoxCommand(p, coinsAmount, _description.Id));
            }
        }

        // PORTED_RVA: 0x5bcb444
        public void AwardBoxRewards(Player player)
        {
            CallTaken();
            ShopCumulativeBox.ShopCumulativeBox box = player.Get<ShopCumulativeBoxes>("shop_cumulative_boxes")[_description.StackId];
            foreach (KeyValuePair<string, List<int>> pair in _boxRewardIds)
            {
                if (pair.Value.Count > 0)
                {
                    for (int i = 0; i < pair.Value.Count; i++)
                    {
                        IReward reward = box.Description.RewardStages[pair.Key].RewardsGenerator.Rewards[pair.Value[i]];
                        reward.Award(player);
                    }
                }
            }
            base.Take(player);
        }

        // PORTED_RVA: 0x5bcb7fc
        private void CallTaken()
        {
            OnTaken?.Invoke();
        }

        // PORTED_RVA: 0x5bcb8d0
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("id", _description.Id);
            writer.NextValue();
            writer.WriteKeyValue("uid", Uid);
            writer.NextValue();
            writer.WriteKeyValue("count", _privateCount);
            writer.NextValue();
            writer.WriteKeyValue("start_ts", _startTs);
            writer.NextValue();
            writer.WriteKey("box_rewards");
            writer.WriteDictionaryStart();
            bool hasPrev = false;
            foreach (KeyValuePair<string, List<int>> pair in _boxRewardIds)
            {
                if (hasPrev)
                {
                    writer.NextValue();
                }
                hasPrev = true;
                SerializeList(pair.Key, pair.Value, writer);
            }
            writer.WriteDictionaryEnd();
            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x5bcc020
        private static void SerializeList(string key, List<int> values, ISerializeWriter writer)
        {
            writer.WriteKey(key);
            writer.WriteArrayStart();
            bool hasPrev = false;
            foreach (int value in values)
            {
                if (hasPrev)
                {
                    writer.NextValue();
                }
                hasPrev = true;
                writer.WriteValue(value);
            }
            writer.WriteArrayEnd();
        }

        // PORTED_RVA: 0x5bcaa24
        private static void FillDictionary(IDictionary<string, object> source, IDictionary<string, List<int>> target)
        {
            foreach (KeyValuePair<string, object> pair in source)
            {
                target.Add(pair.Key, source.GetIntList(pair.Key));
            }
        }
    }
}
