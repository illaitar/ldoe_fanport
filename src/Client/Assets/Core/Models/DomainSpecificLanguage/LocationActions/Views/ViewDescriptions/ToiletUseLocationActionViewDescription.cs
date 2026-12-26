// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.ToiletUseLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class ToiletUseLocationActionViewDescription : LocationActionViewDescriptionBase
    {
        // PORTED_RVA: 0x466eaa8
        public float Distance { get; }

        // PORTED_RVA: 0x466eab0
        public string DoorSound { get; }

        // PORTED_RVA: 0x466eab8
        public ToiletUseLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Distance = descrNode.GetFloat("distance", 1.4f);
            DoorSound = descrNode.GetString("door_sound", string.Empty);
        }
    }
}
