// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.RequirementElsePointOfInterest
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
    public class RequirementElsePointOfInterest : WrappedPointOfInterest
    {
        private IRequirement _requirement;
        private IPointOfInterest _requirementPoint;
        private IPointOfInterest _requirementElsePoint;

        // PORTED_RVA: 0x46b64a4
        public RequirementElsePointOfInterest(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            IDictionary<string, object> reqNode = descrNode.GetNode("requirement");
            _requirement = FactoryManager.Factory.Build<IRequirement>(reqNode.GetString("type", string.Empty), reqNode);

            IDictionary<string, object> reqPointNode = descrNode.GetNode("requirement_point");
            _requirementPoint = FactoryManager.Factory.Build<IPointOfInterest>(reqPointNode.GetString("type", string.Empty), reqPointNode);

            IDictionary<string, object> elsePointNode = descrNode.GetNode("requirement_else_point");
            _requirementElsePoint = FactoryManager.Factory.Build<IPointOfInterest>(elsePointNode.GetString("type", string.Empty), elsePointNode);
        }

        // PORTED_RVA: 0x46b6810
        protected override Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            if (_requirement.Check(owner, arguments))
            {
                return _requirementPoint.Generate(player, location, owner, arguments);
            }
            return _requirementElsePoint.Generate(player, location, owner, arguments);
        }
    }
}
