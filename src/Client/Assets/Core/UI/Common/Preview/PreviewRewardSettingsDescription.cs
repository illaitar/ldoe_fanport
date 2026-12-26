using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.UI.Common.Preview
{
    public class PreviewRewardSettingsDescription : Description
    {
        private readonly Dictionary<string, PreviewRewardIndividualSettingsDescription> _settings = new Dictionary<string, PreviewRewardIndividualSettingsDescription>();

        // PORTED_RVA: 0x53ee73c
        public PreviewRewardSettingsDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            foreach (string key in descrNode.Keys)
            {
                IDictionary<string, object> node = descrNode.GetNode(key);
                _settings.Add(key, new PreviewRewardIndividualSettingsDescription(node));
            }
        }

        // PORTED_RVA: 0x53ee658
        public bool CheckToDraw(string settingsId, string rewardInfoId, bool prefabDrawSettings)
        {
            if (!_settings.TryGetValue(settingsId, out PreviewRewardIndividualSettingsDescription settings))
            {
                return prefabDrawSettings;
            }
            if (prefabDrawSettings)
            {
                return !settings.HideExceptions.Contains(rewardInfoId);
            }
            return settings.ShowExceptions.Contains(rewardInfoId);
        }

        // PORTED_RVA: 0x53eed94
        public float GetScale(string settingsId, string rewardInfoId)
        {
            if (!_settings.TryGetValue(settingsId, out PreviewRewardIndividualSettingsDescription settings))
            {
                return 1f;
            }
            return settings.Scales.TryGetValue(rewardInfoId, out float scale) ? scale : 1f;
        }
    }
}
