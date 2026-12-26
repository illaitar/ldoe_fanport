// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.ToolForLocationResourceChecker
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.ResourceObjects;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class ToolForLocationResourceChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x6068650
        public ToolForLocationResourceChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6068654
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            ResourceObjectModel resourceObject = (ResourceObjectModel)target;
            CharacterModel character = (CharacterModel)owner;
            if (character.CheckTool(resourceObject))
            {
                return true;
            }
            string tool = context.References.ResourceObjectViews[resourceObject.Id].Tool;
            Arguments.Arguments arguments = new Arguments.Arguments();
            arguments.AddString("tool", tool);
            reasoner.AddReason(1000, "required_tool", arguments);
            return false;
        }
    }
}
