// PORTED_CLASS: Assets.Core.Models.EntitiesFinders.OriginalEntityFinder
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.EntitiesFinders
{
    public class OriginalEntityFinder : EntitiesFinder
    {
        // PORTED_RVA: 0x5dde604
        public static OriginalEntityFinder Instance { get; } = new OriginalEntityFinder(EmptyRaw.Default);

        // PORTED_RVA: 0x5dde65c
        public OriginalEntityFinder(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x5dde660
        public override IEnumerable<IEntity> GetEntities(IEntity entity, IArguments arguments = null)
        {
            yield return entity;
        }
    }
}
