// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.DriverIsPlayerCharacterLocationCharacter
using System.Collections.Generic;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class DriverIsPlayerCharacterLocationCharacter : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x6057de4
        public DriverIsPlayerCharacterLocationCharacter(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6057de8
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            return context.Player.Character == ((TransportModel)owner).Driver;
        }
    }
}
