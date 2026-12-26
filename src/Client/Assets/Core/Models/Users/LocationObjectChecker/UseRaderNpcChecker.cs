// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.UseRaderNpcChecker
using System.Collections.Generic;
using Assets.Core.Models.Avatar.View;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class UseRaderNpcChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x606c964
        public UseRaderNpcChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x606c968
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            CharacterModel character = (CharacterModel)target;
            AvatarViewDescription avatarView = context.References.AvatarsView[character.AvatarDescription.Id];
            if (character.IsDead && !avatarView.UseAfterDeath)
            {
                return false;
            }
            return character.CanUse;
        }
    }
}
