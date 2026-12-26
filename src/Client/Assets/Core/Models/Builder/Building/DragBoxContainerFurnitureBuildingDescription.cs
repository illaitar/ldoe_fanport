// PORTED_CLASS: Assets.Core.Models.Builder.Building.DragBoxContainerFurnitureBuildingDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Builder.Building
{
    public class DragBoxContainerFurnitureBuildingDescription : ContainerFurnitureBuildingDescription
    {
        // PORTED_RVA: 0x5eeaefc
        public string SetBoxSound { get; private set; }

        // PORTED_RVA: 0x5eeaf14
        public string ProcessingSound { get; private set; }

        // PORTED_RVA: 0x5eeaf2c
        public string TakeBoxSound { get; private set; }

        // PORTED_RVA: 0x5eeaf44
        public HashSet<string> PossibleDragBoxes { get; private set; }

        // PORTED_RVA: 0x5eeaf5c
        public HashSet<string> DragBoxTagFilter { get; private set; }

        // PORTED_RVA: 0x5eeaf74
        public float InventoryFillStateViewModifier { get; private set; }

        // PORTED_RVA: 0x5eeaf84
        public DragBoxContainerFurnitureBuildingDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            SetBoxSound = descrNode.GetString("set_box_sound", string.Empty);
            ProcessingSound = descrNode.GetString("processing_sound", string.Empty);
            TakeBoxSound = descrNode.GetString("take_box_sound", string.Empty);
            PossibleDragBoxes = descrNode.GetHashSetString("possible_drag_boxes");
            DragBoxTagFilter = descrNode.GetHashSetString("drag_box_tag_filter");
            InventoryFillStateViewModifier = descrNode.GetFloat("inventory_fill_state_view_modifier", 1f);
        }
    }
}
