// PORTED_CLASS: Assets.Core.Models.Builder.Workbench.GramophoneRecipeDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Builder.Workbench
{
    public sealed class GramophoneRecipeDescription : WorkbenchRecipeDescription
    {
        public string LocationSoundTrigger { get; }

        // PORTED_RVA: 0x5e82f20
        public GramophoneRecipeDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            LocationSoundTrigger = descrNode.GetString("location_sound_trigger");
        }
    }
}
