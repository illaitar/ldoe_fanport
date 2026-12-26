// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.BlackboardBoundsDetectorRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class BlackboardBoundsDetectorRequirement : Requirement
    {
        private readonly string _key;
        private readonly string _pointArgument;
        private readonly bool _checkOwnerPosition;

        // PORTED_RVA: 0x475136c
        public BlackboardBoundsDetectorRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _key = descrNode.GetString("key", "");
            _pointArgument = descrNode.GetString("point_argument", "target_point");
            _checkOwnerPosition = descrNode.GetBool("check_owner_position", false);
        }

        // PORTED_RVA: 0x47514a8
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            CharacterModel character = arguments?.Get<CharacterModel>("source")
                ?? arguments?.Get<CharacterModel>("character")
                ?? entity as CharacterModel;
            if (character == null)
            {
                return false;
            }
            if (!character.Blackboard.TryGetValue(_key, out IReadOnlyList<Bounds> boundsList))
            {
                return false;
            }
            Vector3 targetPosition;
            if (_checkOwnerPosition)
            {
                targetPosition = character.Position;
            }
            else if (!TryGetTargetPosition(arguments, out targetPosition))
            {
                return false;
            }
            targetPosition.y = 0f;
            for (int i = 0; i < boundsList.Count; i++)
            {
                if (boundsList[i].Contains(targetPosition))
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x4751840
        private bool TryGetTargetPosition(IArguments arguments, out Vector3 targetPosition)
        {
            if (arguments != null)
            {
                if (arguments.ContainsKey(_pointArgument))
                {
                    targetPosition = arguments.GetVector3(_pointArgument);
                    return true;
                }
                if (arguments.ContainsKey("target"))
                {
                    targetPosition = ((CharacterModel)arguments.GetEntity("target")).Position;
                    return true;
                }
            }
            targetPosition = Vector3.zero;
            return false;
        }
    }
}
