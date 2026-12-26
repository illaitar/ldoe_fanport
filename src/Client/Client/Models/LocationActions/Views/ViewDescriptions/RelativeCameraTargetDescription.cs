// PORTED_CLASS: Client.Models.LocationActions.Views.ViewDescriptions.RelativeCameraTargetDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Core.Models.Typed;
using Extensions;
using UnityEngine;

namespace Client.Models.LocationActions.Views.ViewDescriptions
{
    public sealed class RelativeCameraTargetDescription : TypedDescription, ICameraTargetDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x4c75224
        public Vector3 Offset { get; }
        // PORTED_RVA: 0x4c75230
        public Vector3 MiddleOffset { get; }
        // PORTED_RVA: 0x4c7523c
        public Vector3 Rotation { get; }

        // PORTED_RVA: 0x4c75248
        public RelativeCameraTargetDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            Offset = descrNode.GetVector3("offset");
            MiddleOffset = descrNode.GetVector3("middle_offset");
            Rotation = descrNode.GetVector3("rotation");
        }

        // PORTED_RVA: 0x4c75354
        public (Vector3, Vector3, Vector3) GetInfo(Vector3 targetPosition)
        {
            return (targetPosition + Offset, targetPosition + MiddleOffset, Rotation);
        }
    }
}
