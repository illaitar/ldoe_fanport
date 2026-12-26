// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.OpportunityToOpenChestChecker
using System.Collections.Generic;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Unlock;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using I2.Loc;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class OpportunityToOpenChestChecker : LocationObjectCheckerBase
    {
        private const string UiLockedStr = "ui_locked";

        // PORTED_RVA: 0x60623d0
        public OpportunityToOpenChestChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x60623d4
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            UnlockModel unlock = target.GetProperty<UnlockModel>("unlock");
            if (unlock.IsUnlocked)
            {
                return true;
            }
            ILockModel currentLock = unlock.GetCurrentLockModel();
            Arguments.Arguments arguments = new Arguments.Arguments();
            arguments.AddEntity("loot", (IEntity)target);
            arguments.AddEntity("player", context.Player);
            arguments.AddEntity("location", context.LocationModel);
            if (currentLock.Description.UnlockRequirement.Check(context.LocationModel, arguments))
            {
                return true;
            }
            Arguments.Arguments speechArgs = new Arguments.Arguments();
            speechArgs.AddString("speech", LocalizationManager.GetTermTranslation(UiLockedStr, true, 0, true, false, null, null, true));
            speechArgs.AddString("type", "neutral");
            speechArgs.AddLong("duration", 3L);
            speechArgs.AddObject("speaker", owner);
            reasoner.AddReason(1000, "simple_speech", speechArgs);
            return false;
        }
    }
}
