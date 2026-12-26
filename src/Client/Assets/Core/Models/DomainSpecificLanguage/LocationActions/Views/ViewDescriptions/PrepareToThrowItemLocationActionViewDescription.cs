// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.PrepareToThrowItemLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class PrepareToThrowItemLocationActionViewDescription : LocationActionViewDescriptionBase
    {
        // PORTED_RVA: 0x466ca34
        public string TrajectoryPrefab { get; }

        // PORTED_RVA: 0x466ca3c
        public Vector3 TrajectoryStartingPoint { get; }

        // PORTED_RVA: 0x466ca48
        public PrepareToThrowItemLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            TrajectoryPrefab = descrNode.GetString("trajectory_prefab", string.Empty);
            TrajectoryStartingPoint = descrNode.GetVector3("trajectory_starting_point");
        }
    }
}
