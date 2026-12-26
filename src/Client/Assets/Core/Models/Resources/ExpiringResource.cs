// PORTED_CLASS: Assets.Core.Models.Resources.ExpiringResource
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources.Description;
using Assets.Core.Models.TsNow;
using Extensions;

namespace Assets.Core.Models.Resources
{
    public sealed class ExpiringResource : Resource<ExpiringResourceDescription>
    {
        private readonly DoublePrivate _amountValue;
        private long _ts;

        // PORTED_RVA: 0x5c14200
        public override bool IsDefault => false;

        // PORTED_RVA: 0x5c14208
        public long Begin => (long)Description.TimeSpan.GetBeginTs(GameManager.Instance.EntityContext).TotalSeconds;

        // PORTED_RVA: 0x5c14360
        public long Period => (long)Description.TimeSpan.GetPeriod(GameManager.Instance.EntityContext).TotalSeconds;

        // PORTED_RVA: 0x5c144bc
        private static long TsNow => (long)GameManager.Instance.TsNow.Now;

        // PORTED_RVA: 0x5c145b0
        public ExpiringResource(string id, ExpiringResourceDescription description, IDictionary<string, object> initNode, IEntity entity)
            : base(id, description, initNode, entity)
        {
            _amountValue = new DoublePrivate(initNode.GetDouble("amount", 0.0));
            _ts = initNode.GetLong("ts", 0L);
        }

        // PORTED_RVA: 0x5c146d8
        protected override void InnerSetAmount(double value)
        {
            double oldValue = _amountValue.GetValue();
            _amountValue.SetValue(value);
            _ts = TsNow;
            CallAmountChanged(oldValue, _amountValue.GetValue());
        }

        // PORTED_RVA: 0x5c1477c
        public override double GetAmount()
        {
            Update();
            return _amountValue.GetValue();
        }

        // PORTED_RVA: 0x5c147a0
        private void Update()
        {
            long begin = Begin;
            long period = Period;
            long now = TsNow;
            if ((now - begin) / period != (_ts - begin) / period)
            {
                SetAmount(0.0);
            }
        }

        // PORTED_RVA: 0x5c14830
        public TimeSpan GetRemainingTime(ITsNow now)
        {
            long begin = Begin;
            long period = Period;
            long nowTs = (long)now.Now;
            long elapsed = Math.Max(nowTs - begin, 0L);
            return TimeSpan.FromSeconds(begin - nowTs + period + period * (elapsed / period));
        }

        // PORTED_RVA: 0x5c14988
        protected override bool OnSerialize(ISerializeWriter writer)
        {
            writer.WriteKeyValue("amount", _amountValue);
            writer.NextValue();
            writer.WriteKeyValue("ts", _ts);
            return true;
        }
    }
}
