// PORTED_CLASS: Assets.Core.Game.Dialogs.TransportHubTerminal.TransportHubRewardCellContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.UI.State;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.TransportHubTerminal
{
    public class TransportHubRewardCellContainer : MonoBehaviour
    {
        [SerializeField]
        private GameObject _root;
        [SerializeField]
        private RewardCell _reward;
        [SerializeField]
        private StateGroup _unlockState;

        // PORTED_RVA: 0x4dd1438
        public RewardCell Reward => _reward;

        // PORTED_RVA: 0x4dd1440
        public void SetActive(bool active)
        {
            _root.SetSafeActive(active);
        }

        // PORTED_RVA: 0x4dd144c
        public void SetUnlockState(bool active)
        {
            _unlockState.State = active ? 1 : 0;
        }

        // PORTED_RVA: 0x4dd146c
        public TransportHubRewardCellContainer()
        {
        }
    }
}
