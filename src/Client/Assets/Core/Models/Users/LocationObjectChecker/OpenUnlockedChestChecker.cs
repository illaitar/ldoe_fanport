// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.OpenUnlockedChestChecker
using System.Collections.Generic;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class OpenUnlockedChestChecker : UnlockChestChecker
    {
        // PORTED_RVA: 0x6062368
        public OpenUnlockedChestChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6062370
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            return CheckIsHome(context) || CheckForUnlocked(target);
        }

        // PORTED_RVA: 0x6062398
        private bool CheckIsHome(BattleContext context)
        {
            return context.Player.GlobalMapMovement.IsHomeLocation;
        }
    }
}
