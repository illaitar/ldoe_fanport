// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.UseAcidBathChecker
using System.Collections.Generic;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class UseAcidBathChecker : LocationObjectCheckerBase
    {
        protected const string BusyUseStr = "ui_acid_bath_busy_use";
        protected const string NeedLootStr = "ui_acid_bath_finished_use";
        private readonly string _inventories;

        protected virtual string SimpleUseStr
        {
            // PORTED_RVA: 0x606a108
            get => "ui_acid_bath_simple_use";
        }

        // PORTED_RVA: 0x606a148
        public UseAcidBathChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _inventories = descrNode.GetString("inventories", "inventories");
        }

        // PORTED_RVA: 0x606a1c8
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            CharacterModel character = (CharacterModel)owner;
            if (character.DragBox.InventoryParts[0].Cells[0].IsEmpty())
            {
                return true;
            }
            WorkbenchFurnitureBuilding building = (WorkbenchFurnitureBuilding)target;
            return building.Workbench.InputInventories.InventoryParts[0].Cells[0].IsEmpty();
        }
    }
}
