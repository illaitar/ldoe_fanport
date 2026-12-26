// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.SpeedUpChecker
using System.Collections.Generic;
using Assets.Core.Models.PlayerPerks;
using Assets.Core.Models.States;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class SpeedUpChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x606770c
        public SpeedUpChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6067710
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            IPlayerPerkSlot perkSlot = context.Player.PerkSlots["right"];
            IStates states = owner.GetProperty<IStates>("states");
            return perkSlot.CheckUsePerk(context.Player) && !states["busy"].Activated && !states["speed_up"].Activated;
        }
    }
}
