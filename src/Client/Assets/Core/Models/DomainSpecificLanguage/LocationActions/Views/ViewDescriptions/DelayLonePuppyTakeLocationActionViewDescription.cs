// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.DelayLonePuppyTakeLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class DelayLonePuppyTakeLocationActionViewDescription : SimpleLocationActionViewDescription
    {
        // PORTED_RVA: 0x466a028
        public string TakePuppyString { get; }

        // PORTED_RVA: 0x466a030
        public DelayLonePuppyTakeLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            TakePuppyString = descrNode.GetString("take_puppy_string", string.Empty);
        }
    }
}
