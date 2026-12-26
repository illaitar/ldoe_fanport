// PORTED_CLASS: Assets.Core.Models.Users.LocalTimers.FixedLocalTimer
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.Users.LocalTimers
{
    public sealed class FixedLocalTimer : IFixedLocalTimer, ILocalTimer, ITyped, IPlayerStorageItem, IIdentified, IModel, ISerializableObject
    {
        private readonly EntityContext _context;
        private readonly ITimer _timer;
        private double _endTs;

        // PORTED_RVA: 0x6084654
        public event Action<IPlayerStorageItem> Changed = delegate { };

        // PORTED_RVA: 0x60847b4
        public event Action<ILocalTimer> Completed = delegate { };

        // PORTED_RVA: 0x6084914
        public string Id { get; }

        // PORTED_RVA: 0x608491c
        public bool IsSerializable => true;

        // PORTED_RVA: 0x6084924
        public string Type => "fixed";

        // PORTED_RVA: 0x6084964
        public bool IsCompleted => _timer.IsCompleted;

        // PORTED_RVA: 0x6084a04
        public bool Autorelease { get; }

        // PORTED_RVA: 0x6084a0c
        public TimeSpan RemainingTime => _timer.RemainingTime;

        // PORTED_RVA: 0x6084ab0
        public double EndTs => _endTs;

        // PORTED_RVA: 0x6084ab8
        public FixedLocalTimer(string id, EntityContext context, IDictionary<string, object> initNode)
        {
            Id = id;
            _context = context;
            _endTs = initNode.GetDouble("end_ts", 0.0);
            Autorelease = initNode.GetBool("autorelease", false);
            double duration = Math.Max(_endTs - _context.TsNow.Now, 0.0);
            _timer = _context.ModelView.Timers.BuildTimer(duration, OnTimerCompleted, false);
        }

        // PORTED_RVA: 0x6084e88
        public void Reset(double duration)
        {
            _endTs = _context.TsNow.Now + duration;
            _timer.Reset(duration);
            CallChanged();
        }

        // PORTED_RVA: 0x6084fdc
        private void CallChanged()
        {
            Changed(this);
        }

        // PORTED_RVA: 0x6085000
        private void OnTimerCompleted(ITimer _)
        {
            Completed(this);
        }

        // PORTED_RVA: 0x6085024
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("type", "fixed");
            writer.NextValue();
            writer.WriteKeyValue("end_ts", _endTs);
            writer.NextValue();
            writer.WriteKeyValue("autorelease", Autorelease);
            writer.WriteDictionaryEnd();
        }
    }
}
