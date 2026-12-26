// PORTED_CLASS: LdoeClient.Models.Battle.Updater.UserFieldsUpdater`1
using System.Collections.Generic;
using Framework.Legacy.Core.Value;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;

namespace LdoeClient.Models.Battle.Updater
{
    public class UserFieldsUpdater<T> : AbstractEntityUpdater<T> where T : IEntity
    {
        // PORTED_RVA: 0x7cf3d04
        public UserFieldsUpdater(T entity)
        {
            _entity = entity;
        }

        // PORTED_RVA: 0x7cf3d3c
        public override void From(long ts, IValue value)
        {
            foreach (KeyValuePair<string, IValue> pair in value.AsDictionary())
            {
                _entity.Get<IModel>(pair.Key).From(pair.Value);
            }
        }

        // PORTED_RVA: 0x7cf4198
        public override void Update(long ts, IValue value)
        {
        }
    }
}
