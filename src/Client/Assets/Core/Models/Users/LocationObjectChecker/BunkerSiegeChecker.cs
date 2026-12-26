// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.BunkerSiegeChecker
using System.Collections.Generic;
using Assets.Any;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using I2.Loc;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class BunkerSiegeChecker : LocationObjectCheckerBase
    {
        private string _destructTool;
        private const string _uiNotifyRequiredTool = "ui_notify_required_tool";
        private const string _breakWallsNotifyDialog = "break_walls_notify_dialog";
        private const string UINotifyDoorTerminalLock = "ui_notify_door_terminal_lock";

        // PORTED_RVA: 0x6052cb0
        public BunkerSiegeChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6052cb4
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            _destructTool = target.GetProperty<IPrimitiveProperty<string>>("destruct_tool").Value;
            CharacterModel character = (CharacterModel)owner;
            if (!FindTool(_destructTool, character, out _, out _))
            {
                if (string.IsNullOrEmpty(_destructTool))
                {
                    SimpleNotify(reasoner, _breakWallsNotifyDialog);
                }
                else
                {
                    InventoryStackView stackView = context.References.InventoryStackViews[_destructTool];
                    string message = string.Format(
                        LocalizationManager.GetTermTranslation(_uiNotifyRequiredTool, true, 0, true, false, null, null, true),
                        LocalizationManager.GetTermTranslation(stackView.Name, true, 0, true, false, null, null, true));
                    SimpleLocalizedNotify(reasoner, message);
                }
                return false;
            }
            string triggerId = target.GetProperty<IPrimitiveProperty<string>>("trigger_id").Value;
            if (context.LocationModel.CheckTrigger(triggerId))
            {
                return false;
            }
            string requirementId = target.GetProperty<IPrimitiveProperty<string>>("requirement_id").Value;
            if (!string.IsNullOrEmpty(requirementId) && !context.References.Requirements[requirementId].Requirement.Check(context.LocationModel))
            {
                SimpleNotify(reasoner, UINotifyDoorTerminalLock);
                return false;
            }
            return !character.States["busy"].Activated;
        }

        // PORTED_RVA: 0x6053bc8
        private void SimpleNotify(IReasoner reasoner, string message)
        {
            SimpleLocalizedNotify(reasoner, LocalizationManager.GetTermTranslation(message, true, 0, true, false, null, null, true));
        }

        // PORTED_RVA: 0x6053c5c
        private void SimpleLocalizedNotify(IReasoner reasoner, string message)
        {
            Arguments.Arguments arguments = new Arguments.Arguments();
            arguments.AddString("message", message);
            arguments.AddString("type", "bad");
            reasoner.AddReason(1000, "simple_notify", arguments);
        }

        // PORTED_RVA: 0x6053424
        private bool FindTool(string id, CharacterModel character, out IInventoryStack toolStack, out IInventoryCell toolCell)
        {
            toolStack = null;
            toolCell = null;
            if (string.IsNullOrEmpty(id))
            {
                return false;
            }
            MergeEnumerable<IInventory> inventories = new MergeEnumerable<IInventory>(character.Equip.InventoryParts, character.Inventories.InventoryParts);
            foreach (IInventory inventory in inventories)
            {
                foreach (IInventoryCell cell in inventory.Cells)
                {
                    if (!cell.IsEmpty() && cell.Stack.Id == id)
                    {
                        toolStack = cell.Stack;
                        toolCell = cell;
                        return true;
                    }
                }
            }
            return false;
        }
    }
}
