// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.StartFishingLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class StartFishingLocationActionViewDescription : LocationActionViewDescriptionBase
    {
        private readonly Dictionary<string, string> _rodFish;
        private readonly string _rodFishDefault;

        // PORTED_RVA: 0x466e040
        public float ChestRewardShowDelay { get; }

        // PORTED_RVA: 0x466e048
        public string FishEscapeTerm { get; }

        // PORTED_RVA: 0x466e050
        public StartFishingLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ChestRewardShowDelay = descrNode.GetFloat("chest_reward_show_delay");
            IDictionary<string, object> rodFishNode = descrNode.GetNode("rod_fish");
            _rodFish = new Dictionary<string, string>(rodFishNode.Count, StringComparer.OrdinalIgnoreCase);
            foreach (KeyValuePair<string, object> pair in rodFishNode)
            {
                _rodFish[pair.Key] = pair.Value != null ? pair.Value.ToString() : string.Empty;
            }
            _rodFishDefault = descrNode.GetString("rod_fish_default", string.Empty);
            FishEscapeTerm = descrNode.GetString("fish_escape_term", string.Empty);
        }

        // PORTED_RVA: 0x466e5b8
        public string GetRodFishId(string stackId)
        {
            return _rodFish.TryGetValue(stackId, out string fishId) ? fishId : _rodFishDefault;
        }
    }
}
