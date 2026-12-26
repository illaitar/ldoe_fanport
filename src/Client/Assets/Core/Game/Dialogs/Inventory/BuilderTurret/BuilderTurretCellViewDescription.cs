// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.BuilderTurret.BuilderTurretCellViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.Inventory.BuilderTurret
{
    public class BuilderTurretCellViewDescription
    {
        public string ActionId { get; private set; }
        public int InventoryIndex { get; private set; }
        public int InvetoryCell { get; private set; }

        // PORTED_RVA: 0x5153274
        public BuilderTurretCellViewDescription(IDictionary<string, object> descrNode)
        {
            ActionId = descrNode.GetString("action_id", string.Empty);
            InventoryIndex = descrNode.GetInt("inventory_index", 0);
            InvetoryCell = descrNode.GetInt("invetory_cell", 0);
        }
    }
}
