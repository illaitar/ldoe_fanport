// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.UseRecycleWorkbenchChecker
using System.Collections.Generic;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using I2.Loc;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class UseRecycleWorkbenchChecker : UseCollectionChecker
    {
        private const string IncorrectType = "ui_recycle_workbench_incorrect_type";
        private const string IsFull = "ui_workbench_is_full";

        // PORTED_RVA: 0x606cadc
        public UseRecycleWorkbenchChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x606cae0
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            CharacterModel character = (CharacterModel)owner;
            IInventories inputInventories = target.GetProperty<IWorkbench>("workbench").InputInventories;
            if (character.DragBox.IsEmpty())
            {
                return false;
            }
            TagInventoryCell inputCell = (TagInventoryCell)inputInventories.InventoryParts[0].Cells[0];
            IInventoryCell dragBoxCell = character.DragBox.InventoryParts[0].Cells[0];
            if (!inputCell.IsEmpty())
            {
                SimpleNotify(reasoner, IsFull);
                return false;
            }
            if (inputCell.Check(dragBoxCell.Stack))
            {
                return true;
            }
            SimpleNotify(reasoner, IncorrectType);
            return false;
        }

        // PORTED_RVA: 0x606d03c
        private static void SimpleNotify(IReasoner reasoner, string message)
        {
            Arguments.Arguments arguments = new Arguments.Arguments();
            arguments.AddString("message", LocalizationManager.GetTermTranslation(message, true, 0, true, false, null, null, true));
            arguments.AddString("type", "bad");
            reasoner.AddReason(1000, "simple_notify", arguments);
        }
    }
}
