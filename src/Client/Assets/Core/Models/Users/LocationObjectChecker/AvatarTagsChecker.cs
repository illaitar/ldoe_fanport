// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.AvatarTagsChecker
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class AvatarTagsChecker : LocationObjectCheckerBase
    {
        private readonly HashSet<string> _tags;
        private readonly bool _isOwner;

        // PORTED_RVA: 0x604f088
        public AvatarTagsChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _tags = descrNode.GetHashSetString("tags");
            _isOwner = descrNode.GetBool("is_owner", false);
        }

        // PORTED_RVA: 0x604f140
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            if ((_isOwner ? owner : target) is CharacterModel character)
            {
                return character.AvatarDescription.Tags.ContainsAny(_tags);
            }
            return false;
        }
    }
}
