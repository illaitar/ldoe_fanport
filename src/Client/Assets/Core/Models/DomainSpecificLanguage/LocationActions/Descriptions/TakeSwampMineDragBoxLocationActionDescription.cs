// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.TakeSwampMineDragBoxLocationActionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class TakeSwampMineDragBoxLocationActionDescription : DelayLocationActionDescription
    {
        public string DragBoxId
        {
            // PORTED_RVA: 0x45e5bd8
            get;
        }

        // PORTED_RVA: 0x45e5be0
        public TakeSwampMineDragBoxLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            DragBoxId = descrNode.GetString("drag_box_id");
        }
    }
}
