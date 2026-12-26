// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.AudioLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class AudioLocationActionViewDescription : SimpleLocationActionViewDescription
    {
        // PORTED_RVA: 0x4668728
        public string AudioId { get; }

        // PORTED_RVA: 0x4668730
        public AudioLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            AudioId = descrNode.GetString("audio_id", "sounds_interface_main_click");
        }
    }
}
