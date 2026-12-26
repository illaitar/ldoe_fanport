// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.TransportToCharacterChecker
using System.Collections.Generic;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class TransportToCharacterChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x606968c
        public TransportToCharacterChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6069690
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            return owner is TransportModel;
        }
    }
}
