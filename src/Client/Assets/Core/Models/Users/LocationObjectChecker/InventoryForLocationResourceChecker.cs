// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.InventoryForLocationResourceChecker
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.ResourceObjects;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class InventoryForLocationResourceChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x605be2c
        public InventoryForLocationResourceChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x605be30
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            CharacterModel character = (CharacterModel)owner;
            ResourceObjectModel resourceObject = (ResourceObjectModel)target;
            bool result = resourceObject.Description.InventoryRequirement.Check(character);
            if (!result)
            {
                reasoner.AddReason(100, "inventory_is_full");
            }
            return result;
        }
    }
}
