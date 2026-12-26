// PORTED_CLASS: Assets.Core.Models.PaintPatterns.PaintPatternDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Price;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Models.PaintPatterns
{
    public class PaintPatternDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x5e33f98
        public IPrice Price { get; }

        // PORTED_RVA: 0x5e33fa0
        public string RepaintFlag { get; }

        // PORTED_RVA: 0x5e33fa8
        public string RequirementFlag { get; }

        // PORTED_RVA: 0x5e33fb0
        public string PlayerPrefsFreeKey { get; }

        // PORTED_RVA: 0x5e33fb8
        public bool IsStaticSeatState { get; }

        // PORTED_RVA: 0x5e33fc0
        public IRequirement UnlockRequirement { get; }

        // PORTED_RVA: 0x5e33fc8
        public PaintPatternDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            RequirementFlag = descrNode.GetString("unlock_flag", string.Empty);
            RepaintFlag = descrNode.GetString("repaint_flag", string.Empty);
            PlayerPrefsFreeKey = descrNode.GetString("player_prefs_free_key", string.Empty);
            IsStaticSeatState = descrNode.GetBool("is_static_seat_state", false);
            Price = BuildTypedDescription<IPrice>(descrNode.GetNode("price"));
            UnlockRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("unlock_requirement"));
        }
    }
}
