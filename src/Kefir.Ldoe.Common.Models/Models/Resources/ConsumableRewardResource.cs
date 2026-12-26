// PORTED_CLASS: Models.Resources.ConsumableRewardResource
using System;
using Framework.Legacy.Core.Described;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;
using Framework.Legacy.Ecs.Random;
using Framework.Legacy.Ecs.Resource;
using Models.Randoms;

namespace Models.Resources
{
    public class ConsumableRewardResource : Resource<IConsumableRewardResourceDescription>, IResource, IDescribedModel<IResourceDescription>, IModel, IProperty, IIdentified, IDescribed<IResourceDescription>
    {
        private readonly IntProperty _totalRewardAmount = new IntProperty("total_reward", 0);
        private readonly IntProperty _availableRewardAmount = new IntProperty("available_reward", 0);
        private readonly LongProperty _tsProperty = new LongProperty("ts", 0L);
        private readonly LongProperty _consumed = new LongProperty("consumed", 0L);
        private readonly HistoricalRandom _random;

        // PORTED_RVA: 0x8af3ef8
        public long Ts => _tsProperty.Value;

        public override long Amount
        {
            // PORTED_RVA: 0x8af4a24
            get => _amount.Value;
            // PORTED_RVA: 0x8af4a6c
            set
            {
                long oldAmount = _amount.Value;
                _amount.Value = value;
                CallAmountChanged(oldAmount, value);
            }
        }

        // PORTED_RVA: 0x8adbf14
        public ConsumableRewardResource(string id, IEntity entity, IConsumableRewardResourceDescription description)
            : base(id, entity, description)
        {
            _data.AddProperty(_totalRewardAmount);
            _data.AddProperty(_availableRewardAmount);
            _data.AddProperty(_tsProperty);
            _data.AddProperty(_consumed);
            IRandomDescription randomDescription = entity.Context.References.Get<IRandomDescription>("randoms")[description.RandomId];
            _random = _data.AddProperty(new HistoricalRandom("random", entity, randomDescription));
        }

        // PORTED_RVA: 0x8af4120
        private (bool, int) GetTotalRewardAmount()
        {
            long now = _entity.Context.Timers.Now;
            if (now - _tsProperty.Value < _description.Period)
            {
                return (false, _totalRewardAmount.Value);
            }
            return (true, GenerateTotalRewardAmount());
        }

        // PORTED_RVA: 0x8af43c4
        private int GenerateTotalRewardAmount()
        {
            int min = _description.TotalRewardRange[0];
            int max = _description.TotalRewardRange[1];
            return (int)(_random.Next * (max - min)) + min;
        }

        // PORTED_RVA: 0x8af463c
        public (long, long) GetResourceState()
        {
            uint seedIncrement = _random.SeedIncrement;
            var (_, totalAmount) = GetTotalRewardAmount();
            int availableRewardAmount = GetAvailableRewardAmount(totalAmount);
            if (seedIncrement != _random.SeedIncrement)
            {
                _random.SetIncrement(seedIncrement);
            }
            return (totalAmount, availableRewardAmount);
        }

        // PORTED_RVA: 0x8af4748
        private int GetAvailableRewardAmount(int totalAmount)
        {
            int min = Math.Min(_description.OnceRewardRange[0], totalAmount);
            int max = Math.Min(_description.OnceRewardRange[1], totalAmount);
            return (int)(_random.Next * (max - min)) + min;
        }
    }
}
