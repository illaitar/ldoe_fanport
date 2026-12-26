// PORTED_CLASS: Assets.Core.Models.Resources.ConsumableResource
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Model;
using Assets.Core.Models.Resources.Description;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Users;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.Resources
{
    public class ConsumableResource : Resource<ConsumableResourceDescription>, IMaximizedResource, IResource, IIdentified, ITyped, IModel, ISerializableObject
    {
        private double _ts;
        private readonly DoublePrivate _amountValue;
        private double _startTs;
        private bool _isRunning;

        // PORTED_RVA: 0x5c13228
        public override bool IsDefault => false;

        // PORTED_RVA: 0x5c13230
        public float Maximum => Description.Maximum;

        // PORTED_RVA: 0x5c1327c
        private static double TsNow => GameManager.Instance.TsNow.Now;

        // PORTED_RVA: 0x5c13354
        private static Player Player => GameManager.Instance.Player;

        public bool IsRunning
        {
            // PORTED_RVA: 0x5c134e8
            get => _isRunning;
            // PORTED_RVA: 0x5c134f0
            set
            {
                if (value)
                {
                    _startTs = TsNow;
                }
                _isRunning = value;
            }
        }

        // PORTED_RVA: 0x5c133b8
        public ConsumableResource(string id, ConsumableResourceDescription description, IDictionary<string, object> initNode, IEntity entity)
            : base(id, description, initNode, entity)
        {
            _ts = initNode.GetDouble("ts", 0.0);
            _amountValue = new DoublePrivate(initNode.GetInt("amount", 0));
            _isRunning = false;
            _startTs = TsNow;
        }

        // PORTED_RVA: 0x5c13520
        protected override void InnerSetAmount(double value)
        {
            _startTs = TsNow;
            double oldValue = _amountValue.GetValue();
            double newValue = Math.Max(0.0, Math.Min(value, Description.Maximum));
            _amountValue.SetValue(newValue);
            if (Math.Abs(oldValue - newValue) > float.Epsilon)
            {
                CallAmountChanged(oldValue, newValue);
            }
        }

        // PORTED_RVA: 0x5c13630
        public override double GetAmount()
        {
            if (_isRunning)
            {
                Update(TsNow);
            }
            return _amountValue.GetValue();
        }

        // PORTED_RVA: 0x5c13858
        protected override bool OnSerialize(ISerializeWriter writer)
        {
            writer.WriteKeyValue("amount", _amountValue);
            writer.NextValue();
            writer.WriteKeyValue("ts", _ts);
            return true;
        }

        // PORTED_RVA: 0x5c13664
        public void Update(double tsNow)
        {
            if (!_isRunning)
            {
                return;
            }

            _ts += tsNow - _startTs;
            double period = Description.Period.Generate(Player);
            double step = Description.Step.Generate(Player);
            int count = (int)(_ts / period);
            _ts -= period * count;
            SetAmount(_amountValue.GetValue() + step * count);
        }
    }
}
