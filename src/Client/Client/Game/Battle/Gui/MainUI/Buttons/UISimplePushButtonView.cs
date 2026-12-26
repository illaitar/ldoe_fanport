using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Client.Game.Battle.Gui.MainUI.Buttons
{
    public class UISimplePushButtonView : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
    {
        [SerializeField]
        private Button _button;

        public bool IsPressed { get; private set; }

        public bool Interactable
        {
            get => _button.interactable;
            set => _button.interactable = value;
        }

        public Button.ButtonClickedEvent OnClick => _button.onClick;

        public void OnPointerDown(PointerEventData eventData)
        {
            IsPressed = true;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            IsPressed = false;
        }

        public UISimplePushButtonView()
        {
        }
    }
}
