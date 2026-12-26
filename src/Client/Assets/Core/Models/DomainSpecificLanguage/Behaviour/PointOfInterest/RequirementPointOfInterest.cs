// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.RequirementPointOfInterest
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public class RequirementPointOfInterest : WrappedPointOfInterest
    {
        private readonly IRequirement _requirement;

        // PORTED_RVA: 0x46b69a4
        public RequirementPointOfInterest(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            IDictionary<string, object> reqNode = descrNode.GetNode("requirement");
            _requirement = FactoryManager.Factory.Build<IRequirement>(reqNode.GetString("type", ""), reqNode);
        }

        // PORTED_RVA: 0x46b6b34
        protected override Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            if (_requirement.Check(owner, arguments))
            {
                return _point.Generate(player, location, owner, arguments);
            }
            return IncorrectVector3;
        }
    }
}
