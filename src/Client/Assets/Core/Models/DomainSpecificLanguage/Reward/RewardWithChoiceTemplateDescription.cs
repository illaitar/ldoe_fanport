// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RewardWithChoiceTemplateDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public sealed class RewardWithChoiceTemplateDescription : Description.Description
    {
        private readonly List<RewardWithChoiceOptionDescription> _options;
        private readonly Dictionary<string, RewardWithChoiceOptionDescription> _optionsById;

        // PORTED_RVA: 0x471b41c
        public int Version { get; }

        // PORTED_RVA: 0x471b424
        public int RarityState { get; }

        // PORTED_RVA: 0x471b42c
        public IReadOnlyList<RewardWithChoiceOptionDescription> Options => _options;

        // PORTED_RVA: 0x471b434
        public RewardWithChoiceTemplateDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Version = descrNode.GetInt("version", 0);
            RarityState = descrNode.GetInt("rarity_state", 0);
            _options = new List<RewardWithChoiceOptionDescription>();
            _optionsById = new Dictionary<string, RewardWithChoiceOptionDescription>();
            foreach (IDictionary<string, object> optionNode in descrNode.GetNodeList("options"))
            {
                RewardWithChoiceOptionDescription option = new RewardWithChoiceOptionDescription(optionNode);
                _options.Add(option);
                if (!_optionsById.ContainsKey(option.Id))
                {
                    _optionsById.Add(option.Id, option);
                }
            }
        }

        // PORTED_RVA: 0x471bb4c
        public bool TryGetOption(string optionId, out RewardWithChoiceOptionDescription option)
        {
            return _optionsById.TryGetValue(optionId, out option);
        }
    }
}
