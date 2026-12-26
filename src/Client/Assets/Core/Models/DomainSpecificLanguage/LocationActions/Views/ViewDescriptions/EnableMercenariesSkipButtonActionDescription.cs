// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.EnableMercenariesSkipButtonActionDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class EnableMercenariesSkipButtonActionDescription : LocationActionViewDescriptionBase
    {
        public bool State;

        // PORTED_RVA: 0x466a220
        public EnableMercenariesSkipButtonActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            State = descrNode.GetBool("state");
        }
    }
}
