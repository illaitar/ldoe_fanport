// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.LocationResourceGatherChecker
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class LocationResourceGatherChecker : LocationObjectCheckerBase
    {
        private readonly string _distanceChecker;

        // PORTED_RVA: 0x605cd30
        public LocationResourceGatherChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _distanceChecker = descrNode.GetString("distance_checker", "");
        }

        // PORTED_RVA: 0x605cdcc
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            if (target == null)
            {
                return false;
            }
            if (target.GetProperty<PrimitiveProperty<int>>("amount").Value <= 0)
            {
                return false;
            }
            IGatheredObject gatheredObject = (IGatheredObject)target;
            CharacterModel character = (CharacterModel)owner;
            if (!CheckTool(gatheredObject, character, reasoner) ||
                !CheckInventory(gatheredObject, character, reasoner) ||
                !CheckSelfRequirement(gatheredObject, character, reasoner))
            {
                return false;
            }
            return context.References.LocationObjectCheckers[_distanceChecker].Check(context, owner, target, reasoner);
        }

        // PORTED_RVA: 0x605cffc
        private bool CheckTool(IGatheredObject resourceObjectModel, CharacterModel character, IReasoner reasoner)
        {
            if (character.CheckTool(resourceObjectModel))
            {
                return true;
            }
            Arguments.Arguments arguments = new Arguments.Arguments();
            arguments.AddString("tool", resourceObjectModel.ToolFinder.ToolLabel);
            reasoner.AddReason(1000, "required_tool", arguments);
            return false;
        }

        // PORTED_RVA: 0x605d238
        private bool CheckInventory(IGatheredObject resourceObjectModel, CharacterModel character, IReasoner reasoner)
        {
            bool result = resourceObjectModel.InventoryRequirement.Check(character);
            if (!result)
            {
                reasoner.AddReason(100, "inventory_is_full");
            }
            return result;
        }

        // PORTED_RVA: 0x605d40c
        private bool CheckSelfRequirement(IGatheredObject resourceObjectModel, CharacterModel character, IReasoner reasoner)
        {
            return resourceObjectModel.CheckSelfRequirement(character, reasoner);
        }
    }
}
