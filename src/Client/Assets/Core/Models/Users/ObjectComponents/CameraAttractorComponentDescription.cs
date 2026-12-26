// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.CameraAttractorComponentDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public class CameraAttractorComponentDescription : ObjectComponentDescription
    {
        // PORTED_RVA: 0x5fae414
        public string ActivationTrigger { get; }

        // PORTED_RVA: 0x5fae41c
        public IRequirement Requirement { get; }

        // PORTED_RVA: 0x5fae424
        public bool UseCustomTimerForRequirementChecks { get; }

        // PORTED_RVA: 0x5fae42c
        public float TimeIntervalBetweenRequirementChecks { get; }

        // PORTED_RVA: 0x5fae434
        public float CameraDistanceMin { get; }

        // PORTED_RVA: 0x5fae43c
        public float CameraHeightAdditional { get; }

        // PORTED_RVA: 0x5fae444
        public float CameraUnfollowSpeedModifier { get; }

        // PORTED_RVA: 0x5fae44c
        public float CameraBlend { get; }

        // PORTED_RVA: 0x5fae454
        public float CameraFollowSpeedModifier { get; }

        // PORTED_RVA: 0x5fae45c
        public bool UseSmoothDistanceReductionToTarget { get; }

        // PORTED_RVA: 0x5fae464
        public bool UseTargetPositionForCameraHeight { get; }

        // PORTED_RVA: 0x5fae46c
        public bool UseTargetTransformFollow { get; }

        // PORTED_RVA: 0x5fae474
        public bool FocusOnObject { get; }

        // PORTED_RVA: 0x5fae47c
        public CameraAttractorComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ActivationTrigger = descrNode.GetString("activation_trigger", string.Empty);
            Requirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("requirement"));
            UseCustomTimerForRequirementChecks = descrNode.GetBool("use_custom_timer_for_requirement_checks", false);
            TimeIntervalBetweenRequirementChecks = descrNode.GetFloat("time_interval_between_requirement_checks", 1f);
            CameraDistanceMin = descrNode.GetFloat("camera_distance_min", 0f);
            CameraHeightAdditional = descrNode.GetFloat("camera_height_additional", 0f);
            CameraUnfollowSpeedModifier = descrNode.GetFloat("camera_unfollow_speed_modifier", 0f);
            CameraBlend = descrNode.GetFloat("camera_blend", 0f);
            CameraFollowSpeedModifier = descrNode.GetFloat("camera_follow_speed_modifier", 0f);
            UseSmoothDistanceReductionToTarget = descrNode.GetBool("use_smooth_distance_reduction_to_target", false);
            UseTargetPositionForCameraHeight = descrNode.GetBool("use_target_position_for_camera_height", false);
            UseTargetTransformFollow = descrNode.GetBool("use_target_transform_follow", true);
            FocusOnObject = descrNode.GetBool("focus_on_object", false);
        }

        // PORTED_RVA: 0x5fae79c
        public override void SetData(LocationModel locationModel, LocationObjectModel objectModel, IDictionary<string, object> itemNode)
        {
        }

        // PORTED_RVA: 0x5fae7a0
        public override void ClearData(LocationModel locationModel, LocationObjectModel objectModel)
        {
        }
    }
}
