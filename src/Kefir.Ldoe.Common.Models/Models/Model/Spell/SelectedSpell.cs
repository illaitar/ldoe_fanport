// PORTED_CLASS: Models.Model.Spell.SelectedSpell
using System;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using EcsModel = Framework.Legacy.Ecs.Model.Model;

namespace Models.Model.Spell
{
    public class SelectedSpell : EcsModel, ISelectedSpell
    {
        private SelectedSpellChangedHandler SpellChanged;
        private SelectedSpellHandler Completed;
        private SelectedSpellHandler Interrupted;
        private readonly ReferenceProperty<ISpellDescription> _spell;
        private readonly LongProperty _startTs;
        private readonly BoolProperty _isCompleted;
        private readonly BoolProperty _isInterrupted;
        private readonly LongProperty _clientStartTs;
        private bool _completedMark;
        private bool _interruptedMark;

        // PORTED_RVA: 0x8b566cc
        // PORTED_RVA: 0x8b56768
        public event SelectedSpellHandler SelectedSpellChanged;

        // PORTED_RVA: 0x8b56db4
        public ISpellDescription SpellDescription => _spell.Value;

        // PORTED_RVA: 0x8b56dfc
        public long StartTs => _startTs.Value;

        // PORTED_RVA: 0x8b56e44
        public long ClientStartTs => _clientStartTs.Value;

        // PORTED_RVA: 0x8b56e8c
        public bool IsMarkCompleted => _completedMark;

        // PORTED_RVA: 0x8b56e94
        public bool IsMarkInterrupted => _interruptedMark;

        // PORTED_RVA: 0x8b56e9c
        public bool IsCompleted => _isCompleted.Value;

        // PORTED_RVA: 0x8b56ee4
        public bool IsInterrupted => _isInterrupted.Value;

        // PORTED_RVA: 0x8b5768c
        private bool IsSpellActive => _spell.Value != null && !_isCompleted.Value && !_isInterrupted.Value;

        // PORTED_RVA: 0x8b56804
        public SelectedSpell(string id, IEntity entity)
            : base(id, entity)
        {
            _startTs = _data.AddProperty(new LongProperty("start_ts", 0L));
            _spell = _data.AddProperty(new ReferenceProperty<ISpellDescription>(
                "spell",
                entity.Context.References.Get<ISpellDescription>("spells")));
            _isCompleted = _data.AddProperty(new BoolProperty("completed", true));
            _isInterrupted = _data.AddProperty(new BoolProperty("interrupted", true));
            _clientStartTs = _data.AddProperty(new LongProperty("client_start_ts", 0L));
            _spell.Updated += OnSpellUpdated;
            _data.Updated += OnSelectedSpellUpdated;
        }

        // PORTED_RVA: 0x8b56f2c
        public void Set(ISpellDescription spellDescription, long startTs, long clientStartTs)
        {
            ISpellDescription oldSpell = _spell.Value;
            _startTs.Value = startTs;
            _spell.Value = spellDescription;
            _clientStartTs.Value = clientStartTs;
            ClearState();
            ClearMarks();
            CallSpellChanged(oldSpell, spellDescription);
            CallSelectedSpellChanged();
        }

        // PORTED_RVA: 0x8b570b8
        public void MarkInterrupt()
        {
            _interruptedMark = true;
        }

        // PORTED_RVA: 0x8b570c4
        public void Complete()
        {
            if (IsCompleted || IsInterrupted)
            {
                throw new Exception("Selected spell Complete() failed - already finished");
            }
            SetCompleted(true);
            ClearMarks();
            CallCompleted();
            CallSelectedSpellChanged();
        }

        // PORTED_RVA: 0x8b57214
        public void Interrupt()
        {
            if (IsCompleted || IsInterrupted)
            {
                throw new Exception("Selected spell Interrupt() failed - already finished");
            }
            SetInterrupted(true);
            ClearMarks();
            CallInterrupted();
            CallSelectedSpellChanged();
        }

        // PORTED_RVA: 0x8b57364
        public bool IsClientPrecastStateStartNow(long clientNow)
        {
            return BaseIsPrecastStateStartNow(clientNow, _clientStartTs.Value);
        }

        // PORTED_RVA: 0x8b573f0
        public bool IsClientCastStateStartNow(long clientNow)
        {
            return BaseIsCastStateStartNow(clientNow, _clientStartTs.Value);
        }

        // PORTED_RVA: 0x8b574a8
        public bool IsClientCastStateFirstTickStartNow(long clientNow)
        {
            return BaseIsCastStateFirstTickStartNow(clientNow, _clientStartTs.Value);
        }

