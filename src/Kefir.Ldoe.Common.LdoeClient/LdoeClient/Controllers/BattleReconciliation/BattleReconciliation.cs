// PORTED_CLASS: LdoeClient.Controllers.BattleReconciliation.BattleReconciliation
using System;
using System.Collections.Generic;
using Framework.Legacy.Core.BinaryStream;
using Framework.Legacy.Core.Now;
using Framework.Legacy.Core.ReplicationSettings;
using Framework.Legacy.Core.Tick;
using Framework.Legacy.Core.Value;
using Framework.Legacy.Ecs.Engine;
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Controllers.Battle.ClientDebugger;
using Models.BattleInputController;
using Models.Utils;

namespace LdoeClient.Controllers.BattleReconciliation
{
    public class BattleReconciliation : IBattleReconciliation
    {
        private readonly IEntity _entity;
        private readonly IEngine _engine;
        private readonly ISetNow _setNow;
        private readonly IBattleInputController _battleInputController;
        private readonly IBinaryEntitiesLogModel _binaryEntitiesLogModel;
        private readonly int _serverTick;
        private readonly bool _binaryRepresentation;
        private IValue _serverValue;
        private readonly IList<Tuple<long, long, BattleInput>> _inputs = new List<Tuple<long, long, BattleInput>>();
        private IValue _serverValueOldFormat;
        private readonly IReplicationSettings _replicationSettings;

        // PORTED_RVA: 0x8a7f93c
        // PORTED_RVA: 0x8a7f9d8
        public event BattleReconciliationHandler ServerUpdated;

        // PORTED_RVA: 0x8a7fa74
        // PORTED_RVA: 0x8a7fb10
        public event BattleReconciliationNewInputHandler OnNewInput;

        // PORTED_RVA: 0x8a7fbac
        // PORTED_RVA: 0x8a7fc48
        public event BattleReconciliationPredictionHandler PredictionUpdated;

        // PORTED_RVA: 0x8a7fce4
        // PORTED_RVA: 0x8a7fd80
        public event BattleReconciliationHandler Reconciliated;

        // PORTED_RVA: 0x8a7fe1c
        public BattleReconciliation(IEntity entity, string replicationId, IEngine engine, ISetNow setNow, IBattleInputController battleInputController, IBinaryEntitiesLogModel binaryEntitiesLogModel, int serverTick, bool binaryRepresentation)
        {
            _entity = entity;
            _engine = engine;
            _setNow = setNow;
            _battleInputController = battleInputController;
            _binaryEntitiesLogModel = binaryEntitiesLogModel;
            _serverTick = serverTick;
            _binaryRepresentation = binaryRepresentation;
            _replicationSettings = new ReplicationSettings(replicationId);
        }

        // PORTED_RVA: 0x8a7ff7c
        public void Input(long index, long ts, BattleInput input)
        {
            CallOnNewInput(_entity, input, ts, index);
            ApplyInput(index, ts, input);
            _inputs.Add(new Tuple<long, long, BattleInput>(index, ts, input));
            CallPredictionUpdated(_entity, ts);
        }

        // PORTED_RVA: 0x8a803b4
        public void Clear()
        {
            _inputs.Clear();
        }

        // PORTED_RVA: 0x8a801c4
        private void ApplyInput(long index, long ts, BattleInput input)
        {
            _battleInputController.SetInput(_entity, index, input);
            Tick tick = new Tick(ts - _serverTick, 0L, _serverTick);
            tick.Inc();
            _engine.Update(tick);
        }

        // PORTED_RVA: 0x8a80458
        public void From(IValue value)
        {
            _serverValue = value;
            EntityFrom(_entity, value);
            if (_binaryEntitiesLogModel.IsParseEnabled)
            {
                _serverValueOldFormat = _entity.To(_replicationSettings);
                string playerLog = _serverValueOldFormat != null ? _serverValueOldFormat.ToString() : "empty whole";
                _binaryEntitiesLogModel.AddPlayerLog(playerLog, true);
            }
            CallServerUpdated(_entity);
            Reconciliation();
        }

        // PORTED_RVA: 0x8a80f04
        public void Diff(IValue value)
        {
            EntityFrom(_entity, _serverValue);
            EntityUpdate(_entity, value);
            _serverValue = EntityTo(_entity);
            CallServerUpdated(_entity);
            Reconciliation();
            if (_binaryEntitiesLogModel.IsParseEnabled)
            {
                if (_serverValueOldFormat == null)
                {
                    _serverValueOldFormat = new NullValue();
                }
                IValue oldValue = _serverValueOldFormat;
                _serverValueOldFormat = _entity.To(_replicationSettings);
                oldValue.Diff(_serverValueOldFormat, out IValue diff);
                string playerLog = diff != null ? diff.ToString() : "empty diff";
                _binaryEntitiesLogModel.AddPlayerLog(playerLog, false);
            }
        }

        // PORTED_RVA: 0x8a80864
        private void Reconciliation()
        {
            long serverInputIndex = _battleInputController.GetInputIndex(_entity);
            while (_inputs.Count > 0 && _inputs[0].Item1 <= serverInputIndex)
            {
                _inputs.RemoveAt(0);
            }
            long now = (long)_setNow.Get;
            foreach (Tuple<long, long, BattleInput> item in _inputs)
            {
                _setNow.Set(item.Item2);
                ApplyInput(item.Item1, item.Item2, item.Item3);
            }
            _setNow.Set(now);
            CallReconciliated(_entity);
        }

        // PORTED_RVA: 0x8a806e4
        private void EntityFrom(IEntity entity, IValue value)
        {
            BinaryReadStream stream = new BinaryReadStream(value.AsByteArray());
            entity.FromBinary(_replicationSettings, stream);
        }

        // PORTED_RVA: 0x8a81270
        private void EntityUpdate(IEntity entity, IValue value)
        {
            BinaryReadStream stream = new BinaryReadStream(value.AsByteArray());
            entity.UpdateBinary(_replicationSettings, stream);
        }

        // PORTED_RVA: 0x8a81584
        private void DebugLogBinaryRepresentation(IReplicationSettings replicationSettings, byte[] bytes)
        {
        }

        // PORTED_RVA: 0x8a813d4
        private IValue EntityTo(IEntity entity)
        {
            BinaryWriteStream stream = new BinaryWriteStream(2048);
            entity.ToBinary(_replicationSettings, stream);
            return new ByteArrayValue(stream.ToArray());
        }

        // PORTED_RVA: 0x8a80848
        private void CallServerUpdated(IEntity entity)
        {
            ServerUpdated?.Invoke(entity);
        }

        // PORTED_RVA: 0x8a80150
        private void CallOnNewInput(IEntity entity, BattleInput input, long ts, long index)
        {
            OnNewInput?.Invoke(entity, input, ts, index);
        }

        // PORTED_RVA: 0x8a80398
        private void CallPredictionUpdated(IEntity entity, long ts)
        {
            PredictionUpdated?.Invoke(entity, ts);
        }

        // PORTED_RVA: 0x8a81568
        private void CallReconciliated(IEntity entity)
        {
            Reconciliated?.Invoke(entity);
        }
    }
}
