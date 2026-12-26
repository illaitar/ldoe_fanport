// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.Tabs.SubsectionItemContainer
using System;
using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using I2.Loc;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.Core.Game.Battle.Gui.BuilderUI.Tabs
{
    public sealed class SubsectionItemContainer : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
    {
        [Space]
        [SerializeField]
        private GameObject _rootGo;
        [SerializeField]
        private Button _selfButton;
        [Space]
        [SerializeField]
        private Image _icon;
        [SerializeField]
        private Localize _name;
        [Space]
        [SerializeField]
        private StateElementBase _canBuildIconState;
        [SerializeField]
        private StateElementBase _hasNewItemState;
        [SerializeField]
        private UIElementObject _uIElementObject;

        // PORTED_RVA: 0x4cadb04
        // PORTED_RVA: 0x4cadba0
        public event Action PointerUpped;

        // PORTED_RVA: 0x4cadc3c
        // PORTED_RVA: 0x4cadcd8
        public event Action PointerDowned;

        // PORTED_RVA: 0x4cadd74
        public GameObject RootGo => _rootGo;

        // PORTED_RVA: 0x4cadd7c
        public Button SelfButton => _selfButton;

        // PORTED_RVA: 0x4cadd84
        public Image Icon => _icon;

        // PORTED_RVA: 0x4cadd8c
        public Localize Name => _name;

        // PORTED_RVA: 0x4cadd94
        public StateElementBase CanBuildIconState => _canBuildIconState;

        // PORTED_RVA: 0x4cadd9c
        public StateElementBase HasNewItemsIconState => _hasNewItemState;

        // PORTED_RVA: 0x4cadda4
        public string Id => _uIElementObject.Id;

        // PORTED_RVA: 0x4caddbc
        public void OnPointerDown(PointerEventData eventData)
        {
            PointerDowned?.Invoke();
        }

        // PORTED_RVA: 0x4caddd8
        public void OnPointerUp(PointerEventData eventData)
        {
            PointerUpped?.Invoke();
        }

        // PORTED_RVA: 0x4caddf4
        public void ChangeUIId(string newId)
        {
            _uIElementObject.ChangeUIId(newId);
        }

        // PORTED_RVA: 0x4cade0c
        public SubsectionItemContainer()
        {
        }
    }
}
