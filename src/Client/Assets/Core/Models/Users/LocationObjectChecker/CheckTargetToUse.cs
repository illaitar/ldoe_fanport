// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.CheckTargetToUse
using System.Collections.Generic;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class CheckTargetToUse : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x6055fe4
        public CheckTargetToUse(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6055fe8
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            LocationObjectDescription description = context.References.LocationObjectDescriptions[target.LocationObjectId];
            List<string> resolverIds = ProducerInteractionUse.UseResolverIds(context, target, description);
            var resolvers = context.References.LocationActionResolversDescriptions;
            foreach (string resolverId in resolverIds)
            {
                if (resolvers.TryGetValue(resolverId, out ILocationActionResolver resolver) && resolver.Check(context, owner, target, reasoner))
                {
                    return true;
                }
            }
            return resolverIds.Count == 0;
        }
    }
}
