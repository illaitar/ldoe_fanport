// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.PathToPointOfInterestLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class PathToPointOfInterestLocationActionDescription : LocationActionDescriptionBase
    {
        public string Point
        {
            // PORTED_RVA: 0x45e0280
            get;
        }

        public bool RaycastMove
        {
            // PORTED_RVA: 0x45e0288
            get;
        }

        public string[] RaycastLayers
        {
            // PORTED_RVA: 0x45e0290
            get;
        }

        public float TeleportHeight
        {
            // PORTED_RVA: 0x45e0298
            get;
        }

        public float StairsTeleportHeightThreshold
        {
            // PORTED_RVA: 0x45e02a0
            get;
        }

        public float SphereCastRadius
        {
            // PORTED_RVA: 0x45e02a8
            get;
        }

        public float NavmeshPathDistanceThreshold
        {
            // PORTED_RVA: 0x45e02b0
            get;
        }

        // PORTED_RVA: 0x45e02b8
        public PathToPointOfInterestLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Point = descrNode.GetString("point", string.Empty);
            RaycastMove = descrNode.GetBool("raycast_move");
            RaycastLayers = descrNode.GetStringList("raycast_layers").ToArray();
            TeleportHeight = descrNode.GetFloat("teleport_height");
            StairsTeleportHeightThreshold = descrNode.GetFloat("stairs_teleport_height_threshold", 0.1f);
            SphereCastRadius = descrNode.GetFloat("sphere_cast_radius", 0.5f);
            NavmeshPathDistanceThreshold = descrNode.GetFloat("navmesh_path_distance_threshold", 10f);
        }
    }
}
