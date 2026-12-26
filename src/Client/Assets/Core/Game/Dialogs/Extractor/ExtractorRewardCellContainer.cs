// PORTED_CLASS: Assets.Core.Game.Dialogs.Extractor.ExtractorRewardCellContainer
using Assets.Core.Extensions;
using Extensions;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Extractor
{
    public sealed class ExtractorRewardCellContainer : RewardCellContainer
    {
        [SerializeField]
        private GameObject _reputationGameObject;
        [SerializeField]
        private StateElementBase _reputationState;
        [SerializeField]
        private CustomText _reputationAmount;

        // PORTED_RVA: 0x5182388
        public void SetReputationActive(bool active)
        {
            _reputationGameObject.SetSafeActive(active);
        }

        // PORTED_RVA: 0x5182394
        public void SetReputationValue(int reputationValue)
        {
            _reputationAmount.text = reputationValue.ToString();
        }

        // PORTED_RVA: 0x51823d4
        public void SetReputationState(int reputationState)
        {
            _reputationState.State = reputationState;
        }

        // PORTED_RVA: 0x51823f0
        public ExtractorRewardCellContainer()
        {
        }
    }
}
