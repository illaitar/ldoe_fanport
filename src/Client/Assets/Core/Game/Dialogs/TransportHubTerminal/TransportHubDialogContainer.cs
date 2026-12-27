// PORTED_CLASS: Assets.Core.Game.Dialogs.TransportHubTerminal.TransportHubDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Game.UI.State;
using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.TransportHubTerminal
{
    public class TransportHubDialogContainer : MonoBehaviour
    {
        [SerializeField]
        private GameObject _root;
        [SerializeField]
        private Localize _header;
        [SerializeField]
        private Button _claimButton;
        [SerializeField]
        private Button _closeButton;
        [SerializeField]
        private Animation _loadingAnimation;
        [SerializeField]
        private StateGameObject _loadingState;
        [Space]
        [SerializeField]
        private List<TransportHubChestContainer> _chests;
        [SerializeField]
        private TransportHubRewardsContainer _rewards;
        [SerializeField]
        private TransportHubMapContainer _map;

        // PORTED_RVA: 0x4dd0788
        public GameObject Root => _root;

        // PORTED_RVA: 0x4dd0790
        public Button ClaimButton => _claimButton;

        // PORTED_RVA: 0x4dd0798
        public Button CloseButton => _closeButton;

        // PORTED_RVA: 0x4dd07a0
        public List<TransportHubChestContainer> Chests => _chests;

        // PORTED_RVA: 0x4dd07a8
        public TransportHubRewardsContainer Rewards => _rewards;

        // PORTED_RVA: 0x4dd07b0
        public TransportHubMapContainer Map => _map;

        // PORTED_RVA: 0x4dd07b8
        public Animation LoadingAnimation => _loadingAnimation;

        // PORTED_RVA: 0x4dd07c0
        public StateGameObject LoadingState => _loadingState;

        // PORTED_RVA: 0x4dd07c8
        public void SetHeader(string caption)
        {
            _header.Term = caption;
        }

        // PORTED_RVA: 0x4dd07e0
        public TransportHubDialogContainer()
        {
        }
    }
}
