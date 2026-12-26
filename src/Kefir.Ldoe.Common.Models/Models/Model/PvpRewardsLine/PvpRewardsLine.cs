// PORTED_CLASS: Models.Model.PvpRewardsLine.PvpRewardsLine
using System;
using Framework.Legacy.Core.Described;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;

namespace Models.Model.PvpRewardsLine
{
    public class PvpRewardsLine : DescribedModel<IPvpRewardsLineDescription>, IPvpRewardsLine, IDescribedModel<IPvpRewardsLineDescription>, IModel, IProperty, IIdentified, IDescribed<IPvpRewardsLineDescription>
    {
        private readonly IntProperty _points = new IntProperty("points", 0);
        private readonly IntProperty _receivedRewards = new IntProperty("rewards", 0);

        // PORTED_RVA: 0x8b6fc10
        // PORTED_RVA: 0x8b6fcc0
        public event Action<IPvpRewardsLine, int, int> PointsChanged;

        // PORTED_RVA: 0x8b6fd70
        // PORTED_RVA: 0x8b6fe20
        public event Action<IPvpRewardsLine, int, int> ReceivedRewardsChanged;

        // PORTED_RVA: 0x8b701cc
        public int Points => _points.Value;

        // PORTED_RVA: 0x8b70214
        public int ReceivedRewards => _receivedRewards.Value;

        // PORTED_RVA: 0x8b7025c
        public bool HasRewards => _receivedRewards.Value < _description.GetLevel(_points.Value) + 1;

        // PORTED_RVA: 0x8b6fed0
        public PvpRewardsLine(string id, IEntity entity, IPvpRewardsLineDescription description)
            : base(id, entity, description)
        {
            _data.AddProperty(_points);
            _data.AddProperty(_receivedRewards);
            _points.Updated += OnPointsUpdated;
            _receivedRewards.Updated += OnReceivedRewardsUpdated;
        }

        // PORTED_RVA: 0x8b7011c
        private void OnPointsUpdated(int oldValue, int newValue)
        {
            CallPointsChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x8b70174
        private void OnReceivedRewardsUpdated(int oldValue, int newValue)
        {
            CallReceivedRewardsChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x8b70148
        private void CallPointsChanged(int oldValue, int newValue)
        {
            PointsChanged?.Invoke(this, oldValue, newValue);
        }

        // PORTED_RVA: 0x8b701a0
        private void CallReceivedRewardsChanged(int oldValue, int newValue)
        {
            ReceivedRewardsChanged?.Invoke(this, oldValue, newValue);
        }
    }
}
