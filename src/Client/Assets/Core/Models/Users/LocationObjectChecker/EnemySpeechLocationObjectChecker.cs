// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.EnemySpeechLocationObjectChecker
using System.Collections.Generic;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;
using I2.Loc;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class EnemySpeechLocationObjectChecker : LocationObjectCheckerBase
    {
        private readonly string _checker;

        // PORTED_RVA: 0x6058e10
        public EnemySpeechLocationObjectChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _checker = descrNode.GetString("checker", "");
        }

        // PORTED_RVA: 0x6058eac
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            return context.References.LocationObjectCheckers[_checker].Check(context, owner, target, reasoner);
        }

        // PORTED_RVA: 0x6058fb0
        protected override void AddNotificationToReasoner(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner, string speech)
        {
            Arguments.Arguments arguments = new Arguments.Arguments();
            arguments.AddString("speech", LocalizationManager.GetTermTranslation(speech, true, 0, true, false, null, null, true));
            arguments.AddString("type", "neutral");
            arguments.AddLong("duration", 3L);
            arguments.AddObject("speaker", target);
            reasoner.AddReason(1000, "simple_speech", arguments);
        }
    }
}
