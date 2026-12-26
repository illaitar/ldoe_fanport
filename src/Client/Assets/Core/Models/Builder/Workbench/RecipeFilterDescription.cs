// PORTED_CLASS: Assets.Core.Models.Builder.Workbench.RecipeFilterDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Builder.Workbench
{
    public class RecipeFilterDescription
    {
        public string Tag { get; }
        public string Term { get; }

        // PORTED_RVA: 0x5e9b020
        public RecipeFilterDescription(IDictionary<string, object> descrNode)
        {
            Tag = descrNode.GetString("tag");
            Term = descrNode.GetString("term");
        }
    }
}
