// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.HasConcreteDropDragBoxChecker
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class HasConcreteDropDragBoxChecker : LocationObjectCheckerBase
    {
        private readonly string _dragBoxId;

        // PORTED_RVA: 0x605b08c
        public HasConcreteDropDragBoxChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _dragBoxId = descrNode.GetString("drag_box_id", "");
        }

        // PORTED_RVA: 0x605b128
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            IInventoryCell cell = ((CharacterModel)owner).DragBox.InventoryParts[0].Cells[0];
            if (cell.IsEmpty())
            {
                return false;
            }
            return cell.Stack.Id == _dragBoxId;
        }
    }
}
