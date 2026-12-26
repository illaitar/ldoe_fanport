// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.DisassembleBuildingChecker
using System.Collections.Generic;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class DisassembleBuildingChecker : LocationObjectCheckerBase
    {
        private readonly HashSet<string> _locations;

        // PORTED_RVA: 0x60573fc
        public DisassembleBuildingChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _locations = descrNode.GetHashSetString("locations");
        }

        // PORTED_RVA: 0x6057478
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            if (target == null)
            {
                return false;
            }
            return ((IBuilding)target).IsBroken && CheckIsAvailableLocation(context);
        }

        // PORTED_RVA: 0x605758c
        private bool CheckIsAvailableLocation(BattleContext context)
        {
            return _locations.Contains(context.Player.GlobalMapMovement.GlobalMapLocationDescription.Id);
        }
    }
}
