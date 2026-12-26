// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.UnlockPriceChecker
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Price;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Unlock;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using I2.Loc;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class UnlockPriceChecker : LocationObjectCheckerBase
    {
        private const string _uiLockedTerm = "ui_locked";
        private const string _requiredToolReason = "required_tool";
        private const string _toolArgument = "tool";
        private const int _requiredToolPriority = 1000;

        // PORTED_RVA: 0x6069b18
        public UnlockPriceChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6069b1c
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            UnlockModel unlockModel = target.GetProperty<UnlockModel>("unlock");
            if (unlockModel.IsUnlocked)
            {
                return true;
            }
            if (unlockModel.GetCurrentLockModel().Description is SimpleLockDescription simpleLockDescription)
            {
                Arguments.Arguments arguments = Arguments.Arguments.GetFromPool();
                arguments.AddEntity("loot", (IEntity)target);
                arguments.AddEntity("player", context.Player);
                arguments.AddEntity("location", context.LocationModel);
                if (simpleLockDescription.UnlockPrice.Check(context.LocationModel, arguments, 1))
                {
                    arguments.Release();
                    return true;
                }
                if (simpleLockDescription.UnlockPrice.TryGetMissingStackId(context.LocationModel, arguments, out string missingStackId))
                {
                    Arguments.Arguments reasonArgs = new Arguments.Arguments();
                    reasonArgs.AddString(_toolArgument, missingStackId);
                    reasoner.AddReason(_requiredToolPriority, _requiredToolReason, reasonArgs);
                }
                else
                {
                    AddSimpleNotificationToReasoner(reasoner, LocalizationManager.GetTermTranslation(_uiLockedTerm, true, 0, true, false, null, null, true), 1000, "bad");
                }
                arguments.Release();
                return false;
            }
            return true;
        }
    }
}
