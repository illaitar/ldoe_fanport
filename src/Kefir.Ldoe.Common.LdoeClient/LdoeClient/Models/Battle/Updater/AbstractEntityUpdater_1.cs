// PORTED_CLASS: LdoeClient.Models.Battle.Updater.AbstractEntityUpdater`1
using Framework.Legacy.Core.ReplicationSettings;
using Framework.Legacy.Core.Value;
using Framework.Legacy.Ecs.Entity;

namespace LdoeClient.Models.Battle.Updater
{
    public abstract class AbstractEntityUpdater<T> : IUpdater<T> where T : IEntity
    {
        protected T _entity;

        // PORTED_RVA: 0x8488464
        public event UpdatedHandler Updated;

        // PORTED_RVA: 0x84885b8
        public T Entity => _entity;

        // PORTED_RVA: 0x848859c
        public void CallUpdated(long ts)
        {
            Updated?.Invoke(ts);
        }

        public abstract void From(long ts, IValue value);

        public abstract void Update(long ts, IValue value);

        // PORTED_RVA: 0x84885c0
        protected void DebugLogBinaryRepresentation(IReplicationSettings replicationSettings, byte[] bytes)
        {
        }

        // PORTED_RVA: 0x84885c4
        protected AbstractEntityUpdater()
        {
        }
    }
}
