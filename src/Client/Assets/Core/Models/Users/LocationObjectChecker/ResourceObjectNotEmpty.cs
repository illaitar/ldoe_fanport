// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.ResourceObjectNotEmpty
using System.Collections.Generic;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class ResourceObjectNotEmpty : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x6064c7c
        public ResourceObjectNotEmpty(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6064c80
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            return target.GetProperty<PrimitiveProperty<int>>("amount").Value > 0;
        }
    }
}
