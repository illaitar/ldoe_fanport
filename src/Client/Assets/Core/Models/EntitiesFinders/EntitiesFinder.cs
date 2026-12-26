// PORTED_CLASS: Assets.Core.Models.EntitiesFinders.EntitiesFinder
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.EntitiesFinders
{
    public abstract class EntitiesFinder : IEntitiesFinder
    {
        // PORTED_RVA: 0x5ddd4d0
        public string Type { get; }

        // PORTED_RVA: 0x5ddd4d8
        protected EntitiesFinder(IDictionary<string, object> descrNode)
        {
            Type = descrNode.GetString("type", string.Empty);
        }

        public abstract IEnumerable<IEntity> GetEntities(IEntity entity, IArguments arguments = null);
    }
}
