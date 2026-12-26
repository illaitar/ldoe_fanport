// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.NotifyPerkGradeChecker
using System.Collections.Generic;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;
using I2.Loc;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class NotifyPerkGradeChecker : PerkGradeChecker
    {
        private readonly string _gradeNotification;

        // PORTED_RVA: 0x605f01c
        public NotifyPerkGradeChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _gradeNotification = descrNode.GetString("grade_notification", "");
        }

        // PORTED_RVA: 0x605f184
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            bool result = base.OnCheck(context, owner, target, reasoner);
            if (!result)
            {
                string message = string.Format(LocalizationManager.GetTermTranslation(_gradeNotification, true, 0, true, false, null, null, true), LockPerkGrade(context, owner, target));
                AddSimpleNotificationToReasoner(reasoner, message, 100, "bad");
            }
            return result;
        }
    }
}
