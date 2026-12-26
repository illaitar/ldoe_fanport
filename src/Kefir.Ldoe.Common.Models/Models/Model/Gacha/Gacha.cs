// PORTED_CLASS: Models.Model.Gacha.Gacha
using System.Collections.Generic;
using Framework.Legacy.Core.Described;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;

namespace Models.Model.Gacha
{
    public class Gacha : DescribedModel<IGachaDescription>, IGacha, IDescribedModel<IGachaDescription>, IModel, IProperty, IIdentified, IDescribed<IGachaDescription>
    {
        private GachaChangedHandler GachaChanged;
        private readonly IntProperty _amount = new IntProperty("amount", 0);
        private readonly LongProperty _expiringTs = new LongProperty("ts", 0L);
        private readonly ByteProperty _gotRewardsIndexes = new ByteProperty("got_rewards_indexes", 0);
        private readonly FloatProperty _opensCount = new FloatProperty("addition_probability", 0f);
        private readonly IntProperty _overallOpensCount = new IntProperty("overall_opens_count", 0);
        private readonly IList<int> _availableRewardsIndexes = new List<int>();
        private int _availableRewardsCount;

        // PORTED_RVA: 0x8bb6d4c
        // PORTED_RVA: 0x8bb6de8
        public event GachaAmountHandler AmountChanged;

        // PORTED_RVA: 0x8bb6e84
        // PORTED_RVA: 0x8bb6f20
        public event GachaExpiringTsHandler ExpiringTsChanged;

        // PORTED_RVA: 0x8bb6fbc
        // PORTED_RVA: 0x8bb7058
        public event GachaGottenRewardsHandler GottenRewardsChanged;

        // PORTED_RVA: 0x8bb70f4
        public int Amount => _amount.Value;

        // PORTED_RVA: 0x8bb713c
        public long ExpiringTs => _expiringTs.Value;

        // PORTED_RVA: 0x8bb7184
        public float OpensCount => _opensCount.Value;

        // PORTED_RVA: 0x8bb71cc
        public int OverallOpensCount => _overallOpensCount.Value;

        // PORTED_RVA: 0x8bb7214
        public Gacha(string id, IEntity entity, IGachaDescription description)
            : base(id, entity, description)
        {
            _data.AddProperty(_amount);
            _data.AddProperty(_expiringTs);
            _data.AddProperty(_gotRewardsIndexes);
            _data.AddProperty(_opensCount);
            _data.AddProperty(_overallOpensCount);
            _availableRewardsCount = Description.CommonRewards.Count;
            for (int i = 0; i < Description.CommonRewards.Count; i++)
            {
                _availableRewardsIndexes.Add(i);
            }
            _amount.Updated += OnAmountUpdated;
            _expiringTs.Updated += OnExpiringTsUpdated;
            _gotRewardsIndexes.Updated += OnGotRewardsIndexesUpdated;
        }

        // PORTED_RVA: 0x8bb7978
        private void OnAmountUpdated(int oldValue, int newValue)
        {
            CallAmountChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x8bb7a0c
        private void OnExpiringTsUpdated(long oldValue, long newValue)
        {
            CallExpiringTsChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x8bb7aa0
        private void OnGotRewardsIndexesUpdated(byte oldValue, byte newValue)
        {
            _availableRewardsCount = _availableRewardsIndexes.Count;
            for (int i = 0; i < _availableRewardsCount; i++)
            {
                if (CheckGotReward(_availableRewardsIndexes[i]))
                {
                    RemoveAvailableRewardIndex(i);
                    i--;
                }
            }
            CallGottenRewardsChanged();
        }

        // PORTED_RVA: 0x8bb7c28
        private bool CheckGotReward(int index)
        {
            return ((_gotRewardsIndexes.Value >> index) & 1) != 0;
        }

        // PORTED_RVA: 0x8bb7c7c
        private void RemoveAvailableRewardIndex(int index)
        {
            int last = _availableRewardsIndexes[_availableRewardsCount - 1];
            _availableRewardsIndexes[_availableRewardsCount - 1] = _availableRewardsIndexes[index];
            _availableRewardsIndexes[index] = last;
            _availableRewardsCount--;
        }

        // PORTED_RVA: 0x8bb7eac
        public void Add(int amount, long ts)
        {
            Recount(ts);
            _amount.Value += amount;
            _expiringTs.Value = ts + Description.Lifetime;
            CallGachaChanged();
        }

        // PORTED_RVA: 0x8bb7ff4
        public void Recount(long ts)
        {
            if (ts < _expiringTs.Value)
            {
                return;
            }
            if (_expiringTs.Value == 0L && _amount.Value == 0)
            {
                return;
            }
            _amount.Value = 0;
            _expiringTs.Value = 0L;
        }

        // PORTED_RVA: 0x8bb80d4
        public void SetOpensCount(float amount)
        {
            _opensCount.Value = amount;
        }

        // PORTED_RVA: 0x8bb8134
        public IList<int> GenerateAvailableRewardsIndexes()
        {
            IList<int> result = new List<int>();
            for (int i = 0; i < _availableRewardsCount; i++)
            {
                result.Add(_availableRewardsIndexes[i]);
            }
            return result;
        }

        // PORTED_RVA: 0x8bb797c
        private void CallAmountChanged(int oldValue, int newValue)
        {
            AmountChanged?.Invoke(Id, oldValue, newValue);
        }

        // PORTED_RVA: 0x8bb7a10
        private void CallExpiringTsChanged(long oldValue, long newValue)
        {
            ExpiringTsChanged?.Invoke(Id, oldValue, newValue);
        }

        // PORTED_RVA: 0x8bb7e90
        private void CallGottenRewardsChanged()
        {
            GottenRewardsChanged?.Invoke();
        }

        // PORTED_RVA: 0x8bb80b8
        private void CallGachaChanged()
        {
            GachaChanged?.Invoke();
        }
    }
}
