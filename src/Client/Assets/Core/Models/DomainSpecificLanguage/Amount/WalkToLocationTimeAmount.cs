// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.WalkToLocationTimeAmount
using System.Collections.Generic;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class WalkToLocationTimeAmount : MoveToLocationTimeAmount
    {
        // PORTED_RVA: 0x47ec55c
        public WalkToLocationTimeAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x47ec560
        protected override float GetSpeed(IEntity entity, GlobalMapDescription globalMapDescription)
        {
            return (float)globalMapDescription.MinSpeed.Generate(entity);
        }
    }
}
