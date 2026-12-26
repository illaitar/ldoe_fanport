// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.PlaceCharacterLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class PlaceCharacterLocationActionViewDescription : LocationActionViewDescriptionBase
    {
        // PORTED_RVA: 0x466c128
        public string PlaceSound { get; }

        // PORTED_RVA: 0x466c130
        public PlaceCharacterLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            PlaceSound = descrNode.GetString("place_sound", string.Empty);
        }
    }
}
