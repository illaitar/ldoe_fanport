// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.DoubleStateToggleController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.OverlayDialogs
{
    public class DoubleStateToggleController : global::Assets.Core.Game.ControllerBase, global::UnityEngine.EventSystems.IInitializePotentialDragHandler, global::UnityEngine.EventSystems.IEventSystemHandler, global::UnityEngine.EventSystems.IDragHandler, global::UnityEngine.EventSystems.IEndDragHandler, global::UnityEngine.EventSystems.IPointerClickHandler
    {
        public global::UnityEngine.RectTransform ToggleTransform;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Vector3 MinPos;
        public global::UnityEngine.Vector3 MaxPos;
        public global::System.Action<int> ChangeState;
        private global::UnityEngine.Vector2 _beginDragPoint;
        private bool _isDragged;
        private global::Assets.Core.Game.Battle.IMainSceneController _sceneController;

        // PORTED_RVA: 0x4f0e6f8
        // PORTED_RVA: 0x4f0e700
        public int CurrentState { get; private set; }

        // PORTED_RVA: 0x4f0e708
        public void Init(int state, global::Assets.Core.Game.Battle.IMainSceneController sceneController)
        {
            CurrentState = state;
            _sceneController = sceneController;
            SetTogglePos(CurrentState);
        }

        // PORTED_RVA: 0x4f0e734
        public void OnInitializePotentialDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            eventData.useDragThreshold = false;
            _beginDragPoint = eventData.position;
        }

        // PORTED_RVA: 0x4f0e754
        public void OnDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            _isDragged = true;
            global::UnityEngine.Vector2 anchoredPosition = ToggleTransform.anchoredPosition;
            float nextX = eventData.position.x - _beginDragPoint.x + anchoredPosition.x;
            if (nextX > MaxPos.x)
            {
                nextX = MaxPos.x;
            }
            if (nextX < MinPos.x)
            {
                nextX = MinPos.x;
            }
            ToggleTransform.anchoredPosition = new global::UnityEngine.Vector2(nextX, anchoredPosition.y);
            _beginDragPoint = eventData.position;
        }

        // PORTED_RVA: 0x4f0e7d8
        private void SetTogglePos(int state)
        {
            if (state == 1)
            {
                ToggleTransform.localPosition = MaxPos;
            }
            else if (state == 0)
            {
                ToggleTransform.localPosition = MinPos;
            }
        }

        // PORTED_RVA: 0x4f0e830
        private int CalcToggleState()
        {
            return ToggleTransform.anchoredPosition.x > MinPos.x + (MaxPos.x - MinPos.x) * 0.5f ? 1 : 0;
        }

        // PORTED_RVA: 0x4f0e730
        private void SetToggleState(int state)
        {
            SetTogglePos(state);
        }

        // PORTED_RVA: 0x4f0e874
        public void SetCurrentState(int state)
        {
            CurrentState = state;
            SetTogglePos(state);
        }

        // PORTED_RVA: 0x4f0e87c
        public void OnEndDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            _isDragged = false;
            eventData.useDragThreshold = true;
            CallChanged();
        }

        // PORTED_RVA: 0x4f0e8f8
        public void OnPointerClick(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (_isDragged)
            {
                return;
            }
            float y = ToggleTransform.anchoredPosition.y;
            global::UnityEngine.Vector3 worldPos = _sceneController.UiController.MainCanvas.worldCamera.ScreenToWorldPoint(
                new global::UnityEngine.Vector3(eventData.position.x, eventData.position.y, 0f));
            float x = ToggleTransform.parent.InverseTransformPoint(worldPos).x;
            if (x > MaxPos.x)
            {
                x = MaxPos.x;
            }
            if (x < MinPos.x)
            {
                x = MinPos.x;
            }
            ToggleTransform.anchoredPosition = new global::UnityEngine.Vector2(x, y);
            eventData.useDragThreshold = true;
            CallChanged();
        }

        // PORTED_RVA: 0x4f0e898
        private void CallChanged()
        {
            int state = CalcToggleState();
            SetTogglePos(state);
            if (CurrentState != state)
            {
                CurrentState = state;
                ChangeState?.Invoke(state);
            }
        }

        // PORTED_RVA: 0x4f0eaf0
        public override void Dispose()
        {
            ChangeState = null;
            _sceneController = null;
        }

        // PORTED_RVA: 0x4f0eb18
        public DoubleStateToggleController()
        {
        }
    }
}
