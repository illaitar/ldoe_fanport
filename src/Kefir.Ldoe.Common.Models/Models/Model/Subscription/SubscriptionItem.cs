// PORTED_CLASS: Models.Model.Subscription.SubscriptionItem
using System;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Models.Model.GlobalTimers;
using Models.Model.HybridStorageModel;
using Models.Model.Subscriptions;

namespace Models.Model.Subscription
{
    public sealed class SubscriptionItem : HybridStorageModel.HybridStorageModel, ISubscriptionItem, IHybridStorageModel, IProperty, IIdentified
    {
        private readonly IGlobalTimer _globalTimer;
        private readonly IntProperty _currentLevel = new IntProperty("current_level", 0);
        private readonly LongProperty _lastChanceTs = new LongProperty("last_chance_ts", 0L);
        private readonly LongProperty _expireTs = new LongProperty("expire_ts", 0L);
        private readonly LongProperty _lastGetRewardTs = new LongProperty("last_get_reward", 0L);
        private readonly IntProperty _buyCount = new IntProperty("buy_count", 0);

        public event UpdatedHandler<long> ClaimRewardsTsUpdated
        {
            // PORTED_RVA: 0x8b39c24
            add => _lastGetRewardTs.Updated += value;
            // PORTED_RVA: 0x8b39c7c
            remove => _lastGetRewardTs.Updated -= value;
        }

        public event UpdatedHandler<long> ExpireTsUpdated
        {
            // PORTED_RVA: 0x8b39cd4
            add => _expireTs.Updated += value;
            // PORTED_RVA: 0x8b39d2c
            remove => _expireTs.Updated -= value;
        }

        public event UpdatedHandler<long> LastChanceTsUpdated
        {
            // PORTED_RVA: 0x8b39d84
            add => _lastChanceTs.Updated += value;
            // PORTED_RVA: 0x8b39ddc
            remove => _lastChanceTs.Updated -= value;
        }

        // PORTED_RVA: 0x8b39e34
        public ISubscriptionDescription Description { get; }

        // PORTED_RVA: 0x8b39e3c
        public long ExpireTs => _expireTs.Value;

        // PORTED_RVA: 0x8b39e84
        public long LastChanceTs => _lastChanceTs.Value;

        // PORTED_RVA: 0x8b39ecc
        public long LastGetRewardTs => _lastGetRewardTs.Value;

        // PORTED_RVA: 0x8b39f14
        public bool IsRewardClaimed
        {
            get
            {
                if (Description.PeriodRewards.Count == 0)
                {
                    return true;
                }
                return !_globalTimer.GetCompletionInfo(TimeSpan.FromMilliseconds(_lastGetRewardTs.Value)).Item1;
            }
        }

        // PORTED_RVA: 0x8b3a10c
        public int CurrentLevel => _currentLevel.Value;

        // PORTED_RVA: 0x8b3a154
        public SubscriptionItem(ISubscriptionDescription description, IEntity entity)
            : base(description.Id, entity)
        {
            Description = description;
            _globalTimer = entity.Context.References
                .Get<IGlobalTimerDescription>("global_timers")[Description.GlobalTimerId]
                .GetOrCreateTimer(entity.Context.Timers);
            _data.AddProperty(_currentLevel);
            _data.AddProperty(_lastChanceTs);
            _data.AddProperty(_expireTs);
            _data.AddProperty(_lastGetRewardTs);
            _data.AddProperty(_buyCount);
        }

        // PORTED_RVA: 0x8b3a8e8
        public bool IsActive()
        {
            long timeLeft = Math.Max(_expireTs.Value - _entity.Context.Timers.Now, 0L);
            bool canProlong = timeLeft < Description.LimitToProlongationByTimeLeft;
            bool withinBuyLimit = !Description.IsLimited || _buyCount.Value < Description.LimitToBuy;
            return Description.IsActive && canProlong && withinBuyLimit;
        }
    }
}