        // PORTED_RVA: 0x8b573c4
        private bool BaseIsPrecastStateStartNow(long now, long startTs)
        {
            return IsSpellActive && now == startTs;
        }

        // PORTED_RVA: 0x8b57464
        private bool BaseIsCastStateStartNow(long now, long startTs)
        {
            return IsSpellActive && now == PrecastOverTs(startTs);
        }

        // PORTED_RVA: 0x8b574fc
        private bool BaseIsCastStateFirstTickStartNow(long now, long startTs)
        {
            if (!IsSpellActive)
            {
                return false;
            }
            long precastOverTs = PrecastOverTs(startTs);
            long firstTickTs = _spell.Value.CastInstantTick
                ? precastOverTs
                : precastOverTs + _spell.Value.CastTickTime;
            return now == firstTickTs;
        }

        // PORTED_RVA: 0x8b577d4
        public bool IsClientPrecastState(long clientNow)
        {
            return BaseIsPrecastState(_clientStartTs.Value, clientNow);
        }

        // PORTED_RVA: 0x8b5788c
        public bool IsClientCastState(long clientNow)
        {
            return BaseIsCastState(_clientStartTs.Value, clientNow);
        }

        // PORTED_RVA: 0x8b57938
        public bool IsClientPostcastState(long clientNow)
        {
            return BaseIsPostcastState(_clientStartTs.Value, clientNow);
        }

        // PORTED_RVA: 0x8b579e4
        public long ClientTimePastCastTs(long clientNow)
        {
            return clientNow - PrecastOverTs(_clientStartTs.Value);
        }

        // PORTED_RVA: 0x8b57848
        private bool BaseIsPrecastState(long startTs, long now)
        {
            return IsSpellActive && now < PrecastOverTs(startTs);
        }

        // PORTED_RVA: 0x8b578e0
        private bool BaseIsCastState(long startTs, long now)
        {
            return IsSpellActive && now >= PrecastOverTs(startTs) && now < CastOverTs(startTs);
        }

        // PORTED_RVA: 0x8b5798c
        private bool BaseIsPostcastState(long startTs, long now)
        {
            return IsSpellActive && now >= CastOverTs(startTs) && now < PostcastOverTs(startTs);
        }

        // PORTED_RVA: 0x8b57710
        private long PrecastOverTs(long startTs)
        {
            return startTs + _spell.Value.PrecastTime;
        }

        // PORTED_RVA: 0x8b57a3c
        private long CastOverTs(long startTs)
        {
            return PrecastOverTs(startTs) + _spell.Value.CastTicksCount * _spell.Value.CastTickTime;
        }

        // PORTED_RVA: 0x8b57b90
        private long PostcastOverTs(long startTs)
        {
            return CastOverTs(startTs) + _spell.Value.PostcastTime;
        }

        // PORTED_RVA: 0x8b57058
        private void ClearState()
        {
            SetCompleted(false);
            SetInterrupted(false);
        }

        // PORTED_RVA: 0x8b57078
        private void ClearMarks()
        {
            _completedMark = false;
            _interruptedMark = false;
        }

        // PORTED_RVA: 0x8b57174
        private void SetCompleted(bool value)
        {
            if (_isCompleted.Value != value)
            {
                _isCompleted.Value = value;
            }
        }

        // PORTED_RVA: 0x8b572c4
        private void SetInterrupted(bool value)
        {
            if (_isInterrupted.Value != value)
            {
                _isInterrupted.Value = value;
            }
        }

        // PORTED_RVA: 0x8b57c64
        private void OnSpellUpdated(ISpellDescription oldValue, ISpellDescription newValue)
        {
            ClearMarks();
            CallSpellChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x8b57c84
        private void OnSelectedSpellUpdated()
        {
            CallSelectedSpellChanged();
        }

        // PORTED_RVA: 0x8b5709c
        private void CallSelectedSpellChanged()
        {
            SelectedSpellChanged?.Invoke();
        }

        // PORTED_RVA: 0x8b57080
        private void CallSpellChanged(ISpellDescription oldSpell, ISpellDescription newSpell)
        {
            SpellChanged?.Invoke(oldSpell, newSpell);
        }

        // PORTED_RVA: 0x8b571f8
        private void CallCompleted()
        {
            Completed?.Invoke();
        }

        // PORTED_RVA: 0x8b57348
        private void CallInterrupted()
        {
            Interrupted?.Invoke();
        }
    }
}
