// PORTED_CLASS: Assets.Core.Game.Dialogs.TransportHubTerminal.TransportHubRewardsContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Game.UI.State;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.TransportHubTerminal
{
    public class TransportHubRewardsContainer : MonoBehaviour
    {
        [SerializeField]
        private List<TransportHubRewardCellContainer> _rewards;
        [SerializeField]
        private StateGroup _state;
        [SerializeField]
        private Localize _chestName;

        // PORTED_RVA: 0x4dd1474
        public List<TransportHubRewardCellContainer> Rewards => _rewards;

        // PORTED_RVA: 0x4dd147c
        public void SetChestName(string term)
        {
            _chestName.Term = term;
        }

        // PORTED_RVA: 0x4dd1494
        public void SetActiveState(bool active)
        {
            _state.State = active ? 1 : 0;
        }

        // PORTED_RVA: 0x4dd14b4
        public TransportHubRewardsContainer()
        {
        }
    }
}
