// PORTED_CLASS: Assets.Core.Manager.LocalCommands.PetsActionSkipLocalCommand
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Extensions;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.Entity;

namespace Assets.Core.Manager.LocalCommands
{
    public class PetsActionSkipLocalCommand : ActionLocalCommand
    {
        private readonly string _workbenchId;
        private readonly int _inventoryIndex;
        private readonly int _inventoryCell;

        // PORTED_RVA: 0x585d804
        public override string Type => "pets_skip_local_command";

        // PORTED_RVA: 0x585d844
        public PetsActionSkipLocalCommand(GameManager manager, IDictionary<string, object> initNode) : base(manager, initNode)
        {
            _workbenchId = initNode.GetString("workbench", "");
            _inventoryIndex = initNode.GetInt("inventory_index", 0);
            _inventoryCell = initNode.GetInt("inventory_cell", 0);
        }

        // PORTED_RVA: 0x585d944
        public PetsActionSkipLocalCommand(IEntity entity, string actionDescriptionId, string workbenchId, int inventoryIndex, int inventoryCell) : base(entity, actionDescriptionId)
        {
            _workbenchId = workbenchId;
            _inventoryIndex = inventoryIndex;
            _inventoryCell = inventoryCell;
        }

        // PORTED_RVA: 0x585d99c
        protected override void OnExecute()
        {
            GetDogsEnclosureWorkbenchOnLocation(_workbenchId)?.SkipChildPetTime(_inventoryIndex, _inventoryCell);
        }

        // PORTED_RVA: 0x585d9c8
        private PetWorkbench GetDogsEnclosureWorkbenchOnLocation(string workbenchLocation)
        {
            if (Manager == null)
            {
                return null;
            }
            IFurnitureBuilding furnitureBuilding = Manager.LocationsManager.GetLocation("home", 0).BuilderModel.Furnitures.FirstOrDefault(building => building.Id == workbenchLocation && building is WorkbenchFurnitureBuilding);
            if (furnitureBuilding == null)
            {
                return null;
            }
            return (PetWorkbench)((WorkbenchFurnitureBuilding)furnitureBuilding).Workbench;
        }

        // PORTED_RVA: 0x585dc3c
        protected override void OnSerialize(ISerializeWriter writer)
        {
            base.OnSerialize(writer);
            writer.NextValue();
            writer.WriteKeyValue("workbench", _workbenchId);
            writer.NextValue();
            writer.WriteKeyValue("inventory_index", _inventoryIndex);
            writer.NextValue();
            writer.WriteKeyValue("inventory_cell", _inventoryCell);
        }
    }
}
