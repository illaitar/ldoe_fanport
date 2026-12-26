// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.AddDragBoxStackToInventoryChecker
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class AddDragBoxStackToInventoryChecker : LocationObjectCheckerBase
    {
        private readonly string _inventories;

        // PORTED_RVA: 0x604de70
        public AddDragBoxStackToInventoryChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _inventories = descrNode.GetString("inventories", "inventories");
        }

        // PORTED_RVA: 0x604def4
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            CharacterModel character = (CharacterModel)owner;
            IInventoryCell cell = character.DragBox.InventoryParts[0].Cells[0];
            if (cell.IsEmpty())
            {
                return false;
            }
            return target.GetProperty<Inventories>(_inventories).CheckAddStack(cell.Stack);
        }
    }
}
