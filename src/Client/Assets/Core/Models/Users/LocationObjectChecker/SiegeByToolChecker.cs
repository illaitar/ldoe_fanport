// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.SiegeByToolChecker
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using Assets.Core.Models.Users.Reasoner;
using I2.Loc;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class SiegeByToolChecker : LocationObjectCheckerBase
    {
        private const string _uiNotifyRequiredTool = "ui_notify_required_tool";
        private const string _breakWallsNotifyDialog = "break_walls_notify_dialog";

        // PORTED_RVA: 0x6065738
        public SiegeByToolChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x606573c
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            ObjectDestructToolsComponentDescription destructTools = ((LocationObjectModel)target).Description.Components.Get<ObjectDestructToolsComponentDescription>("destruct_tools");
            CharacterModel characterModel = (CharacterModel)owner;
            if (destructTools.FindTool(characterModel, out IInventoryStack _, out IInventoryCell _))
            {
                return !characterModel.States["busy"].Activated;
            }
            if (destructTools.DestructTools.Count > 0)
            {
                InventoryStackView stackView = context.References.InventoryStackViews[destructTools.DestructTools.Keys.First()];
                string message = string.Format(
                    LocalizationManager.GetTermTranslation(_uiNotifyRequiredTool, true, 0, true, false, null, null, true),
                    LocalizationManager.GetTermTranslation(stackView.Name, true, 0, true, false, null, null, true));
                AddSimpleNotificationToReasoner(reasoner, message, 1000, "bad");
            }
            else
            {
                SimpleNotify(reasoner, _breakWallsNotifyDialog);
            }
            return false;
        }

        // PORTED_RVA: 0x6065b28
        private void SimpleNotify(IReasoner reasoner, string message)
        {
            AddSimpleNotificationToReasoner(reasoner, LocalizationManager.GetTermTranslation(message, true, 0, true, false, null, null, true), 100, "bad");
        }
    }
}
