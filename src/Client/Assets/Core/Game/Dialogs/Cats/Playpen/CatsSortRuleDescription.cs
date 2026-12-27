// PORTED_CLASS: Assets.Core.Game.Dialogs.Cats.Playpen.CatsSortRuleDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Dialogs.Cats.Playpen
{
    public class CatsSortRuleDescription : Description
    {
        // PORTED_RVA: 0x528964c
        public string LabelTerm { get; }
        // PORTED_RVA: 0x5289654
        public string SortId { get; }
        // PORTED_RVA: 0x528965c
        public bool IsAscending { get; }

        // PORTED_RVA: 0x528751c
        public CatsSortRuleDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            LabelTerm = descrNode.GetString("label_term", string.Empty);
            SortId = descrNode.GetString("sort_id", string.Empty);
            IsAscending = descrNode.GetBool("is_ascending", false);
        }
    }
}
