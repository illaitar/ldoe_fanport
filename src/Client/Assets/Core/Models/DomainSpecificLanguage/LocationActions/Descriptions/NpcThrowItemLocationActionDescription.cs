// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.NpcThrowItemLocationActionDescription
using Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest;
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class NpcThrowItemLocationActionDescription : LocationActionDescriptionBase
    {
        public IPointOfInterest TargetPoint
        {
            // PORTED_RVA: 0x45dfb68
            get;
        }

        public bool FollowTargetPoint
        {
            // PORTED_RVA: 0x45dfb70
            get;
        }

        public string LocationObjectForThrowId
        {
            // PORTED_RVA: 0x45dfb78
            get;
        }

        public float PrepareThrowTime
        {
            // PORTED_RVA: 0x45dfb80
            get;
        }

        public float TimeToThrowRelease
        {
            // PORTED_RVA: 0x45dfb88
            get;
        }

        public float TimeToSneakThrowRelease
        {
            // PORTED_RVA: 0x45dfb90
            get;
        }

        public float TimeToThrowComplete
        {
            // PORTED_RVA: 0x45dfb98
            get;
        }

        public float SpeedCoeff
        {
            // PORTED_RVA: 0x45dfba0
            get;
        }

        public float MaxSneakThrowSqrDistance
        {
            // PORTED_RVA: 0x45dfba8
            get;
        }

        public bool AdjustOnLanding
        {
            // PORTED_RVA: 0x45dfbb0
            get;
        }

        public bool PhysicalFlight
        {
            // PORTED_RVA: 0x45dfbb8
            get;
        }

        // PORTED_RVA: 0x45dfbc0
        public NpcThrowItemLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            TargetPoint = BuildTypedDescription<IPointOfInterest>(descrNode.GetNode("target_point"));
            FollowTargetPoint = descrNode.GetBool("follow_target_point");
            LocationObjectForThrowId = descrNode.GetString("location_object_for_throw_id", string.Empty);
            PrepareThrowTime = descrNode.GetFloat("prepare_throw_time");
            TimeToThrowRelease = descrNode.GetFloat("time_to_throw_release");
            TimeToSneakThrowRelease = descrNode.GetFloat("time_to_sneak_throw_release");
            TimeToThrowComplete = descrNode.GetFloat("time_to_throw_complete");
            SpeedCoeff = descrNode.GetFloat("speed_coeff", 1f);
            MaxSneakThrowSqrDistance = descrNode.GetFloat("max_sneak_throw_sqr_distance", 1f);
            AdjustOnLanding = descrNode.GetBool("adjust_on_landing", true);
            PhysicalFlight = descrNode.GetBool("physical_flight", true);
        }
    }
}
