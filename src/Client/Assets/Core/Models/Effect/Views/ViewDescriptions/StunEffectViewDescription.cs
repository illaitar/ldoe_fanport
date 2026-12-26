// PORTED_CLASS: Assets.Core.Models.Effect.Views.ViewDescriptions.StunEffectViewDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Effect.Views.ViewDescriptions
{
    public sealed class StunEffectViewDescription : AnimationEffectViewDescription
    {
        // PORTED_RVA: 0x5df9014
        public bool RunAnimation { get; }

        // PORTED_RVA: 0x5df901c
        public StunEffectViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            RunAnimation = descrNode.GetBool("run_animation", false);
        }
    }
}
