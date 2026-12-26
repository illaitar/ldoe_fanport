// PORTED_CLASS: Assets.Core.Models.Avatar.View.AvatarDeathAnimations.AvatarDeathAnimationsViewDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;

namespace Assets.Core.Models.Avatar.View.AvatarDeathAnimations
{
    public abstract class AvatarDeathAnimationsViewDescription : TypedDescription
    {
        // PORTED_RVA: 0x5f41e80
        protected AvatarDeathAnimationsViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        public abstract bool Contains(string key);
        public abstract List<string> GetDeathAnimations(string key);
    }
}
