// PORTED_CLASS: LdoeClient.Models.Battle.Updater.BinaryEntityUpdater`1
using Framework.Legacy.Core.BinaryStream;
using Framework.Legacy.Core.ReplicationSettings;
using Framework.Legacy.Core.Value;
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Controllers.Battle.ClientDebugger;

namespace LdoeClient.Models.Battle.Updater
{
    public class BinaryEntityUpdater<T> : AbstractEntityUpdater<T> where T : IEntity
    {
        private readonly IBinaryEntitiesLogModel _binaryEntitiesLogModel;
        private readonly bool _isSimulated;
        private readonly bool _binaryRepresentation;
        private readonly IReplicationSettings _replicationSettings;

        // PORTED_RVA: 0x7fa1f4c
        public BinaryEntityUpdater(T entity, string replicationGroupId, IBinaryEntitiesLogModel binaryEntitiesLogModel, bool isSimulated, bool binaryRepresentation)
        {
            _replicationSettings = new ReplicationSettings(replicationGroupId);
            _binaryEntitiesLogModel = binaryEntitiesLogModel;
            _entity = entity;
            _isSimulated = isSimulated;
            _binaryRepresentation = binaryRepresentation;
        }

        // PORTED_RVA: 0x7fa2024
        public override void From(long ts, IValue value)
        {
            byte[] bytes = value.AsByteArray();
            _entity.FromBinary(_replicationSettings, new BinaryReadStream(bytes));
            if (_binaryEntitiesLogModel.IsParseEnabled && !_isSimulated)
            {
                IValue entityValue = _entity.To(_replicationSettings);
                if (!entityValue.IsNull)
                {
                    _binaryEntitiesLogModel.AddEntityLog(_entity.Id, entityValue.ToString(), true);
                }
            }
            CallUpdated(ts);
        }

        // PORTED_RVA: 0x7fa2458
        public override void Update(long ts, IValue value)
        {
            byte[] bytes = value.AsByteArray();
            IValue oldValue = new NullValue();
            if (_binaryEntitiesLogModel.IsParseEnabled && !_isSimulated)
            {
                oldValue = _entity.To(_replicationSettings);
            }
            if (_binaryRepresentation)
            {
                DebugLogBinaryRepresentation(_replicationSettings, bytes);
            }
            _entity.UpdateBinary(_replicationSettings, new BinaryReadStream(bytes));
            if (_binaryEntitiesLogModel.IsParseEnabled && !_isSimulated)
            {
                IValue newValue = _entity.To(_replicationSettings);
                oldValue.Diff(newValue, out IValue diff);
                if (diff != null)
                {
                    _binaryEntitiesLogModel.AddEntityLog(_entity.Id, diff.ToString(), false);
                }
            }
            CallUpdated(ts);
        }
    }
}
