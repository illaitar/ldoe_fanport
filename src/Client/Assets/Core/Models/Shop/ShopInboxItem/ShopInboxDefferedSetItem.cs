// PORTED_CLASS: Assets.Core.Models.Shop.ShopInboxItem.ShopInboxDefferedSetItem
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Shop.ShopDefferedSet;
using Assets.Core.Models.Users;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.Shop.ShopInboxItem
{
    public class ShopInboxDefferedSetItem : ShopInboxGachaItem
    {
        private IntPrivate _gottenCoinsCountRewards;

        // PORTED_RVA: 0x5bcc4bc
        // PORTED_RVA: 0x5bcc558
        public event OnTaken OnTaken;

        public bool IsFirstRewardAwarded
        {
            // PORTED_RVA: 0x5bcc5f4
            get;
            // PORTED_RVA: 0x5bcc5fc
            private set;
        }

        // PORTED_RVA: 0x5bcc604
        public ShopInboxDefferedSetItem(IDictionary<string, object> initNode, ShopInboxItemGroupDescription groupDescription, ShopInboxItemDescription description)
            : base(initNode, groupDescription, description)
        {
            IsFirstRewardAwarded = initNode.GetBool("is_first_reward_awarded", false);
            _gottenCoinsCountRewards = new IntPrivate(initNode.GetInt("gotten_coins_count_rewards", 0));
        }

        // PORTED_RVA: 0x5bcc700
        public override void Init(IEntity player, long uid)
        {
            base.Init(player, uid);
            _gottenCoinsCountRewards = new IntPrivate(0);
        }

        // PORTED_RVA: 0x5bcc774
        public override bool Check(IEntity player)
        {
            Player p = (Player)player;
            double nowTs = p.GetNowTs();
            if (IsFirstRewardAwarded && RestTimeToNearestTs(p.References, nowTs) != 0)
            {
                return false;
            }
            return base.Check(player);
        }

        // PORTED_RVA: 0x5bcc998
        public override void Take(IEntity player)
        {
            Player p = (Player)player;
            ShopDefferedSetDescription descr = p.References.ShopDefferedSetDescriptions[_description.StackId];
            double nowTs = p.GetNowTs();
            List<int> readyCoins = new List<int>();
            List<IReward> readyRewards = new List<IReward>();
            if (descr.IsRepeatableRewardSingle)
            {
                readyRewards = GetReadyRewardsCount(descr, nowTs);
            }
            else
            {
                readyCoins = GetReadyCoinsCount(descr, nowTs);
            }
            int gotRewardsCount = descr.IsRepeatableRewardSingle ? readyRewards.Count : readyCoins.Count;
            if (!IsFirstRewardAwarded)
            {
                AddFirstReward(descr, readyCoins, readyRewards);
            }
            int coinsSum = 0;
            foreach (int coin in readyCoins)
            {
                coinsSum += coin;
            }
            if (coinsSum > 0)
            {
                if (p.ServerCommandModel.IsEmpty)
                {
                    p.ServerCommandModel.AddAction(new GetCoinsFromDeferredSetCommand(p, descr.SyncResource, coinsSum, Uid, gotRewardsCount, _description.StackId));
                }
                return;
            }
            if (readyRewards.Count > 0)
            {
                AwardRewards(p, gotRewardsCount, nowTs);
                return;
            }
            if (nowTs > _startTs.GetValue() + descr.LifeTime)
            {
                List<IRewardResult> results = new List<IRewardResult>();
                string term = descr.LastRewardClaimedTermLabel.GetLabel(p, p.Context.Arguments);
                OnTaken?.Invoke(results, descr.FinishReward, term);
                descr.FinishReward.Award(p);
                base.Take(p);
            }
        }

        // PORTED_RVA: 0x5bcd37c
        private static void AddFirstReward(ShopDefferedSetDescription defferedSetDescription, List<int> coinsCountList, List<IReward> rewardsCountList)
        {
            if (defferedSetDescription.IsFirstRewardSingle)
            {
                rewardsCountList.Insert(0, defferedSetDescription.FirstReward);
            }
            else
            {
                coinsCountList.Insert(0, defferedSetDescription.FirstSyncResourceValue);
            }
            if (defferedSetDescription.IsRepeatableRewardSingle)
            {
                rewardsCountList.Add(defferedSetDescription.RepeatableFirstReward);
            }
            else
            {
                coinsCountList.Add(defferedSetDescription.RepeatableFirstSyncResourceValue);
            }
        }

        // PORTED_RVA: 0x5bcdfec
        public override void Update(IEntity player)
        {
        }

        // PORTED_RVA: 0x5bcd524
        public void AwardRewards(Player player, int gotRewardsCount, double lastTakeTs)
        {
            List<IRewardResult> rewardResults = new List<IRewardResult>();
            ShopDefferedSetDescription descr = player.References.ShopDefferedSetDescriptions[_description.StackId];
            double nowTs = player.GetNowTs();
            List<int> readyCoins = new List<int>();
            List<IReward> readyRewards = new List<IReward>();
            if (descr.IsRepeatableRewardSingle)
            {
                readyRewards = GetReadyRewardsCount(descr, lastTakeTs);
            }
            else
            {
                readyCoins = GetReadyCoinsCount(descr, lastTakeTs);
            }
            if (!IsFirstRewardAwarded)
            {
                AddFirstReward(descr, readyCoins, readyRewards);
            }
            if (descr.IsFirstRewardSingle)
            {
                foreach (IReward reward in readyRewards)
                {
                    rewardResults.Add(reward.Award(player, player.Context.Arguments));
                }
                foreach (int coin in readyCoins)
                {
                    rewardResults.Add(new SyncResourceRewardResult("sync_resource", descr.SyncResource, coin));
                }
            }
            else
            {
                foreach (int coin in readyCoins)
                {
                    rewardResults.Add(new SyncResourceRewardResult("sync_resource", descr.SyncResource, coin));
                }
                foreach (IReward reward in readyRewards)
                {
                    rewardResults.Add(reward.Award(player, player.Context.Arguments));
                }
            }
            if (!IsFirstRewardAwarded)
            {
                IsFirstRewardAwarded = true;
            }
            _gottenCoinsCountRewards.SetValue(_gottenCoinsCountRewards.GetValue() + gotRewardsCount);
            double endTs = _startTs.GetValue() + descr.LifeTime;
            string term;
            if (nowTs <= endTs || rewardResults.Count != 0)
            {
                term = descr.RewardsClaimedTermLabel.GetLabel(player, player.Context.Arguments);
            }
            else
            {
                term = descr.LastRewardClaimedTermLabel.GetLabel(player, player.Context.Arguments);
            }
            IReward finishReward = nowTs <= endTs ? null : descr.FinishReward;
            OnTaken?.Invoke(rewardResults, finishReward, term);
            if (endTs < nowTs)
            {
                descr.FinishReward.Award(player);
                base.Take(player);
            }
        }

        // PORTED_RVA: 0x5bcdfd0
        private void CallTaken(List<IRewardResult> rewardResults, IReward finishReward, string rewardsClaimedTerm)
        {
            OnTaken?.Invoke(rewardResults, finishReward, rewardsClaimedTerm);
        }

        // PORTED_RVA: 0x5bcc85c
        public int RestTimeToNearestTs(References references, double tsNow)
        {
            if (!IsFirstRewardAwarded)
            {
                return 0;
            }
            ShopDefferedSetDescription descr = references.ShopDefferedSetDescriptions[_description.StackId];
            int gotten = _gottenCoinsCountRewards.GetValue();
            double startTs = _startTs.GetValue();
            double endTs = startTs + descr.LifeTime;
            double clampedTs = tsNow;
            if (endTs <= tsNow)
            {
                clampedTs = endTs;
            }
            int period = descr.IsRepeatableRewardSingle ? descr.RepeatableRewards.Period : descr.RepeatableSyncResourceValue.Period;
            int elapsed = (int)(clampedTs - startTs);
            int totalPeriods = period != 0 ? elapsed / period : 0;
            if (gotten < totalPeriods)
            {
                return 0;
            }
            if (totalPeriods == gotten)
            {
                return period + (totalPeriods * period - elapsed);
            }
            return (tsNow < endTs || totalPeriods + 1 != gotten) ? -1 : 0;
        }

        // PORTED_RVA: 0x5bcd1b8
        private List<IReward> GetReadyRewardsCount(ShopDefferedSetDescription defferedSetDescription, double tsNow)
        {
            double startTs = _startTs.GetValue();
            double clampedTs = Math.Min(tsNow, startTs + defferedSetDescription.LifeTime);
            int period = defferedSetDescription.RepeatableRewards.Period;
            int elapsed = (int)(clampedTs - _startTs.GetValue());
            int count = (period != 0 ? elapsed / period : 0) - _gottenCoinsCountRewards.GetValue();
            List<IReward> result = new List<IReward>();
            for (int i = 0; i < count; i++)
            {
                result.Add(defferedSetDescription.RepeatableRewards.Reward);
            }
            return result;
        }

        // PORTED_RVA: 0x5bccff8
        public List<int> GetReadyCoinsCount(ShopDefferedSetDescription defferedSetDescription, double tsNow)
        {
            double startTs = _startTs.GetValue();
            double clampedTs = Math.Min(tsNow, startTs + defferedSetDescription.LifeTime);
            int period = defferedSetDescription.RepeatableSyncResourceValue.Period;
            int elapsed = (int)(clampedTs - _startTs.GetValue());
            int count = (period != 0 ? elapsed / period : 0) - _gottenCoinsCountRewards.GetValue();
            List<int> result = new List<int>();
            for (int i = 0; i < count; i++)
            {
                result.Add(defferedSetDescription.RepeatableSyncResourceValue.Amount);
            }
            return result;
        }

        // PORTED_RVA: 0x5bcdff0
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
            writer.WriteKeyValue("is_first_reward_awarded", IsFirstRewardAwarded);
            writer.NextValue();
            writer.WriteKeyValue("gotten_coins_count_rewards", _gottenCoinsCountRewards);
            writer.WriteDictionaryEnd();
        }
    }
}
