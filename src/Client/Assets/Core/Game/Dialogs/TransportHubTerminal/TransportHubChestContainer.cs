// PORTED_CLASS: Assets.Core.Game.Dialogs.TransportHubTerminal.TransportHubChestContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.UI.State;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.TransportHubTerminal
{
    public class TransportHubChestContainer : MonoBehaviour
    {
        [SerializeField]
        private GameObject _root;
        [SerializeField]
        private GameObject _selectionGO;
        [SerializeField]
        private Button _button;
        [SerializeField]
        private StateGroup _activeState;
        [SerializeField]
        private Image _image;

        // PORTED_RVA: 0x4dcfcd0
        public GameObject Root => _root;

        // PORTED_RVA: 0x4dcfcd8
        public Button Button => _button;

        // PORTED_RVA: 0x4dcfce0
        public GameObject SelectionGO => _selectionGO;

        // PORTED_RVA: 0x4dcfce8
        public void SetImageSprite(Sprite sprite)
        {
            _image.sprite = sprite;
        }

        // PORTED_RVA: 0x4dcfd00
        public void SetActiveState(bool isActive)
        {
            _activeState.State = isActive ? 1 : 0;
        }

        // PORTED_RVA: 0x4dcfd20
        public TransportHubChestContainer()
        {
        }
    }
}
