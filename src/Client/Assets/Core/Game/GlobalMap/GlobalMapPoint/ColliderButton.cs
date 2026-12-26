// PORTED_CLASS: Assets.Core.Game.GlobalMap.GlobalMapPoint.ColliderButton
using Assets.Core.Game.Battle.Touch;
using Assets.Core.Manager;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.GlobalMap.GlobalMapPoint
{
    [RequireComponent(typeof(Collider))]
    public class ColliderButton : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
    {
        private float _pressedTS;

        private Vector2 _positionPress;

        // PORTED_RVA: 0x4855d50
        // PORTED_RVA: 0x4855dec
        public event UnityAction OnClick;

        // PORTED_RVA: 0x4855e88
        public void OnPointerClick(PointerEventData eventData)
        {
            if (isActiveAndEnabled && eventData.pointerId == -100 && eventData.button == PointerEventData.InputButton.Left && (eventData.position - eventData.pressPosition).sqrMagnitude < 900f)
            {
                OnClick?.Invoke();
            }
        }

        // PORTED_RVA: 0x4855f14
        public void OnMouseDown()
        {
            _pressedTS = Time.realtimeSinceStartup;
            _positionPress = Input.mousePosition;
        }

        // PORTED_RVA: 0x4855f3c
        public void OnMouseUp()
        {
            Vector2 vector = Input.mousePosition;
            float num = Mathf.Max(Time.deltaTime, 0.2f);
            if (Time.realtimeSinceStartup - _pressedTS < num && (vector - _positionPress).sqrMagnitude < 900f && OnClick != null)
            {
                bool flag = TouchController.IsAnyFingerOverUIElement() || (Input.touchCount != 0 && EventSystem.current.IsPointerOverGameObject(Input.touches[0].fingerId));
                if (!flag || GameManager.Instance.InputController.InputModel.VirtualCursorMode)
                {
                    OnClick();
                }
            }
            _pressedTS = 0f;
        }

        // PORTED_RVA: 0x4856140
        public ColliderButton()
        {
        }
    }
}
