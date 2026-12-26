// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.ComingSoonChecker
using System.Collections.Generic;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using I2.Loc;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class ComingSoonChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x605640c
        public ComingSoonChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6056410
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            Arguments.Arguments arguments = new Arguments.Arguments();
            arguments.AddString("speech", LocalizationManager.GetTermTranslation("player_speech_bubble_coming_soon", true, 0, true, false, null, null, true));
            arguments.AddString("type", "neutral");
            arguments.AddLong("duration", 3L);
            arguments.AddObject("speaker", owner);
            reasoner.AddReason(1000, "simple_speech", arguments);
            return false;
        }
    }
}
