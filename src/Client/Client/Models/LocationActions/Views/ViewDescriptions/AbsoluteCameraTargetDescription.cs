// PORTED_CLASS: Client.Models.LocationActions.Views.ViewDescriptions.AbsoluteCameraTargetDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Core.Models.Typed;
using Extensions;
using UnityEngine;

namespace Client.Models.LocationActions.Views.ViewDescriptions
{
    public sealed class AbsoluteCameraTargetDescription : TypedDescription, ICameraTargetDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x4c7506c
        public Vector3 Position { get; }
        // PORTED_RVA: 0x4c75078
        public Vector3 MiddlePosition { get; }
        // PORTED_RVA: 0x4c75084
        public Vector3 Rotation { get; }

        // PORTED_RVA: 0x4c75090
        public AbsoluteCameraTargetDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            Position = descrNode.GetVector3("position");
            MiddlePosition = descrNode.GetVector3("middle_position");
            Rotation = descrNode.GetVector3("rotation");
        }

        // PORTED_RVA: 0x4c7519c
        public (Vector3, Vector3, Vector3) GetInfo(Vector3 targetPosition)
        {
            return (Position, MiddlePosition, Rotation);
        }
    }
}
