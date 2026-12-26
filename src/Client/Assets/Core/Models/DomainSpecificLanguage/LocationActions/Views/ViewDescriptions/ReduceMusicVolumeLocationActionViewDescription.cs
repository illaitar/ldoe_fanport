// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.ReduceMusicVolumeLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class ReduceMusicVolumeLocationActionViewDescription : LocationActionViewDescriptionBase
    {
        // PORTED_RVA: 0x466cf7c
        public float ZeroVolumeDistance { get; }

        // PORTED_RVA: 0x466cf84
        public float MaxVolumeDistance { get; }

        // PORTED_RVA: 0x466cf8c
        public float FadeTime { get; }

        // PORTED_RVA: 0x466cf94
        public ReduceMusicVolumeLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ZeroVolumeDistance = descrNode.GetFloat("zero_volume_distance", 0.2f);
            MaxVolumeDistance = descrNode.GetFloat("max_volume_distance", 5f);
            FadeTime = descrNode.GetFloat("fade_time", 0.2f);
        }
    }
}
