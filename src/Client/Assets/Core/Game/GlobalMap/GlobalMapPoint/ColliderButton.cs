// PORTED_CLASS: Assets.Core.Game.GlobalMap.GlobalMapPoint.ColliderButton
using System.Collections.Generic;
using Assets.Core.Game.Battle.Touch;
using Assets.Core.Game.Dialogs;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Manager;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.Core.Game.GlobalMap.GlobalMapPoint
{
    [RequireComponent(typeof(Collider))]
    public class ColliderButton : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
    {
        private float _pressedTS;

        private Vector2 _positionPress;

        private static readonly HashSet<ColliderButton> _activeButtons = new HashSet<ColliderButton>();
        private static readonly List<RaycastResult> _uiRaycastResults = new List<RaycastResult>(16);
        private static bool _tapHooked;
        private static float _lastDispatchedClickTS = -10f;
        private static int _lastDispatchedButtonId;

        // PORTED_RVA: 0x4855d50
        // PORTED_RVA: 0x4855dec
        public event UnityAction OnClick;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            if (_tapHooked)
            {
                TouchController.OnSimpleTap -= HandleSimpleTap;
                _tapHooked = false;
            }
            _activeButtons.Clear();
            _uiRaycastResults.Clear();
            _lastDispatchedClickTS = -10f;
            _lastDispatchedButtonId = 0;
        }

        private void OnEnable()
        {
            _activeButtons.Add(this);
            if (!_tapHooked)
            {
                TouchController.OnSimpleTap += HandleSimpleTap;
                _tapHooked = true;
            }
        }

        private void OnDisable()
        {
            _activeButtons.Remove(this);
            if (_activeButtons.Count == 0 && _tapHooked)
            {
                TouchController.OnSimpleTap -= HandleSimpleTap;
                _tapHooked = false;
            }
        }

        private void InvokeClickDeduped()
        {
            if (OnClick == null || !isActiveAndEnabled)
            {
                return;
            }

            float now = Time.realtimeSinceStartup;
            int id = GetInstanceID();
            if (_lastDispatchedButtonId == id && now - _lastDispatchedClickTS < 0.25f)
            {
                return;
            }

            _lastDispatchedButtonId = id;
            _lastDispatchedClickTS = now;
            OnClick();
        }

        private static bool IsScreenPointOverBlockingUI(Vector2 screenPosition)
        {
            EventSystem eventSystem = EventSystem.current;
            if (eventSystem == null)
            {
                return false;
            }

            var pointerData = new PointerEventData(eventSystem)
            {
                position = screenPosition
            };
            _uiRaycastResults.Clear();
            eventSystem.RaycastAll(pointerData, _uiRaycastResults);

            for (int i = 0; i < _uiRaycastResults.Count; i++)
            {
                GameObject go = _uiRaycastResults[i].gameObject;
                if (go == null)
                {
                    continue;
                }

                if (go.GetComponentInParent<DialogController>() != null
                    || go.GetComponentInParent<global::Assets.Core.Game.Dialogs.OverlayDialogs.OverlayDialogsController>() != null)
                {
                    return true;
                }

                if (go.GetComponentInParent<Selectable>() != null
                    || ExecuteEvents.GetEventHandler<IPointerClickHandler>(go) != null
                    || ExecuteEvents.GetEventHandler<IPointerDownHandler>(go) != null
                    || ExecuteEvents.GetEventHandler<IDragHandler>(go) != null
                    || ExecuteEvents.GetEventHandler<IScrollHandler>(go) != null)
                {
                    return true;
                }
            }

            return false;
        }

        private static void HandleSimpleTap(TouchControllerGesture gesture)
        {
            if (_activeButtons.Count == 0)
            {
                return;
            }

            if (IsScreenPointOverBlockingUI(gesture.Position))
            {
                return;
            }

            ColliderButton bestButton = RaycastBestButton(gesture.Position, 0f);
            if (bestButton == null)
            {
                bestButton = RaycastBestButton(gesture.Position, 0.75f);
            }

            if (bestButton != null)
            {
                bestButton.InvokeClickDeduped();
            }
        }

        private static ColliderButton RaycastBestButton(Vector2 screenPosition, float sphereRadius)
        {
            Camera[] cameras = Camera.allCameras;
            ColliderButton bestButton = null;
            float bestDist = float.MaxValue;

            for (int c = 0; c < cameras.Length; c++)
            {
                Camera cam = cameras[c];
                if (cam == null || !cam.isActiveAndEnabled || cam.orthographic || cam.targetTexture != null)
                {
                    continue;
                }

                if (!cam.pixelRect.Contains(screenPosition))
                {
                    continue;
                }

                Ray ray = cam.ScreenPointToRay(screenPosition);
                RaycastHit[] hits = sphereRadius > 0f
                    ? Physics.SphereCastAll(ray, sphereRadius, 300f, cam.cullingMask, QueryTriggerInteraction.Collide)
                    : Physics.RaycastAll(ray, 300f, cam.cullingMask, QueryTriggerInteraction.Collide);

                for (int i = 0; i < hits.Length; i++)
                {
                    Collider col = hits[i].collider;
                    if (col == null)
                    {
                        continue;
                    }

                    ColliderButton button = col.GetComponentInParent<ColliderButton>();
                    if (button != null
                        && button.isActiveAndEnabled
                        && button.OnClick != null
                        && _activeButtons.Contains(button)
                        && hits[i].distance < bestDist)
                    {
                        bestDist = hits[i].distance;
                        bestButton = button;
                    }
                }
            }

            return bestButton;
        }

        // PORTED_RVA: 0x4855e88
        public void OnPointerClick(PointerEventData eventData)
        {
            if (isActiveAndEnabled && eventData.pointerId == -100 && eventData.button == PointerEventData.InputButton.Left && (eventData.position - eventData.pressPosition).sqrMagnitude < 900f)
            {
                InvokeClickDeduped();
            }
        }

        // PORTED_RVA: 0x4855f14
        public void OnMouseDown()
        {
            _pressedTS = Time.realtimeSinceStartup;
            _positionPress = Input.touchCount > 0 ? (Vector2)Input.GetTouch(0).position : (Vector2)Input.mousePosition;
        }

        // PORTED_RVA: 0x4855f3c
        public void OnMouseUp()
        {
            Vector2 vector = Input.touchCount > 0 ? (Vector2)Input.GetTouch(0).position : (Vector2)Input.mousePosition;
            float num = Mathf.Max(Time.deltaTime, 0.5f);
            float maxDist = Mathf.Max(30f, Screen.height * 0.045f);
            if (Time.realtimeSinceStartup - _pressedTS < num && (vector - _positionPress).sqrMagnitude < maxDist * maxDist && OnClick != null)
            {
                bool flag = IsScreenPointOverBlockingUI(vector);
                if (!flag || (GameManager.Instance != null && GameManager.Instance.InputController != null && GameManager.Instance.InputController.InputModel.VirtualCursorMode))
                {
                    InvokeClickDeduped();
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
