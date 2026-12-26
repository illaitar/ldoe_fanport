// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.CharacterZoomOutLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class CharacterZoomOutLocationActionViewDescription : LocationActionViewDescriptionBase
    {
        // PORTED_RVA: 0x4668f0c
        // PORTED_RVA: 0x4668f14
        public float HeightMultiplier { get; private set; }

        // PORTED_RVA: 0x4668f1c
        // PORTED_RVA: 0x4668f24
        public float ExitTime { get; private set; }

        // PORTED_RVA: 0x4668f2c
        public CharacterZoomOutLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            HeightMultiplier = descrNode.GetFloat("height_multiplier");
            ExitTime = descrNode.GetFloat("exit_time");
        }
    }
}
