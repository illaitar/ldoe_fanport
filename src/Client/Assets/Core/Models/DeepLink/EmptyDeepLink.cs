// PORTED_CLASS: Assets.Core.Models.DeepLink.EmptyDeepLink
using System.Collections.Generic;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DeepLink
{
    public class EmptyDeepLink : DeepLink
    {
        // PORTED_RVA: 0x5e20978
        public EmptyDeepLink(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x5e2097c
        public override void Invoke(BattleContext context)
        {
        }
    }
}
