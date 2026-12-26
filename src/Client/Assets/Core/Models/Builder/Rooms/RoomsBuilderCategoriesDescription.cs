// PORTED_CLASS: Assets.Core.Models.Builder.Rooms.RoomsBuilderCategoriesDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Builder.Rooms
{
    public class RoomsBuilderCategoriesDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x5ebd3b0
        public float BorderHeight { get; }

        // PORTED_RVA: 0x5ebd3b8
        public float MarkHeight { get; }

        // PORTED_RVA: 0x5ebd3c0
        public RoomsBuilderCategoriesDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            BorderHeight = descrNode.GetFloat("border_height", 0f);
            MarkHeight = descrNode.GetFloat("mark_height", 0f);
        }
    }
}
