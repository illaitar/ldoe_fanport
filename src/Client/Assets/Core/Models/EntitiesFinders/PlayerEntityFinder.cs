// PORTED_CLASS: Assets.Core.Models.EntitiesFinders.PlayerEntityFinder
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.EntitiesFinders
{
    public class PlayerEntityFinder : EntitiesFinder
    {
        // PORTED_RVA: 0x5dde928
        public static PlayerEntityFinder Instance { get; } = new PlayerEntityFinder(EmptyRaw.Default);

        // PORTED_RVA: 0x5dde980
        public PlayerEntityFinder(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x5dde984
        public override IEnumerable<IEntity> GetEntities(IEntity entity, IArguments arguments = null)
        {
            yield return entity.Context.Player;
        }
    }
}
