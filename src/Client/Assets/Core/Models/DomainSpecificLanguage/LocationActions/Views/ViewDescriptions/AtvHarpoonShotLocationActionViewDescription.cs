// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.AtvHarpoonShotLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    internal class AtvHarpoonShotLocationActionViewDescription : AtvHarpoonSelectorAssociatedLocationActionViewDescription
    {
        // PORTED_RVA: 0x4668554
        public string ShotSound { get; }

        // PORTED_RVA: 0x466855c
        public string WinchSound { get; }

        // PORTED_RVA: 0x4668564
        public string UnachievableMessage { get; }

        // PORTED_RVA: 0x466856c
        public AtvHarpoonShotLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ShotSound = descrNode.GetString("shoot_sound", string.Empty);
            WinchSound = descrNode.GetString("winch_sound", string.Empty);
            UnachievableMessage = descrNode.GetString("message", string.Empty);
        }
    }
}
