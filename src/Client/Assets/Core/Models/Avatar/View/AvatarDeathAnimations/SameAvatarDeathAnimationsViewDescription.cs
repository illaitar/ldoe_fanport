// PORTED_CLASS: Assets.Core.Models.Avatar.View.AvatarDeathAnimations.SameAvatarDeathAnimationsViewDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Avatar.View.AvatarDeathAnimations
{
    public class SameAvatarDeathAnimationsViewDescription : AvatarDeathAnimationsViewDescription
    {
        private readonly string _animation;

        // PORTED_RVA: 0x5f41ea0
        public SameAvatarDeathAnimationsViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _animation = descrNode.GetString("animation", string.Empty);
        }

        // PORTED_RVA: 0x5f41f40
        public override bool Contains(string key)
        {
            return true;
        }

        // PORTED_RVA: 0x5f41f48
        public override List<string> GetDeathAnimations(string key)
        {
            return new List<string> { _animation };
        }
    }
}
