// PORTED_CLASS: Assets.Core.Models.Builder.Building.DragBoxOpenWorkbenchBuilding
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Entity;
using Assets.Core.Models.TsNow;
using Extensions;

namespace Assets.Core.Models.Builder.Building
{
    public class DragBoxOpenWorkbenchBuilding : WorkbenchFurnitureBuilding
    {
        private string _lastDragBox;

        // PORTED_RVA: 0x5eeb138
        public string LastDragBox => _lastDragBox;

        // PORTED_RVA: 0x5eeb140
        public DragBoxOpenWorkbenchBuilding(string id, EntityContext context, WorkbenchFurnitureBuildingDescription description, ITsNow tsNow, IDictionary<string, object> initNode)
            : base(id, context, description, tsNow, initNode)
        {
            _lastDragBox = initNode.GetString("last_drag_box", string.Empty);
        }

        // PORTED_RVA: 0x5eeb890
        public void SetLastDragBox(string lastDragBox)
        {
            _lastDragBox = lastDragBox;
            CallChanged();
        }

        // PORTED_RVA: 0x5eeb8f4
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            SerializeWorkbenchFurniture(writer);
            writer.NextValue();
            writer.WriteKeyValue("last_drag_box", _lastDragBox);
            writer.WriteDictionaryEnd();
        }
    }
}
