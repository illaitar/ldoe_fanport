// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.DetectEnemyConeConditionDescription
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class DetectEnemyConeConditionDescription : BehaviourNodeConditionDescription<DetectEnemyConeCondition>
    {
        private readonly float _radius;
        private readonly float _angle;
        private readonly string _avatars;
        private readonly bool _inclusive;
        private readonly float _halfAngle;
        private readonly bool _checkAngle;

        // PORTED_RVA: 0x46bcd3c
        public DetectEnemyConeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _radius = descrNode.GetFloat("radius", 0f);
            _angle = descrNode.GetFloat("angle", 360f);
            _avatars = descrNode.GetString("avatars", string.Empty);
            _inclusive = descrNode.GetBool("inclusive", true);
            _checkAngle = _angle < 360f;
            _halfAngle = _angle * 0.5f;
        }

        // PORTED_RVA: 0x46bc814
        public bool CheckCharacter(CharacterModel character)
        {
            if (character.IsDead)
            {
                return false;
            }

            return _inclusive == character.Context.References.ExternalBehaviorAvatars[_avatars].Contains(character.AvatarDescription.Id);
        }

        // PORTED_RVA: 0x46bc93c
        public bool CheckDistance(CharacterModel character, CharacterModel owner)
        {
            return Vector3.Distance(owner.Position, character.Position) <= _radius;
        }

        // PORTED_RVA: 0x46bca24
        public bool CheckAngle(CharacterModel owner, CharacterModel target)
        {
            if (!_checkAngle)
            {
                return true;
            }

            Vector3 forward = Quaternion.Euler(0f, owner.Rotation, 0f) * Vector3.forward;
            return Mathf.Abs(Vector3.Angle(forward, target.Position - owner.Position)) <= _halfAngle;
        }
    }
}
