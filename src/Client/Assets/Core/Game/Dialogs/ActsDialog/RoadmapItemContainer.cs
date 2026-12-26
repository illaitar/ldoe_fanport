// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.RoadmapItemContainer
using Assets.Core.Game.UI.State;
using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.ActsDialog
{
    public sealed class RoadmapItemContainer : MonoBehaviour
    {
        [SerializeField]
        private Button _selfButton;
        [SerializeField]
        private GameObject _root;
        [SerializeField]
        private GameObject _passedRoadGO;
        [SerializeField]
        private StateElementBase _enabledState;
        [SerializeField]
        private StateElementBase _roadState;
        [SerializeField]
        private Image _backgroundImage;
        [SerializeField]
        private Image _iconImage;
        [SerializeField]
        private Localize _photoText;

        // PORTED_RVA: 0x52e2b24
        public Button SelfButton => _selfButton;

        // PORTED_RVA: 0x52e2b2c
        public StateElementBase EnabledState => _enabledState;

        // PORTED_RVA: 0x52e2b34
        public StateElementBase RoadState => _roadState;

        // PORTED_RVA: 0x52e2b3c
        public Image BackgroundImage => _backgroundImage;

        // PORTED_RVA: 0x52e2b44
        public Image IconImage => _iconImage;

        // PORTED_RVA: 0x52e2b4c
        public Localize PhotoText => _photoText;

        // PORTED_RVA: 0x52e2b54
        public GameObject Root => _root;

        // PORTED_RVA: 0x52e2b5c
        public GameObject PassedRoadGO => _passedRoadGO;

        // PORTED_RVA: 0x52e2b64
        public RoadmapItemContainer()
        {
        }
    }
}
