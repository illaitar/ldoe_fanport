// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.ZombieSpawnPointChecker
using System.Collections.Generic;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Content;
using Assets.Core.Models.DecorObjects.Views;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;
using I2.Loc;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class ZombieSpawnPointChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x606ec4c
        public ZombieSpawnPointChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x606ec50
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            string contentId = target.GetProperty<IPrimitiveProperty<string>>("content_id").Value;
            ContentView contentView = context.References.ContentViews[contentId];
            IActionDescription action = context.References.Actions[contentView.ParamsNode.GetString("action_id", "")];
            string viewId = target.GetProperty<IPrimitiveProperty<string>>("view_id").Value;
            LocationDecorObjectView decorView = context.References.LocationDecorObjectViews[viewId];
            Arguments.Arguments arguments = new Arguments.Arguments();
            arguments.AddEntity("location", context.LocationModel);
            if (context.LocationModel.CheckTrigger(decorView.TriggerId))
            {
                return false;
            }
            if (action.Check(context.Player, arguments))
            {
                return true;
            }
            string requiredStackId = contentView.ParamsNode.GetString("required_stack_id", "");
            InventoryStackView stackView = context.References.InventoryStackViews[requiredStackId];
            string message = string.Format(
                LocalizationManager.GetTermTranslation("ui_notify_required_tool", true, 0, true, false, null, null, true),
                LocalizationManager.GetTermTranslation(stackView.Name, true, 0, true, false, null, null, true));
            AddSimpleNotificationToReasoner(reasoner, message, 100, "bad");
            return false;
        }
    }
}
