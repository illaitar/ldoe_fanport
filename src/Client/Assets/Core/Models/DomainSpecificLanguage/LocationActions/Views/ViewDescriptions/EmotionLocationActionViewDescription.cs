// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.EmotionLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class EmotionLocationActionViewDescription : LocationActionViewDescriptionBase
    {
        // PORTED_RVA: 0x466a178
        public string RightHandIkPoint { get; }

        // PORTED_RVA: 0x466a180
        public EmotionLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            RightHandIkPoint = descrNode.GetString("right_hand_ik_point", string.Empty);
        }
    }
}
