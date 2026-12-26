// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.CharacterRollChecker
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.States;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class CharacterRollChecker : LocationObjectCheckerBase
    {
        private readonly List<string> _disabledRollWeapons;

        // PORTED_RVA: 0x6055270
        public CharacterRollChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _disabledRollWeapons = descrNode.GetStringList("disabled_roll_weapons");
        }

        // PORTED_RVA: 0x60552ec
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            if (!context.Player.PerkSlots["right"].CheckUsePerk(context.Player))
            {
                return false;
            }
            return !owner.GetProperty<IStates>("states")["busy"].Activated;
        }

        // PORTED_RVA: 0x6055598
        public override bool Check(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            bool result = OnCheck(context, owner, target, reasoner);
            CharacterModel character = (CharacterModel)owner;
            if (result && _disabledRollWeapons.Contains(character.Weapon.Id))
            {
                if (!string.IsNullOrEmpty(Notification))
                {
                    AddNotificationToReasoner(context, owner, target, reasoner, Notification);
                }
                return false;
            }
            return result;
        }
    }
}
