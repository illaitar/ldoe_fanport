// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.SiegeFurnitureChecker
using System.Collections.Generic;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class SiegeFurnitureChecker : SiegeObjectChecker
    {
        // PORTED_RVA: 0x6066278
        public SiegeFurnitureChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6066280
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            if (!base.OnCheck(context, owner, target, reasoner))
            {
                return false;
            }
            return CheckDamageRequirement(context, target);
        }

        // PORTED_RVA: 0x60666e8
        private bool CheckDamageRequirement(BattleContext context, ILocationObject target)
        {
            Arguments.Arguments arguments = new Arguments.Arguments();
            arguments.AddEntity("location", context.LocationModel);
            IFurnitureBuilding furnitureBuilding = (IFurnitureBuilding)target;
            return furnitureBuilding.FurnitureDescription.DamageRequirement.Check(furnitureBuilding, arguments);
        }
    }
}
