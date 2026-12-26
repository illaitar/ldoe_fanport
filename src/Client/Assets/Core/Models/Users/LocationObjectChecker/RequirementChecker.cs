// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.RequirementChecker
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class RequirementChecker : LocationObjectCheckerBase
    {
        private readonly IRequirement _requirement;

        // PORTED_RVA: 0x6064584
        public RequirementChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _requirement = Description.Description.BuildTypedDescription<IRequirement>(descrNode.TryGetNode("requirement"));
        }

        // PORTED_RVA: 0x6064624
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            Arguments.Arguments arguments = new Arguments.Arguments();
            arguments.AddObject("location_object", target);
            arguments.AddEntity("location", context.LocationModel);
            if (owner is CharacterModel characterModel)
            {
                arguments.AddEntity("character", characterModel);
            }
            return _requirement.Check(context.Player, arguments);
        }
    }
}
