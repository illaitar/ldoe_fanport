// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.ResearchDiscoverChecker
using System.Collections.Generic;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class ResearchDiscoverChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x60647bc
        public ResearchDiscoverChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x60647c0
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            string researchId = target.GetProperty<IPrimitiveProperty<string>>("research_id").Value;
            return !context.Player.Researches[researchId].Discovered;
        }
    }
}
