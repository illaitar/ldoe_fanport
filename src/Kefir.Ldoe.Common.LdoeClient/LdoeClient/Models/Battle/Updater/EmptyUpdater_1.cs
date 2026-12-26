// PORTED_CLASS: LdoeClient.Models.Battle.Updater.EmptyUpdater`1
using Framework.Legacy.Core.Value;
using Framework.Legacy.Ecs.Entity;

namespace LdoeClient.Models.Battle.Updater
{
    public class EmptyUpdater<T> : AbstractEntityUpdater<T> where T : IEntity
    {
        // PORTED_RVA: 0x867f0f8
        public EmptyUpdater(T entity)
        {
            _entity = entity;
        }

        // PORTED_RVA: 0x867f130
        public override void From(long ts, IValue value)
        {
        }

        // PORTED_RVA: 0x867f134
        public override void Update(long ts, IValue value)
        {
        }
    }
}
