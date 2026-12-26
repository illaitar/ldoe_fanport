// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.SlotMachineLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Client.Models.LocationActions.Views.ViewDescriptions;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public sealed class SlotMachineLocationActionViewDescription : SimpleLocationActionViewDescription
    {
        // PORTED_RVA: 0x466dac8
        public string ContentId { get; }

        // PORTED_RVA: 0x466dad0
        public ICameraTargetDescription CameraTarget { get; }

        // PORTED_RVA: 0x466dad8
        public string CurvesForMoveAddressable { get; }

        // PORTED_RVA: 0x466dae0
        public float TargetShadowDistance { get; }

        // PORTED_RVA: 0x466dae8
        public float ShadowAnimationDelay { get; }

        // PORTED_RVA: 0x466daf0
        public SlotMachineLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ContentId = descrNode.GetString("content_id", string.Empty);
            CameraTarget = BuildTypedDescription<ICameraTargetDescription>(descrNode.GetNode("camera_target"));
            CurvesForMoveAddressable = descrNode.GetString("curves_for_move_addressable", string.Empty);
            TargetShadowDistance = descrNode.GetFloat("target_shadow_distance");
            ShadowAnimationDelay = descrNode.GetFloat("shadow_animation_delay", 0.5f);
        }
    }
}
