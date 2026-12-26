// PORTED_CLASS: Assets.Core.Any.UI.Scroll.Scroller
using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.Core.Any.UI.Scroll
{
    public class Scroller : UIBehaviour, IPointerUpHandler, IEventSystemHandler, IPointerDownHandler, IBeginDragHandler, IEndDragHandler, IDragHandler, IScrollHandler
    {
        [Serializable]
        private class Snap
        {
            public bool Enable;
            public float VelocityThreshold;
            public float Duration;
            public Ease Easing;

            // PORTED_RVA: 0x53347f8
            public Snap()
            {
            }
        }

        private class AutoScrollState
        {
            public bool Enable;
            public bool Elastic;
            public float Duration;
            public EasingFunction EasingFunction;
            public float StartTime;
            public float EndPosition;
            public Action OnComplete;

            // PORTED_RVA: 0x5333230
            public void Reset()
            {
                Enable = false;
                Elastic = false;
                Duration = 0f;
                StartTime = 0f;
                EasingFunction = DefaultEasingFunction;
                EndPosition = 0f;
                OnComplete = null;
            }

            // PORTED_RVA: 0x53346d8
            public void Complete()
            {
                OnComplete?.Invoke();
                Reset();
            }

            // PORTED_RVA: 0x5334800
            public AutoScrollState()
            {
            }
        }

        [SerializeField]
        private RectTransform viewport;

        [SerializeField]
        private ScrollDirection scrollDirection;

        [SerializeField]
        private MovementType movementType = MovementType.Elastic;

        [SerializeField]
        private float elasticity = 0.1f;

        [SerializeField]
        private float scrollSensitivity = 1f;

        [SerializeField]
        private bool inertia = true;

        [SerializeField]
        private float decelerationRate = 0.03f;

        [SerializeField]
        private Snap snap = new Snap
        {
            Enable = true,
            VelocityThreshold = 0.5f,
            Duration = 0.3f,
            Easing = Ease.InOutCubic
        };

        [SerializeField]
        private bool draggable = true;

        [SerializeField]
        private bool _rubberAtTheEnd;

        [SerializeField]
        private Scrollbar scrollbar;

        private readonly AutoScrollState autoScrollState = new AutoScrollState();
        private Action<float> onValueChanged;
        private Action<int> onSelectionChanged;
        private Vector2 beginDragPointerPosition;
        private float scrollStartPosition;
        private float prevPosition;
        private float currentPosition;
        private int totalCount;
        private bool hold;
        private bool scrolling;
        private bool dragging;
        private float velocity;

        // PORTED_RVA: 0x5334808
        private static readonly EasingFunction DefaultEasingFunction = Easing.Get(Ease.OutCubic);

        // PORTED_RVA: 0x533309c
        public float ViewportSize => scrollDirection == ScrollDirection.Horizontal ? viewport.rect.size.x : viewport.rect.size.y;

        // PORTED_RVA: 0x5333134
        public ScrollDirection ScrollDirection => scrollDirection;

        // PORTED_RVA: 0x533313c
        public MovementType MovementType
        {
            get => movementType;
            set => movementType = value;
        }

        // PORTED_RVA: 0x533314c
        public float Elasticity
        {
            get => elasticity;
            set => elasticity = value;
        }

        // PORTED_RVA: 0x533315c
        public float ScrollSensitivity
        {
            get => scrollSensitivity;
            set => scrollSensitivity = value;
        }

        // PORTED_RVA: 0x533316c
        public bool Inertia
        {
            get => inertia;
            set => inertia = value;
        }

        // PORTED_RVA: 0x533317c
        public float DecelerationRate
        {
            get => decelerationRate;
            set => decelerationRate = value;
        }

        // PORTED_RVA: 0x533318c
        public bool SnapEnabled
        {
            get => snap.Enable;
            set => snap.Enable = value;
        }

        // PORTED_RVA: 0x53331c0
        public bool Draggable
        {
            get => draggable;
            set => draggable = value;
        }

        // PORTED_RVA: 0x53331d0
        public bool RubberAtTheEnd
        {
            get => _rubberAtTheEnd;
            set => _rubberAtTheEnd = value;
        }

        // PORTED_RVA: 0x53331e0
        public Scrollbar Scrollbar => scrollbar;

        // PORTED_RVA: 0x53331e8
        public float Position
        {
            get => currentPosition;
            set
            {
                autoScrollState.Reset();
                velocity = 0f;
                dragging = false;
                UpdatePosition(value);
            }
        }

        // PORTED_RVA: 0x53333a4
        protected override void Start()
        {
            base.Start();
            if (scrollbar)
            {
                scrollbar.onValueChanged.AddListener(x => UpdatePosition(x * (totalCount - 1f), false));
            }
        }

        // PORTED_RVA: 0x5333498
        public void OnValueChanged(Action<float> callback)
        {
            onValueChanged = callback;
        }

        // PORTED_RVA: 0x53334a0
        public void OnSelectionChanged(Action<int> callback)
        {
            onSelectionChanged = callback;
        }

        // PORTED_RVA: 0x53334a8
        public void SetTotalCount(int totalCount)
        {
            this.totalCount = totalCount;
        }

        // PORTED_RVA: 0x53334b0
        public void ScrollTo(float position, float duration, Action onComplete = null)
        {
            ScrollTo(position, duration, Easing.Get(Ease.OutCubic), onComplete);
        }

        // PORTED_RVA: 0x53334f8
        public void ScrollTo(float position, float duration, Ease easing, Action onComplete = null)
        {
            ScrollTo(position, duration, Easing.Get(easing), onComplete);
        }

        // PORTED_RVA: 0x5333540
        public void ScrollTo(float position, float duration, EasingFunction easingFunction, Action onComplete = null)
        {
            if (duration <= 0f)
            {
                Position = CircularPosition(position, totalCount);
                onComplete?.Invoke();
                return;
            }
            autoScrollState.Reset();
            autoScrollState.Enable = true;
            autoScrollState.Duration = duration;
            autoScrollState.EasingFunction = easingFunction ?? DefaultEasingFunction;
            autoScrollState.StartTime = Time.unscaledTime;
            autoScrollState.EndPosition = currentPosition + CalculateMovementAmount(currentPosition, position);
            autoScrollState.OnComplete = onComplete;
            velocity = 0f;
            scrollStartPosition = currentPosition;
            UpdateSelection(Mathf.RoundToInt(CircularPosition(autoScrollState.EndPosition, totalCount)));
        }

        // PORTED_RVA: 0x5333968
        public void JumpTo(int index)
        {
            if (index < 0 || index > totalCount - 1)
            {
                throw new ArgumentOutOfRangeException("index");
            }
            UpdateSelection(index);
            Position = index;
        }

        // PORTED_RVA: 0x5333a04
        public MovementDirection GetMovementDirection(int sourceIndex, int destIndex)
        {
            float movementAmount = CalculateMovementAmount(sourceIndex, destIndex);
            return scrollDirection == ScrollDirection.Horizontal
                ? (movementAmount > 0f ? MovementDirection.Left : MovementDirection.Right)
                : (movementAmount > 0f ? MovementDirection.Up : MovementDirection.Down);
        }

        // PORTED_RVA: 0x5333a40
        void IPointerDownHandler.OnPointerDown(PointerEventData eventData)
        {
            if (!draggable || eventData.button != PointerEventData.InputButton.Left)
            {
                return;
            }
            hold = true;
            velocity = 0f;
            autoScrollState.Reset();
        }

        // PORTED_RVA: 0x5333a84
        void IPointerUpHandler.OnPointerUp(PointerEventData eventData)
        {
            if (!draggable || eventData.button != PointerEventData.InputButton.Left)
            {
                return;
            }
            if (hold && snap.Enable)
            {
                UpdateSelection(Mathf.Clamp(Mathf.RoundToInt(currentPosition), 0, totalCount - 1));
                ScrollTo(Mathf.RoundToInt(currentPosition), snap.Duration, snap.Easing);
            }
            hold = false;
        }

        // PORTED_RVA: 0x5333cb4
        void IScrollHandler.OnScroll(PointerEventData eventData)
        {
            if (!draggable)
            {
                return;
            }
            Vector2 delta = eventData.scrollDelta;
            delta.y *= -1f;
            float scrollDelta = scrollDirection == ScrollDirection.Horizontal
                ? (Mathf.Abs(delta.y) > Mathf.Abs(delta.x) ? delta.y : delta.x)
                : (Mathf.Abs(delta.x) > Mathf.Abs(delta.y) ? delta.x : delta.y);
            if (eventData.IsScrolling())
            {
                scrolling = true;
            }
            float position = currentPosition + scrollDelta / ViewportSize * scrollSensitivity;
            if (movementType == MovementType.Clamped)
            {
                position += CalculateOffset(position);
            }
            if (autoScrollState.Enable)
            {
                autoScrollState.Reset();
            }
            UpdatePosition(position);
        }

        // PORTED_RVA: 0x5333e00
        void IBeginDragHandler.OnBeginDrag(PointerEventData eventData)
        {
            if (!draggable || eventData.button != PointerEventData.InputButton.Left)
            {
                return;
            }
            hold = false;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(viewport, eventData.position, eventData.pressEventCamera, out beginDragPointerPosition);
            scrollStartPosition = currentPosition;
            dragging = true;
            autoScrollState.Reset();
        }

        // PORTED_RVA: 0x5333edc
        void IDragHandler.OnDrag(PointerEventData eventData)
        {
            if (!draggable || eventData.button != PointerEventData.InputButton.Left || !dragging)
            {
                return;
            }
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(viewport, eventData.position, eventData.pressEventCamera, out Vector2 dragPointerPosition))
            {
                return;
            }
            Vector2 pointerDelta = dragPointerPosition - beginDragPointerPosition;
            float position = (scrollDirection == ScrollDirection.Horizontal ? -pointerDelta.x : pointerDelta.y) / ViewportSize * scrollSensitivity + scrollStartPosition;
            float offset = CalculateOffset(position);
            position += offset;
            if (movementType == MovementType.Elastic && offset != 0f)
            {
                position -= _rubberAtTheEnd ? RubberDelta(offset, scrollSensitivity) : offset;
            }
            UpdatePosition(position);
        }

        // PORTED_RVA: 0x53340b8
        void IEndDragHandler.OnEndDrag(PointerEventData eventData)
        {
            if (!draggable || eventData.button != PointerEventData.InputButton.Left)
            {
                return;
            }
            dragging = false;
        }

        // PORTED_RVA: 0x5333dc4
        private float CalculateOffset(float position)
        {
            if (movementType == MovementType.Unrestricted)
            {
                return 0f;
            }
            if (position < 0f)
            {
                return -position;
            }
            if (position > totalCount - 1)
            {
                return totalCount - 1 - position;
            }
            return 0f;
        }

        // PORTED_RVA: 0x53332b4
        private void UpdatePosition(float position, bool updateScrollbar = true)
        {
            onValueChanged?.Invoke(currentPosition = position);
            if (scrollbar && updateScrollbar)
            {
                scrollbar.value = Mathf.Clamp01(position / Mathf.Max(totalCount - 1f, 0.0001f));
            }
        }

        // PORTED_RVA: 0x533394c
        private void UpdateSelection(int index)
        {
            onSelectionChanged?.Invoke(index);
        }

        // PORTED_RVA: 0x5334080
        private float RubberDelta(float overStretching, float viewSize)
        {
            return (1f - 1f / (Mathf.Abs(overStretching) * 0.55f / viewSize + 1f)) * viewSize * Mathf.Sign(overStretching);
        }

        // PORTED_RVA: 0x53340e0
        private void Update()
        {
            float deltaTime = Time.unscaledDeltaTime;
            float offset = CalculateOffset(currentPosition);
            if (autoScrollState.Enable)
            {
                float position;
                if (autoScrollState.Elastic)
                {
                    position = Mathf.SmoothDamp(currentPosition, currentPosition + offset, ref velocity, elasticity, float.PositiveInfinity, deltaTime);
                    if (Mathf.Abs(velocity) < 0.01f)
                    {
                        position = Mathf.Clamp(Mathf.RoundToInt(position), 0, totalCount - 1);
                        velocity = 0f;
                        autoScrollState.Complete();
                    }
                }
                else
                {
                    float alpha = Mathf.Clamp01((Time.unscaledTime - autoScrollState.StartTime) / Mathf.Max(autoScrollState.Duration, float.Epsilon));
                    position = Mathf.LerpUnclamped(scrollStartPosition, autoScrollState.EndPosition, autoScrollState.EasingFunction(alpha));
                    if (Mathf.Approximately(alpha, 1f))
                    {
                        autoScrollState.Complete();
                    }
                }
                UpdatePosition(position);
            }
            else if (!dragging && !scrolling && (!Mathf.Approximately(offset, 0f) || !Mathf.Approximately(velocity, 0f)))
            {
                float position = currentPosition;
                if (movementType == MovementType.Elastic && !Mathf.Approximately(offset, 0f))
                {
                    autoScrollState.Reset();
                    autoScrollState.Enable = true;
                    autoScrollState.Elastic = true;
                    UpdateSelection(Mathf.Clamp(Mathf.RoundToInt(position), 0, totalCount - 1));
                }
                else if (inertia)
                {
                    velocity *= Mathf.Pow(decelerationRate, deltaTime);
                    if (Mathf.Abs(velocity) < 0.001f)
                    {
                        velocity = 0f;
                    }
                    position += velocity * deltaTime;
                    if (snap.Enable && Mathf.Abs(velocity) < snap.VelocityThreshold)
                    {
                        ScrollTo(Mathf.RoundToInt(currentPosition), snap.Duration, snap.Easing);
                    }
                }
                else
                {
                    velocity = 0f;
                }
                if (!Mathf.Approximately(velocity, 0f))
                {
                    if (movementType == MovementType.Clamped)
                    {
                        offset = CalculateOffset(position);
                        position += offset;
                        if (Mathf.Approximately(position, 0f) || Mathf.Approximately(position, totalCount - 1f))
                        {
                            velocity = 0f;
                            UpdateSelection(Mathf.RoundToInt(position));
                        }
                    }
                    UpdatePosition(position);
                }
            }
            if (!autoScrollState.Enable && (dragging || scrolling) && inertia)
            {
                float newVelocity = (currentPosition - prevPosition) / deltaTime;
                velocity = Mathf.Lerp(velocity, newVelocity, deltaTime * 10f);
            }
            prevPosition = currentPosition;
            scrolling = false;
        }

        // PORTED_RVA: 0x5333844
        private float CalculateMovementAmount(float sourcePosition, float destPosition)
        {
            if (movementType != MovementType.Unrestricted)
            {
                return Mathf.Clamp(destPosition, 0, totalCount - 1) - sourcePosition;
            }
            float amount = CircularPosition(destPosition, totalCount) - CircularPosition(sourcePosition, totalCount);
            if (Mathf.Abs(amount) > totalCount * 0.5f)
            {
                amount = Mathf.Sign(-amount) * (totalCount - Mathf.Abs(amount));
            }
            return amount;
        }

        // PORTED_RVA: 0x53337f4
        private float CircularPosition(float p, int size)
        {
            return size < 1 ? 0f : p < 0f ? size - 1 + (p + 1f) % size : p % size;
        }

        // PORTED_RVA: 0x5334704
        public Scroller()
        {
        }
    }
}
