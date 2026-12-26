// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.IndentPointPathLocationActionDescription
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class IndentPointPathLocationActionDescription : LocationActionDescriptionBase
    {
        public bool Simplify
        {
            // PORTED_RVA: 0x45dd718
            get;
        }

        public float IndentDistance
        {
            // PORTED_RVA: 0x45dd720
            get;
        }

        public Vector3 IndentPoint
        {
            // PORTED_RVA: 0x45dd728
            get;
        }

        public bool RotateByTargetRotation
        {
            // PORTED_RVA: 0x45dd734
            get;
        }

        // PORTED_RVA: 0x45dd73c
        public IndentPointPathLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Simplify = descrNode.GetBool("simplify");
            IndentDistance = descrNode.GetFloat("indent_distance");
            IndentPoint = descrNode.GetVector3("indent_point", Vector3.forward);
            RotateByTargetRotation = descrNode.GetBool("rotate_by_target_rotation");
        }

        // PORTED_RVA: 0x45dd880
        public Vector3 GetModifiedTargetPosition(Vector3 targetPosition, Vector3 targetRotation, Vector3 sourcePosition)
        {
            return Simplify
                ? GetRayModifiedPosition(targetPosition, sourcePosition)
                : GetIndentPointModifyPosition(targetPosition, targetRotation);
        }

        // PORTED_RVA: 0x45dd980
        private Vector3 GetIndentPointModifyPosition(Vector3 targetPosition, Vector3 targetRotation)
        {
            Vector3 indentPoint = IndentPoint;
            if (RotateByTargetRotation)
            {
                indentPoint = indentPoint.RotateVector(targetRotation);
            }
            return targetPosition + indentPoint;
        }

        // PORTED_RVA: 0x45dd898
        private Vector3 GetRayModifiedPosition(Vector3 targetPosition, Vector3 sourcePosition)
        {
            return targetPosition + (sourcePosition - targetPosition).normalized * IndentDistance;
        }
    }
}
