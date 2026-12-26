// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.ConeDetectorRequirement
using System;
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class ConeDetectorRequirement : Requirement
    {
        private readonly float _radius;
        private readonly float _angle;
        private readonly float _rotation;

        // PORTED_RVA: 0x474f650
        public ConeDetectorRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _radius = descrNode.GetFloat("radius", 0f);
            _angle = descrNode.GetFloat("angle", 0f);
            _rotation = descrNode.GetFloat("rotation", 0f);
        }

        // PORTED_RVA: 0x4756c34
        protected virtual float GetRotation(CharacterModel model)
        {
            return model.Rotation.y + _rotation;
        }

        // PORTED_RVA: 0x4756c60
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            if (arguments == null)
            {
                return false;
            }
            CharacterModel source = (CharacterModel)arguments.GetEntity("source");
            CharacterModel target = (CharacterModel)arguments.GetEntity("target");
            Vector3 sourcePosition = source.Position;
            float sourceRotation = GetRotation(source);
            Vector3 targetPosition = target.Position;
            if ((targetPosition - sourcePosition).sqrMagnitude > _radius * _radius)
            {
                return false;
            }
            return CheckAngle(sourcePosition, sourceRotation, targetPosition, _angle * 0.5f);
        }

        // PORTED_RVA: 0x4756ec8
        private bool CheckAngle(Vector3 sourcePosition, float sourceRotation, Vector3 targetPosition, float halfAngle)
        {
            Vector3 forward = Quaternion.Euler(0f, sourceRotation, 0f) * Vector3.forward;
            Vector3 direction = targetPosition - sourcePosition;
            return Math.Abs(Vector3.Angle(direction, forward)) <= halfAngle;
        }
    }
}
