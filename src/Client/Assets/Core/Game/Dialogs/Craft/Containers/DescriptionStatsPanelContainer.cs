// PORTED_CLASS: Assets.Core.Game.Dialogs.Craft.Containers.DescriptionStatsPanelContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using UnityEngine;
using Assets.Core.Game.UI.State;
using Client.UI.Common.ResourceView;

namespace Assets.Core.Game.Dialogs.Craft.Containers
{
    public class DescriptionStatsPanelContainer : MonoBehaviour
    {
        [SerializeField]
        private StateElementBase _viewState;
        [SerializeField]
        private GameObject _statsContainer;
        [SerializeField]
        private StatLabelComponent _statLabelPrefab;

        public GameObject StatsContainer
        {
            // PORTED_RVA: 0x5221ee4
            get => _statsContainer;
        }

        public StatLabelComponent StatLabelPrefab
        {
            // PORTED_RVA: 0x5221eec
            get => _statLabelPrefab;
        }

        // PORTED_RVA: 0x521e8b4
        public void ShowView(bool value)
        {
            _viewState.State = value ? 1 : 0;
        }

        // PORTED_RVA: 0x5221ef4
        public DescriptionStatsPanelContainer()
        {
        }
    }
}
