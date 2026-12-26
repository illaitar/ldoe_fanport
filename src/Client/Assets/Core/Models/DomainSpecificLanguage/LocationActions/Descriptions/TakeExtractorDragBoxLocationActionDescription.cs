// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.TakeExtractorDragBoxLocationActionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class TakeExtractorDragBoxLocationActionDescription : DelayLocationActionDescription
    {
        public List<string> DragBoxesList
        {
            // PORTED_RVA: 0x45e5b50
            get;
        }

        // PORTED_RVA: 0x45e5b58
        public TakeExtractorDragBoxLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            DragBoxesList = descrNode.GetStringList("drag_boxes_list");
        }
    }
}
