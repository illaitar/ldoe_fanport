// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.AnimationIndexLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class AnimationIndexLocationActionViewDescription : LocationActionViewDescriptionBase
    {
        // PORTED_RVA: 0x4667ff0
        public int AnimationIndex { get; }

        // PORTED_RVA: 0x4667ff8
        public string DragBoxUseAnimation { get; }

        // PORTED_RVA: 0x4668000
        public AnimationIndexLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            AnimationIndex = descrNode.GetInt("animation_index", 0);
            DragBoxUseAnimation = descrNode.GetString("drag_box_use_animation", string.Empty);
        }
    }
}
