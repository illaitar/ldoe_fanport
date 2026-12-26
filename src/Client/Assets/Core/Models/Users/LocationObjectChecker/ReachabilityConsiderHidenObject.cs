// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.ReachabilityConsiderHidenObject
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class ReachabilityConsiderHidenObject : LocationObjectCheckerBase
    {
        private IArguments _arguments = new Arguments.Arguments();

        // PORTED_RVA: 0x6064178
        public IRequirement VisibilityRequirement { get; }

        // PORTED_RVA: 0x6064180
        public ReachabilityConsiderHidenObject(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            VisibilityRequirement = Description.Description.BuildTypedDescription<IRequirement>(descrNode.TryGetNode("visibility_requirement"));
        }

        // PORTED_RVA: 0x6064258
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            if (owner is CharacterModel source && target is CharacterModel targetCharacter)
            {
                _arguments.Set("player", context.Player);
                _arguments.Set("source", source);
                _arguments.Set("target", targetCharacter);
                if (!targetCharacter.HidingObjectsDataInstance.IsInsideHidingObject())
                {
                    return true;
                }
                return VisibilityRequirement.Check(source, _arguments);
            }
            return true;
        }
    }
}
