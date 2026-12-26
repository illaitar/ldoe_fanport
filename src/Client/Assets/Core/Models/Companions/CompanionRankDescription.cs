// PORTED_CLASS: Assets.Core.Models.Companions.CompanionRankDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Price;
using Extensions;

namespace Assets.Core.Models.Companions
{
    public sealed class CompanionRankDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x44f74e4
        public IPrice Price { get; }

        // PORTED_RVA: 0x44f74ec
        public IReadOnlyDictionary<string, double> Stats { get; }

        // PORTED_RVA: 0x44f74f4
        public int MaxLevel { get; }

        // PORTED_RVA: 0x44f74fc
        public IReadOnlyList<string> SkillIds { get; }

        // PORTED_RVA: 0x44f7328
        public CompanionRankDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            Price = BuildTypedDescription<IPrice>(descrNode.TryGetNode("price"));
            Stats = new Dictionary<string, double>(descrNode.GetDictionaryStringDouble("stats"));
            MaxLevel = descrNode.GetInt("max_level", 0);
            SkillIds = descrNode.GetStringList("skills");
        }
    }
}
