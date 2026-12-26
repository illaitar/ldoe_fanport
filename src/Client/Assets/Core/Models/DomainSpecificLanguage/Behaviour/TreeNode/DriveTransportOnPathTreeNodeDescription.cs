// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.DriveTransportOnPathTreeNodeDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class DriveTransportOnPathTreeNodeDescription : BehaviourTreeNodeDescription<DriveTransportOnPathTreeNode>
    {
        // PORTED_RVA: 0x4687cf4
        public List<IPointOfInterest> PathPoints { get; }

        // PORTED_RVA: 0x4687cfc
        public bool MoveOnCycle { get; }

        // PORTED_RVA: 0x4687d04
        public float ReachPointDistance { get; }

        // PORTED_RVA: 0x4687d0c
        public float MinAcceleration { get; }

        // PORTED_RVA: 0x4687d14
        public float DistanceFactorAcceleration { get; }

        // PORTED_RVA: 0x4687d1c
        public double AngleFactorAcceleration { get; }

        // PORTED_RVA: 0x4687d24
        public string CurrentDriveTargetIndexVariableName { get; }

        // PORTED_RVA: 0x4687d2c
        public DriveTransportOnPathTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            PathPoints = new List<IPointOfInterest>();
            foreach (IDictionary<string, object> node in descrNode.GetNodeList("path_points"))
            {
                PathPoints.Add(BuildTypedDescription<IPointOfInterest>(node));
            }

            MoveOnCycle = descrNode.GetBool("move_on_cycle", false);
            ReachPointDistance = descrNode.GetFloat("reach_point_distance", 2f);
            MinAcceleration = descrNode.GetFloat("min_acceleration", 0.1f);
            DistanceFactorAcceleration = descrNode.GetFloat("distance_factor_acceleration", 0.17f);
            AngleFactorAcceleration = descrNode.GetFloat("angle_factor_acceleration", 3f);
            CurrentDriveTargetIndexVariableName = descrNode.GetString("current_drive_target_index_variable_name", "");
        }
    }
}
