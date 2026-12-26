// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.EnableMercenariesUIActionDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class EnableMercenariesUIActionDescription : LocationActionViewDescriptionBase
    {
        public bool State;
        public float Delay;
        public float Duration;

        // PORTED_RVA: 0x466a2a0
        public EnableMercenariesUIActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            State = descrNode.GetBool("state");
            Delay = descrNode.GetFloat("delay");
            Duration = descrNode.GetFloat("duration");
        }
    }
}
