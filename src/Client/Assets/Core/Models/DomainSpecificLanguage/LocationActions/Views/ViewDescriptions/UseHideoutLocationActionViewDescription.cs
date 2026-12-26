// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.UseHideoutLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class UseHideoutLocationActionViewDescription : LocationActionViewDescriptionBase
    {
        // PORTED_RVA: 0x466ee28
        public string Sound { get; }

        // PORTED_RVA: 0x466ee30
        public string EnterAnimation { get; }

        // PORTED_RVA: 0x466ee38
        public string ExitAnimation { get; }

        // PORTED_RVA: 0x466ee40
        public UseHideoutLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Sound = descrNode.GetString("sound", string.Empty);
            EnterAnimation = descrNode.GetString("enter_animation", string.Empty);
            ExitAnimation = descrNode.GetString("exit_animation", string.Empty);
        }
    }
}
