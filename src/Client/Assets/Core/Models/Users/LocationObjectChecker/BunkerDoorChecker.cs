// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.BunkerDoorChecker
using System.Collections.Generic;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using I2.Loc;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class BunkerDoorChecker : LocationObjectCheckerBase
    {
        private const string UiNotifyDoorTerminalLock = "ui_notify_door_terminal_lock";

        // PORTED_RVA: 0x6051f60
        public BunkerDoorChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6051f64
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            string triggerId = target.GetProperty<IPrimitiveProperty<string>>("trigger_id").Value;
            if (CheckRequirements(context, owner, target, reasoner))
            {
                return !context.LocationModel.CheckTrigger(triggerId);
            }
            string closedNotify = target.GetProperty<IPrimitiveProperty<string>>("closed_notify").Value;
            SimpleNotify(reasoner, string.IsNullOrEmpty(closedNotify) ? UiNotifyDoorTerminalLock : closedNotify);
            return false;
        }

        // PORTED_RVA: 0x60526dc
        private static void SimpleNotify(IReasoner reasoner, string message)
        {
            Arguments.Arguments arguments = new Arguments.Arguments();
            arguments.AddString("message", LocalizationManager.GetTermTranslation(message, true, 0, true, false, null, null, true));
            arguments.AddString("type", "bad");
            reasoner.AddReason(1000, "simple_notify", arguments);
        }

        // PORTED_RVA: 0x6052224
        public bool CheckRequirements(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            string requirementId = target.GetProperty<IPrimitiveProperty<string>>("requirement_id").Value;
            string playerRequirementId = target.GetProperty<IPrimitiveProperty<string>>("player_requirement_id").Value;
            bool locationReqOk = string.IsNullOrEmpty(requirementId) || context.References.Requirements[requirementId].Requirement.Check(context.LocationModel);
            bool playerReqOk = string.IsNullOrEmpty(playerRequirementId) || context.References.Requirements[playerRequirementId].Requirement.Check(context.Player);
            return locationReqOk && playerReqOk;
        }
    }
}
