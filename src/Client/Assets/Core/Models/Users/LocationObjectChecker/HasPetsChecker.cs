// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.HasPetsChecker
using System.Collections.Generic;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class HasPetsChecker : LocationObjectCheckerBase
    {
        private HashSet<string> _buildingIds;

        // PORTED_RVA: 0x605b428
        public HasPetsChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _buildingIds = descrNode.GetHashSetString("building_ids");
        }

        // PORTED_RVA: 0x605b4a4
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            IList<IFurnitureBuilding> buildings = null;
            foreach (string buildingId in _buildingIds)
            {
                if (context.LocationModel.BuilderModel.Furnitures.TypedBuildings.TryGetValue(buildingId, out buildings))
                {
                    break;
                }
            }
            if (buildings == null)
            {
                return false;
            }
            PetWorkbench workbench = buildings[0].Get<PetWorkbench>("workbench");
            bool hasInWorkbench = !workbench.InputInventories.IsEmpty() || !workbench.OutputInventories.IsEmpty();
            bool hasWalkAround = !context.Player.PlayerInventories.Get("pets_walk_around").IsEmpty();
            bool hasWithYou = !context.Player.PlayerInventories.Get("pets_with_you").IsEmpty();
            return hasInWorkbench || hasWalkAround || hasWithYou;
        }
    }
}
