// PORTED_CLASS: Assets.Core.Models.Users.LocalTimers.ObserverLocalTimer
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Core.Models.Typed;
using Extensions;
using Models.Model.GlobalTimers;

namespace Assets.Core.Models.Users.LocalTimers
{
    public sealed class ObserverLocalTimer : IObserverLocalTimer, ILocalTimer, ITyped, IPlayerStorageItem, IIdentified, IModel, ISerializableObject
    {
        private readonly EntityContext _context;
        private string _globalTimerId;
        private long _lastResetTs;
        private IGlobalTimer _globalTimer;

        // PORTED_RVA: 0x6086e08
        public event Action<IPlayerStorageItem> Changed = delegate { };

        // PORTED_RVA: 0x6086f68
        public event Action<ILocalTimer> Completed = delegate { };

        // PORTED_RVA: 0x60870c8
        public string Id { get; }

        // PORTED_RVA: 0x60870d0
        public bool IsSerializable => true;

        // PORTED_RVA: 0x60870d8
        public string Type => "observer";

        // PORTED_RVA: 0x6087118
        public bool IsCompleted => _globalTimer.GetCompletionInfo(TimeSpan.FromSeconds(_lastResetTs)).Item1;

        // PORTED_RVA: 0x60871fc
        public bool Autorelease { get; }

        // PORTED_RVA: 0x6087204
        public TimeSpan RemainingTime => _globalTimer.GetActivityInfo().Item2;

        // PORTED_RVA: 0x60872b0
        public string GlobalTimerId => _globalTimerId;

        // PORTED_RVA: 0x60872b8
        public ObserverLocalTimer(string id, EntityContext context, IDictionary<string, object> initNode)
        {
            Id = id;
            _context = context;
            _globalTimerId = initNode.GetString("global_timer_id", string.Empty);
            _lastResetTs = initNode.GetLong("last_reset_ts", 0L);
            Autorelease = initNode.GetBool("autorelease", false);
            if (!string.IsNullOrEmpty(_globalTimerId))
            {
                _context.GlobalTimersModelView.GlobalTimers.TryGetValue(_globalTimerId, out _globalTimer);
                _context.GlobalTimersModelView.AddCompletionCallback(_globalTimerId, OnGlobalTimerCompleted);
            }
        }

        // PORTED_RVA: 0x6087674
        public void Reset(string globalTimerId)
        {
            if (_globalTimer != null)
            {
                _context.GlobalTimersModelView.RemoveCompletionCallback(_globalTimer.Id, OnGlobalTimerCompleted);
            }
            _globalTimerId = globalTimerId;
            _globalTimer = _context.GlobalTimersModelView.GlobalTimers[globalTimerId];
            _lastResetTs = (long)_context.TsNow.Now;
            _context.GlobalTimersModelView.AddCompletionCallback(globalTimerId, OnGlobalTimerCompleted);
            CallChanged();
        }

        // PORTED_RVA: 0x6087948
        private void CallChanged()
        {
            Changed(this);
        }

        // PORTED_RVA: 0x608796c
        private void OnGlobalTimerCompleted()
        {
            Completed(this);
        }

        // PORTED_RVA: 0x6087990
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("type", "observer");
            writer.NextValue();
            writer.WriteKeyValue("global_timer_id", _globalTimerId);
            writer.NextValue();
            writer.WriteKeyValue("last_reset_ts", _lastResetTs);
            writer.NextValue();
            writer.WriteKeyValue("autorelease", Autorelease);
            writer.WriteDictionaryEnd();
        }
    }
}
