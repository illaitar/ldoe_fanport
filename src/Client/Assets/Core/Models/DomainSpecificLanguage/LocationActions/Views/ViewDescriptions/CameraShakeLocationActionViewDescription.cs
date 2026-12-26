// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.CameraShakeLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class CameraShakeLocationActionViewDescription : LocationActionViewDescriptionBase
    {
        public readonly float Power;
        public readonly float Amplitude;
        public readonly float Frequency;
        public readonly float Duration;

        // PORTED_RVA: 0x46689cc
        public CameraShakeLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Power = descrNode.GetFloat("power", 1f);
            Amplitude = descrNode.GetFloat("amplitude", 0.15f);
            Frequency = descrNode.GetFloat("frequency", 10f);
            Duration = descrNode.GetFloat("duration", 1f);
        }
    }
}
