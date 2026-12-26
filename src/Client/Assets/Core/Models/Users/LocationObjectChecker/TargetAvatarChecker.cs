// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.TargetAvatarChecker
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class TargetAvatarChecker : LocationObjectCheckerBase
    {
        private readonly string _avatarId;

        // PORTED_RVA: 0x6068274
        public TargetAvatarChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _avatarId = descrNode.GetString("avatar_id", "");
        }

        // PORTED_RVA: 0x6068310
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            if (target is CharacterModel characterModel)
            {
                return characterModel.AvatarDescription.Id == _avatarId;
            }
            return false;
        }
    }
}
