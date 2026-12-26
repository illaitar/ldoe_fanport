// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.CharacterPlaySoundLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class CharacterPlaySoundLocationActionViewDescription : LocationActionViewDescriptionBase
    {
        // PORTED_RVA: 0x4668e44
        public string Sound { get; }

        // PORTED_RVA: 0x4668e4c
        public CharacterPlaySoundLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Sound = descrNode.GetString("sound", string.Empty);
        }
    }
}
