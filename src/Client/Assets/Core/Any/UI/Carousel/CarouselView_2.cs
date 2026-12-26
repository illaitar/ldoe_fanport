// PORTED_CLASS: Assets.Core.Any.UI.Carousel.CarouselView`2
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any.UI.Scroll;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.Core.Any.UI.Carousel
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Image))]
    [RequireComponent(typeof(CarouselScroller))]
    public abstract class CarouselView<TData, TCell> : BaseScrollView<TData, CarouselContext<TData, TCell>>, ICarouselView<TData, TCell>, ICarouselView, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
        where TCell : CarouselCellBase<TData, TCell>
    {
        private const float FlickThreshold = 3f;

        [SerializeField]
        private Scroller _scroller;

        [SerializeField]
        private TCell _cellPrefab;

        [SerializeField]
        private Vector2 _cellSize = new Vector2(100f, 100f);

        [SerializeField]
        private float _cellSpacing = 30f;

        [SerializeField]
        private float _snapAnimationDuration = 0.2f;

        [SerializeField]
        private Ease _snapAnimationType = Ease.OutQuad;

        [SerializeField]
        private bool _autoScrollingEnabled;

        [SerializeField]
        private float _autoScrollingIntervalSec = 3f;

        [SerializeField]
        private bool _inverseAutoScrollingDirection;

        [SerializeField]
        private CarouselProgressView _progressView;

        [SerializeField]
        private bool _progressViewInteraction;

        private int _activeCellIndex = -1;
        private Coroutine _autoScrollCoroutine;
        private bool _scrollerDraggableCache;
        private Coroutine _scrollCoroutine;
        private int _draggingPinterId = -1;

        // PORTED_RVA: 0x81252c4
        protected override GameObject CellPrefab => _cellPrefab.gameObject;

        // PORTED_RVA: 0x81252dc
        public Scroller Scroller
        {
            get => _scroller;
            set => _scroller = value;
        }

        // PORTED_RVA: 0x81252ec
        public TCell CellPrefabInternal
        {
            get => _cellPrefab;
            set => _cellPrefab = value;
        }

        // PORTED_RVA: 0x81252fc
        public Vector2 CellSize
        {
            get => _cellSize;
            set => _cellSize = value;
        }

        // PORTED_RVA: 0x812530c
        public float CellSpacing
        {
            get => _cellSpacing;
            set => _cellSpacing = value;
        }

        // PORTED_RVA: 0x812531c
        public float SnapAnimationDuration
        {
            get => _snapAnimationDuration;
            set => _snapAnimationDuration = value;
        }

        // PORTED_RVA: 0x812532c
        public Ease SnapAnimationType
        {
            get => _snapAnimationType;
            set => _snapAnimationType = value;
        }

        // PORTED_RVA: 0x812533c
        public bool AutoScrollingEnabled
        {
            get => _autoScrollingEnabled;
            set => _autoScrollingEnabled = value;
        }

        // PORTED_RVA: 0x812534c
        public float AutoScrollingIntervalSec
        {
            get => _autoScrollingIntervalSec;
            set => _autoScrollingIntervalSec = value;
        }

        // PORTED_RVA: 0x812535c
        public bool InverseAutoScrollingDirection
        {
            get => _inverseAutoScrollingDirection;
            set => _inverseAutoScrollingDirection = value;
        }

        // PORTED_RVA: 0x812536c
        public CarouselProgressView ProgressView
        {
            get => _progressView;
            set => _progressView = value;
        }

        // PORTED_RVA: 0x812537c
        public bool ProgressViewInteraction
        {
            get => _progressViewInteraction;
            set => _progressViewInteraction = value;
        }

        // PORTED_RVA: 0x812538c
        private int ActiveCellPosition => Mathf.RoundToInt(_scroller.Position);

        // PORTED_RVA: 0x8125724
        public ActiveCellChangedDelegate ActiveCellChanged { get; set; }

        // PORTED_RVA: 0x8125734
        public ICarouselView.CarouselDataChangedDelegate DataChanged { get; set; }

        // PORTED_RVA: 0x8125744
        public CarouselCellInstantiatedDelegate<TData, TCell> CarouselCellInstantiated { get; set; }

        // PORTED_RVA: 0x8125754
        public CarouselCellRefreshedDelegate<TData, TCell> CarouselCellRefreshed { get; set; }

        // PORTED_RVA: 0x8125764
        public CarouselCellVisibilityChangedDelegate<TData, TCell> CarouselCellVisibilityChanged { get; set; }

        // PORTED_RVA: 0x8125774
        public int DataCount { get; private set; }

        // PORTED_RVA: 0x8125784
        public bool IsScrolling => _scrollCoroutine != null;

        // PORTED_RVA: 0x8125794
        public bool IsAutoScrolling => _autoScrollCoroutine != null;

        // PORTED_RVA: 0x81257a4
        public bool IsDragging => _draggingPinterId != -1;

        // PORTED_RVA: 0x81257b4
        public bool Draggable => _scroller.Draggable;

        // PORTED_RVA: 0x81257cc
        public int ActiveCellIndex => (int)GetCircularPosition(ActiveCellPosition);

        // PORTED_RVA: 0x8125840
        public ScrollDirection ScrollDirection => _scroller.ScrollDirection;

        // PORTED_RVA: 0x8125474
        private void OnEnable()
        {
            if (_progressView != null)
            {
                ActiveCellChanged += _progressView.SetActiveIndex;
            }
        }

        // PORTED_RVA: 0x8125574
        private void OnDisable()
        {
            if (_progressView != null)
            {
                ActiveCellChanged -= _progressView.SetActiveIndex;
            }
        }

        // PORTED_RVA: 0x8125674
        void IBeginDragHandler.OnBeginDrag(PointerEventData eventData)
        {
            if (!_scroller.Draggable || _draggingPinterId != -1)
            {
                return;
            }
            _scrollerDraggableCache = true;
            _draggingPinterId = eventData.pointerId;
            if (_scroller.ScrollDirection == ScrollDirection.Vertical)
            {
                if (Mathf.Abs(eventData.delta.x) > Mathf.Abs(eventData.delta.y))
                {
                    _scroller.Draggable = false;
                    return;
                }
            }
            else if (_scroller.ScrollDirection == ScrollDirection.Horizontal)
            {
                if (Mathf.Abs(eventData.delta.y) > Mathf.Abs(eventData.delta.x))
                {
                    _scroller.Draggable = false;
                    return;
                }
            }
            if (_scrollCoroutine != null)
            {
                StopScrolling();
            }
            if (_autoScrollCoroutine != null)
            {
                StopAutoScrolling();
            }
        }

        // PORTED_RVA: 0x8125858
        void ICarouselView<TData, TCell>.Setup(IList<TData> dataList)
        {
            Setup((IReadOnlyList<TData>)dataList);
        }

        // PORTED_RVA: 0x81258dc
        public void Setup(IReadOnlyList<TData> dataList)
        {
            DataCount = dataList.Count;
            IList<TData> list = dataList as IList<TData> ?? dataList.ToList();
            UpdateContents(list);
            _scroller.SetTotalCount(DataCount);
            DataChanged?.Invoke();
            if (_progressView != null)
            {
                _progressView.Setup(DataCount);
            }
        }

        // PORTED_RVA: 0x8125a7c
        public void Cleanup()
        {
            Setup(Array.Empty<TData>());
        }

        // PORTED_RVA: 0x8125b08
        public void ScrollToBefore(float duration, Ease easeType, Action onComplete = null)
        {
            int target = ActiveCellPosition - 1;
            if (!loop)
            {
                target = Mathf.Max(0, target);
            }
            ScrollTo(target, duration, easeType, onComplete);
        }

        // PORTED_RVA: 0x8125b78
        public void ScrollToAfter(float duration, Ease easeType, Action onComplete = null)
        {
            int target = ActiveCellPosition + 1;
            if (!loop)
            {
                target = Mathf.Min(DataCount - 1, target);
            }
            ScrollTo(target, duration, easeType, onComplete);
        }

        // PORTED_RVA: 0x8125bf0
        public void ScrollTo(float position, float duration, Ease easeType, Action onComplete = null)
        {
            if (duration <= 0f)
            {
                onComplete?.Invoke();
                return;
            }
            if (_scrollCoroutine != null)
            {
                StopScrolling();
            }
            _scrollCoroutine = StartCoroutine(ScrollRoutine(position, duration, easeType, () =>
            {
                _scrollCoroutine = null;
                onComplete?.Invoke();
            }));
        }

        // PORTED_RVA: 0x8125d80
        public void InstantScrollTo(float position)
        {
            _scroller.Position = GetCircularPosition(position);
        }

        // PORTED_RVA: 0x8125dec
        void IDragHandler.OnDrag(PointerEventData eventData)
        {
        }

        // PORTED_RVA: 0x8125df0
        void IEndDragHandler.OnEndDrag(PointerEventData eventData)
        {
            if (!_scrollerDraggableCache || _draggingPinterId != eventData.pointerId)
            {
                return;
            }
            int prev = Mathf.FloorToInt(_scroller.Position);
            int next = Mathf.CeilToInt(_scroller.Position);
            if (!loop)
            {
                prev = Mathf.Max(0, prev);
                next = Mathf.Min(DataCount - 1, next);
            }
            float delta = _scroller.ScrollDirection == ScrollDirection.Horizontal ? eventData.delta.x : eventData.delta.y;
            int target;
            if (delta < -FlickThreshold)
            {
                target = _scroller.ScrollDirection == ScrollDirection.Horizontal ? next : prev;
            }
            else if (delta > FlickThreshold)
            {
                target = _scroller.ScrollDirection == ScrollDirection.Horizontal ? prev : next;
            }
            else
            {
                target = ActiveCellPosition;
            }
            ScrollTo(target, _snapAnimationDuration, _snapAnimationType);
            if (_autoScrollingEnabled)
            {
                StartAutoScrolling();
            }
            _draggingPinterId = -1;
            _scroller.Draggable = _scrollerDraggableCache;
        }

        // PORTED_RVA: 0x8125fd4
        private void OnProgressViewElementClicked(int index)
        {
            if (!_progressViewInteraction)
            {
                return;
            }
            if (_autoScrollCoroutine != null)
            {
                StopAutoScrolling();
            }
            ScrollTo(index, _snapAnimationDuration, _snapAnimationType, () =>
            {
                if (_autoScrollingEnabled)
                {
                    StartAutoScrolling();
                }
            });
        }

        // PORTED_RVA: 0x81260a4
        private void StartAutoScrolling()
        {
            if (_autoScrollCoroutine != null)
            {
                StopAutoScrolling();
            }
            _autoScrollCoroutine = StartCoroutine(AutoScrollRoutine());
        }

        // PORTED_RVA: 0x8126104
        private IEnumerator AutoScrollRoutine()
        {
            while (true)
            {
                yield return new WaitForSeconds(_autoScrollingIntervalSec);
                int prev = ActiveCellPosition - 1;
                int next = ActiveCellPosition + 1;
                if (!loop)
                {
                    prev = Mathf.Max(0, prev);
                    next = Mathf.Min(DataCount - 1, next);
                }
                int target = _inverseAutoScrollingDirection ? prev : next;
                yield return ScrollRoutine(target, _snapAnimationDuration, _snapAnimationType);
            }
        }

        // PORTED_RVA: 0x8126180
        private IEnumerator ScrollRoutine(float position, float duration, Ease easeType, Action onComplete = null)
        {
            return AnimationUtils.CreateFloatAnimationRoutine(
                _scroller.Position,
                position,
                duration,
                easeType,
                x => _scroller.Position = x,
                () =>
                {
                    _scroller.Position = GetCircularPosition(position);
                    onComplete?.Invoke();
                });
        }

        // PORTED_RVA: 0x81262d4
        protected override void Initialize()
        {
            if (cellContainer == null)
            {
                cellContainer = transform;
            }
            RectTransform rectTransform = (RectTransform)cellContainer.transform;
            float carouselSize = _scroller.ScrollDirection == ScrollDirection.Horizontal
                ? rectTransform.rect.width
                : rectTransform.rect.height;
            float cellLength = _scroller.ScrollDirection == ScrollDirection.Horizontal
                ? _cellSize.x
                : _cellSize.y;
            float halfScale = 0.5f / carouselSize;
            cellInterval = (0.5f - (carouselSize - cellLength) * halfScale) + (_cellSpacing * halfScale);
            Context.CarouselSize = carouselSize;
            Context.CellSize = _cellSize;
            Context.ScrollDirection = _scroller.ScrollDirection;
            Context.CarouselCellInstantiated += CarouselCellInstantiated;
            Context.CarouselCellVisibilityChanged += CarouselCellVisibilityChanged;
            Context.CarouselCellRefreshedDelegate += CarouselCellRefreshed;
            _activeCellIndex = ActiveCellIndex;
            ActiveCellChanged?.Invoke(ActiveCellIndex);
            _scroller.OnValueChanged(OnScrolled);
            if (_autoScrollingEnabled)
            {
                StartAutoScrolling();
            }
            if (_progressView != null && _progressView is ClickableCarouselProgressView clickableProgressView)
            {
                clickableProgressView.ElementClicked += OnProgressViewElementClicked;
            }
        }

        // PORTED_RVA: 0x8126814
        private void OnScrolled(float position)
        {
            UpdatePosition(position);
            if (_activeCellIndex != ActiveCellIndex)
            {
                _activeCellIndex = ActiveCellIndex;
                ActiveCellChanged?.Invoke(ActiveCellIndex);
            }
        }

        // PORTED_RVA: 0x81268b4
        private void StopScrolling()
        {
            if (_scrollCoroutine != null)
            {
                StopCoroutine(_scrollCoroutine);
                _scrollCoroutine = null;
            }
        }

        // PORTED_RVA: 0x81268f8
        private void StopAutoScrolling()
        {
            if (_autoScrollCoroutine != null)
            {
                StopCoroutine(_autoScrollCoroutine);
                _autoScrollCoroutine = null;
            }
        }

        // PORTED_RVA: 0x812693c
        private float GetCircularPosition(float position)
        {
            if (DataCount < 1)
            {
                return 0f;
            }
            if (position < 0f)
            {
                return (DataCount - 1) + ((position + 1f) % DataCount);
            }
            return position % DataCount;
        }

        // PORTED_RVA: 0x8126990
        protected CarouselView()
        {
        }
    }
}
