// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.OwnerAvatarChecker
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class OwnerAvatarChecker : LocationObjectCheckerBase
    {
        private readonly string _avatarId;

        // PORTED_RVA: 0x6062b58
        public OwnerAvatarChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _avatarId = descrNode.GetString("avatar_id", "");
        }

        // PORTED_RVA: 0x6062bf4
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            if (owner is CharacterModel characterModel)
            {
                return characterModel.AvatarDescription.Id == _avatarId;
            }
            return false;
        }
    }
}
