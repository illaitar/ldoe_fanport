// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.BoundsDetectorRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class BoundsDetectorRequirement : Requirement
    {
        private Bounds _bounds;

        // PORTED_RVA: 0x4751c90
        public BoundsDetectorRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            List<float> boundsList = descrNode.GetFloatList("bounds");
            float x = boundsList[0];
            float z = boundsList[1];
            float sizeX = boundsList[2];
            float sizeZ = boundsList[3];
            _bounds = new Bounds(new Vector3(x + sizeX * 0.5f, 0f, z + sizeZ * 0.5f), new Vector3(sizeX, 0f, sizeZ));
        }

        // PORTED_RVA: 0x4751dc0
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            if (arguments == null)
            {
                return false;
            }
            Vector3 position;
            if (arguments.ContainsKey("target"))
            {
                position = ((CharacterModel)arguments.GetEntity("target")).Position;
            }
            else if (arguments.ContainsKey("target_point"))
            {
                position = arguments.GetVector3("target_point");
            }
            else
            {
                return false;
            }
            position.y = 0f;
            return _bounds.Contains(position);
        }
    }
}
