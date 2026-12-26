// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.BikeLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class BikeLocationActionViewDescription : LocationActionViewDescriptionBase
    {
        // PORTED_RVA: 0x46687d0
        public float WheelCentringTime { get; }

        // PORTED_RVA: 0x46687d8
        public float StartWheelAngle { get; }

        // PORTED_RVA: 0x46687e0
        public float Distance { get; }

        // PORTED_RVA: 0x46687e8
        public BikeLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            WheelCentringTime = descrNode.GetFloat("wheel_centring_time");
            StartWheelAngle = descrNode.GetFloat("start_wheel_angle");
            Distance = descrNode.GetFloat("distance", 0.6f);
        }
    }
}
