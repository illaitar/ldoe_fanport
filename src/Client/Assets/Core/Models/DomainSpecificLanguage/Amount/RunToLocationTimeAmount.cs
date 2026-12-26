// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.RunToLocationTimeAmount
using System.Collections.Generic;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class RunToLocationTimeAmount : MoveToLocationTimeAmount
    {
        // PORTED_RVA: 0x47e62a0
        public RunToLocationTimeAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x47e62a4
        protected override float GetSpeed(IEntity entity, GlobalMapDescription globalMapDescription)
        {
            return globalMapDescription.MaxSpeed;
        }
    }
}
