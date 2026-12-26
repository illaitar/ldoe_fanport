// PORTED_CLASS: Models.Model.BattlePass.BattlePass
using System;
using Framework.Legacy.Core.Described;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;

namespace Models.Model.BattlePass
{
    public class BattlePass : DescribedModel<IBattlePassDescription>, IBattlePass, IDescribedModel<IBattlePassDescription>, IModel, IProperty, IIdentified, IDescribed<IBattlePassDescription>
    {
        private readonly LongProperty _startTs = new LongProperty("ts", 0L);
        private readonly IntProperty _points = new IntProperty("points", 0);
        private readonly BoolProperty _isPremiumActive = new BoolProperty("premium", false);
        private readonly IntProperty _receivedRewards = new IntProperty("rewards", 0);
        private readonly IntProperty _receivedPremiumRewards = new IntProperty("premium_rewards", 0);

        // PORTED_RVA: 0x8c0015c
        // PORTED_RVA: 0x8c0020c
        public event Action<IBattlePass, long, long> StartTsChanged;

        // PORTED_RVA: 0x8c002bc
        // PORTED_RVA: 0x8c00358
        public event BattlePassPointsEventHandler PointsChanged;

        // PORTED_RVA: 0x8c003f4
        // PORTED_RVA: 0x8c00490
        public event BattlePassPremiumEventHandler IsPremiumActiveChanged;

        // PORTED_RVA: 0x8c0052c
        // PORTED_RVA: 0x8c005c8
        public event BattlePassRewardsEventHandler ReceivedRewardsChanged;

        // PORTED_RVA: 0x8c00664
        // PORTED_RVA: 0x8c00700
        public event BattlePassRewardsEventHandler ReceivedPremiumRewardsChanged;

        // PORTED_RVA: 0x8c00e18
        public long StartTs => _startTs.Value;

        // PORTED_RVA: 0x8c00e60
        public int Points => _points.Value;

        // PORTED_RVA: 0x8c00ea8
        public bool IsPremiumActive => _isPremiumActive.Value;

        // PORTED_RVA: 0x8c00ef0
        public int ReceivedRewards => _receivedRewards.Value;

        // PORTED_RVA: 0x8c00f38
        public int ReceivedPremiumRewards => _receivedPremiumRewards.Value;

        // PORTED_RVA: 0x8c00f80
        public int CurrentLevel => Description.GetLevel(Points);

        // PORTED_RVA: 0x8c01034
        public int MaxLevel => Description.GetMaxLevelIndex();

        // PORTED_RVA: 0x8c0079c
        public BattlePass(string id, IEntity entity, IBattlePassDescription description)
            : base(id, entity, description)
        {
            _data.AddProperty(_startTs);
            _data.AddProperty(_points);
            _data.AddProperty(_isPremiumActive);
            _data.AddProperty(_receivedRewards);
            _data.AddProperty(_receivedPremiumRewards);
            _startTs.Updated += OnStartTsUpdated;
            _points.Updated += OnPointsUpdated;
            _isPremiumActive.Updated += OnIsPremiumActiveUpdated;
            _receivedRewards.Updated += OnReceivedRewardsUpdated;
            _receivedPremiumRewards.Updated += OnReceivedPremiumRewardsUpdated;
        }

        // PORTED_RVA: 0x8c00cd0
        private void OnStartTsUpdated(long oldValue, long newValue)
        {
            CallStartTsChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x8c00d28
        private void OnPointsUpdated(int oldValue, int newValue)
        {
            CallPointsChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x8c00d60
        private void OnIsPremiumActiveUpdated(bool oldValue, bool newValue)
        {
            CallIsPremiumActiveChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x8c00da8
        private void OnReceivedRewardsUpdated(int oldValue, int newValue)
        {
            CallReceivedRewardsChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x8c00de0
        private void OnReceivedPremiumRewardsUpdated(int oldValue, int newValue)
        {
            CallReceivedPremiumRewardsChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x8c00cfc
        private void CallStartTsChanged(long oldValue, long newValue)
        {
            StartTsChanged?.Invoke(this, oldValue, newValue);
        }

        // PORTED_RVA: 0x8c00d44
        private void CallPointsChanged(int oldValue, int newValue)
        {
            PointsChanged?.Invoke(oldValue, newValue);
        }

        // PORTED_RVA: 0x8c00d84
        private void CallIsPremiumActiveChanged(bool oldValue, bool newValue)
        {
            IsPremiumActiveChanged?.Invoke(oldValue, newValue);
        }

        // PORTED_RVA: 0x8c00dc4
        private void CallReceivedRewardsChanged(int oldValue, int newValue)
        {
            ReceivedRewardsChanged?.Invoke(oldValue, newValue);
        }

        // PORTED_RVA: 0x8c00dfc
        private void CallReceivedPremiumRewardsChanged(int oldValue, int newValue)
        {
            ReceivedPremiumRewardsChanged?.Invoke(oldValue, newValue);
        }
    }
}
