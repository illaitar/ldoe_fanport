// PORTED_CLASS: Assets.Core.Models.Avatar.View.AvatarDeathAnimations.EmptyAvatarDeathAnimationsViewDescription
using System.Collections.Generic;

namespace Assets.Core.Models.Avatar.View.AvatarDeathAnimations
{
    public class EmptyAvatarDeathAnimationsViewDescription : AvatarDeathAnimationsViewDescription
    {
        // PORTED_RVA: 0x5f41e88
        public EmptyAvatarDeathAnimationsViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x5f41e90
        public override bool Contains(string key)
        {
            return false;
        }

        // PORTED_RVA: 0x5f41e98
        public override List<string> GetDeathAnimations(string key)
        {
            return null;
        }
    }
}
