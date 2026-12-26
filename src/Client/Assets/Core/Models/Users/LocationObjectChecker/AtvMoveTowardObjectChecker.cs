// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.AtvMoveTowardObjectChecker
using System.Collections.Generic;
using Assets.Core.Models.Property;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class AtvMoveTowardObjectChecker : LocationObjectCheckerBase
    {
        private readonly float _forwardDamageThreshold;
        private readonly float _rotateDamageThreshold;

        // PORTED_RVA: 0x604eb28
        public AtvMoveTowardObjectChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _forwardDamageThreshold = descrNode.GetFloat("forward_damage_threshold", 0f);
            _rotateDamageThreshold = descrNode.GetFloat("rotate_damage_threshold", 0f);
        }

        // PORTED_RVA: 0x604ed04
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            if (owner is TransportModel transport)
            {
                Vector3 transportPos = transport.Position;
                Vector3 targetPos = target.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
                float inputTorque = transport.InputTorque;
                float inputSteer = transport.InputSteer;
                Vector3 dir = (targetPos - transportPos).normalized;
                Vector3 localDir = Quaternion.Inverse(transport.Rotation) * dir;
                if ((inputTorque > 0.1f && localDir.z > _forwardDamageThreshold) ||
                    (inputTorque < -0.1f && localDir.z < -_forwardDamageThreshold))
                {
                    return true;
                }
                if (Mathf.Abs(inputSteer) <= 0.1f)
                {
                    return false;
                }
                float prod = localDir.x * localDir.z;
                float signed = (double)inputTorque < -0.1 ? -prod : prod;
                if (Mathf.Sign(inputSteer) * Mathf.Sign(signed) < 0f)
                {
                    return false;
                }
                return Mathf.Abs(prod) > _rotateDamageThreshold;
            }
            return false;
        }
    }
}
