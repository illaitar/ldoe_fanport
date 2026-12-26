// PORTED_CLASS: Com.ForbiddenByte.OSA.Core.Snapper8
using System;
using UnityEngine;
using UnityEngine.UI;
using frame8.Logic.Misc.Visual.UI;
using frame8.Logic.Misc.Visual.UI.MonoBehaviours;

namespace Com.ForbiddenByte.OSA.Core
{
    public class Snapper8 : MonoBehaviour
    {
        public float snapWhenSpeedFallsBelow = 50f;
        public float viewportSnapPivot01 = 0.5f;
        public float itemSnapPivot01 = 0.5f;
        public float snapDuration = 0.3f;
        public float snapAllowedError = 1f;
        public Scrollbar scrollbar;
        [Tooltip("If the current drag distance is not enough to change the currently centered item, snapping to the next item will still occur if the current speed is bigger than this. Set to a negative value to disable (default). This was initially useful for things like page views")]
        public float minSpeedToAllowSnapToNext = -1f;
        public bool skipIfReachedExtremity = true;
        private IOSA _Adapter;
        private ScrollbarFixer8 _ScrollbarFixer;
        private bool _SnappingDoneAndEndSnappingEventPending;
        private bool _SnapNeeded;
        private bool _SnappingCancelled;
        private Func<float> _GetSignedAbstractSpeed;
        private int _LastSnappedItemIndex = -1;
        private bool _SnapToNextOnlyEnabled;
        private bool _StartCalled;
        private Canvas _Canvas;
        private RectTransform _CanvasRT;
        private bool _TriedToGetCanvasAtLeastOnce;
        private int _LastItemIndexUnFinishedSnap = -1;

        // PORTED_RVA: 0x9030714
        // PORTED_RVA: 0x90307b0
        public event Action SnappingStarted;

        // PORTED_RVA: 0x903084c
        // PORTED_RVA: 0x90308e8
        public event Action SnappingEndedOrCancelled;

        public IOSA Adapter
        {
            // PORTED_RVA: 0x9030984
            set
            {
                if (_Adapter == value)
                    return;

                if (_Adapter != null)
                {
                    _Adapter.ScrollPositionChanged -= OnScrolled;
                    _Adapter.ItemsRefreshed -= OnItemsRefreshed;
                }

                _Adapter = value;

                if (_Adapter != null)
                {
                    _Adapter.ScrollPositionChanged += OnScrolled;
                    _Adapter.ItemsRefreshed += OnItemsRefreshed;
                }
            }
        }

        // PORTED_RVA: 0x9030c9c
        // PORTED_RVA: 0x9030ca4
        public bool SnappingInProgress { get; private set; }

        private bool IsAdapterDragInProgress
        {
            // PORTED_RVA: 0x9030cac
            get { return _Adapter != null && _Adapter.IsDragging; }
        }

        private bool IsScrollbarDragInProgress
        {
            // PORTED_RVA: 0x9030d5c
            get { return _ScrollbarFixer != null && _ScrollbarFixer.IsDraggingOrPreDragging; }
        }

        // PORTED_RVA: 0x9030de8
        private void Start()
        {
            if (minSpeedToAllowSnapToNext < 0f)
                minSpeedToAllowSnapToNext = float.MaxValue;
            _SnapToNextOnlyEnabled = minSpeedToAllowSnapToNext != float.MaxValue;

            if (scrollbar)
            {
                _ScrollbarFixer = scrollbar.GetComponent<ScrollbarFixer8>();
                if (!_ScrollbarFixer)
                    throw new OSAException("ScrollbarFixer8 should be attached to Scrollbar");
            }

            if (scrollbar)
                scrollbar.onValueChanged.AddListener(OnScrollbarValueChanged);

            _StartCalled = true;
        }

        // PORTED_RVA: 0x9030fc0
        private void OnDisable()
        {
            CancelSnappingIfInProgress();
        }

        // PORTED_RVA: 0x9030ff8
        private void OnDestroy()
        {
            if (scrollbar)
                scrollbar.onValueChanged.RemoveListener(OnScrollbarValueChanged);

            Adapter = null;
            SnappingStarted = null;
            SnappingEndedOrCancelled = null;
        }

        // PORTED_RVA: 0x9030fdc
        internal void CancelSnappingIfInProgress()
        {
            _SnappingDoneAndEndSnappingEventPending = false;
            _SnapNeeded = false;

            if (!SnappingInProgress)
                return;

            SnappingInProgress = false;
            _SnappingCancelled = true;
        }

        // PORTED_RVA: 0x9031100
        // PORTED_RVA: 0x90315f4
        // PORTED_RVA: 0x9031870
        // PORTED_RVA: 0x903191c
        // PORTED_RVA: 0x90319d0
        internal void StartSnappingIfNeeded()
        {
            if (!_StartCalled || !enabled)
                return;

            if (_SnappingDoneAndEndSnappingEventPending)
            {
                OnSnappingEndedOrCancelled();
                return;
            }

            if (_Adapter == null || !_Adapter.IsInitialized)
                return;

            if (_GetSignedAbstractSpeed == null)
            {
                if (_Adapter.BaseParameters.Orientation == BaseParams.OrientationEnum.HORIZONTAL)
                    _GetSignedAbstractSpeed = () => _Adapter.Velocity.x;
                else
                    _GetSignedAbstractSpeed = () => -_Adapter.Velocity.y;
            }

            float signedAbstractSpeed = _GetSignedAbstractSpeed();
            float speed = Mathf.Abs(signedAbstractSpeed);
            if (SnappingInProgress || !_SnapNeeded || speed >= snapWhenSpeedFallsBelow || IsAdapterDragInProgress || IsScrollbarDragInProgress)
                return;

            if (skipIfReachedExtremity)
            {
                float maxAllowedError = Mathf.Clamp(snapAllowedError, 1f, 20f);
                double maxInset = Math.Max(_Adapter.ContentVirtualInsetFromViewportStart, _Adapter.ContentVirtualInsetFromViewportEnd);
                if (Math.Abs(maxInset) <= maxAllowedError)
                    return;
            }

            float distanceToTarget;
            var middle = GetMiddleVH(out distanceToTarget);
            if (middle == null)
                return;

            _SnapNeeded = false;
            if (distanceToTarget <= snapAllowedError)
                return;

            int indexToSnapTo = middle.ItemIndex;
            if (speed >= minSpeedToAllowSnapToNext &&
                (indexToSnapTo == _LastSnappedItemIndex || _LastSnappedItemIndex == -1 || indexToSnapTo == _LastItemIndexUnFinishedSnap))
            {
                bool cantLoop = !_Adapter.BaseParameters.effects.LoopItems || _Adapter.GetContentSizeToViewportRatio() <= 1d;
                int count = _Adapter.GetItemsCount();
                if (signedAbstractSpeed >= 0f)
                {
                    if (indexToSnapTo == 0 && cantLoop)
                        return;
                    indexToSnapTo = (count + indexToSnapTo - 1) % count;
                }
                else
                {
                    if (indexToSnapTo == count - 1 && cantLoop)
                        return;
                    indexToSnapTo = (indexToSnapTo + 1) % count;
                }
            }
            else
            {
                indexToSnapTo = middle.ItemIndex;
            }

            _SnappingCancelled = false;
            bool continuteAnimation = true;
            bool doneNaturally = false;
            bool cancelledOrEnded = false;
            _LastItemIndexUnFinishedSnap = indexToSnapTo;
            _Adapter.SmoothScrollTo(
                indexToSnapTo,
                snapDuration,
                viewportSnapPivot01,
                itemSnapPivot01,
                progress =>
                {
                    continuteAnimation = true;
                    doneNaturally = progress == 1f;
                    if (doneNaturally || _SnappingCancelled || IsAdapterDragInProgress || IsScrollbarDragInProgress)
                    {
                        cancelledOrEnded = true;
                        continuteAnimation = false;
                        if (SnappingInProgress)
                        {
                            SnappingInProgress = false;
                            _LastSnappedItemIndex = indexToSnapTo;
                            _SnappingDoneAndEndSnappingEventPending = true;
                            if (doneNaturally)
                                _LastItemIndexUnFinishedSnap = -1;
                        }
                    }

                    return continuteAnimation;
                },
                null,
                true
            );

            if (!cancelledOrEnded)
            {
                SnappingInProgress = true;
                OnSnappingStarted();
            }
            else if (doneNaturally)
            {
                _LastItemIndexUnFinishedSnap = -1;
            }
        }

        // PORTED_RVA: 0x9031638
        private Canvas FindOrGetCanvas()
        {
            if (!_TriedToGetCanvasAtLeastOnce)
            {
                _TriedToGetCanvasAtLeastOnce = true;
                _Canvas = GetComponentInParent<Canvas>();
            }

            return _Canvas;
        }

        // PORTED_RVA: 0x90316b4
        private RectTransform FindOrGetCanvasRT()
        {
            if (!_TriedToGetCanvasAtLeastOnce)
            {
                _TriedToGetCanvasAtLeastOnce = true;
                _CanvasRT = FindOrGetCanvas().transform as RectTransform;
            }

            return _CanvasRT;
        }

        // PORTED_RVA: 0x9027dc4
        public AbstractViewsHolder GetMiddleVH(out float distanceToTarget)
        {
            return _Adapter.GetViewsHolderClosestToViewportLongitudinalNormalizedAbstractPoint(
                FindOrGetCanvas(),
                FindOrGetCanvasRT(),
                viewportSnapPivot01,
                itemSnapPivot01,
                out distanceToTarget
            );
        }

        // PORTED_RVA: 0x9031754
        private void OnScrolled(double _)
        {
            if (!SnappingInProgress)
            {
                _SnapNeeded = true;
                if (_SnapToNextOnlyEnabled && !IsScrollbarDragInProgress && !IsAdapterDragInProgress)
                    UpdateLastSnappedIndexFromMiddleVH();
            }
        }

        // PORTED_RVA: 0x90317f0
        private void OnScrollbarValueChanged(float _)
        {
            if (IsScrollbarDragInProgress)
                CancelSnappingIfInProgress();
        }

        // PORTED_RVA: 0x9031820
        private void OnItemsRefreshed(int newCount, int prevCount)
        {
            if (newCount != prevCount && _SnapToNextOnlyEnabled)
                UpdateLastSnappedIndexFromMiddleVH();
        }

        // PORTED_RVA: 0x90317a0
        private void UpdateLastSnappedIndexFromMiddleVH()
        {
            float _;
            var middle = GetMiddleVH(out _);
            _LastSnappedItemIndex = middle == null ? -1 : middle.ItemIndex;
            _LastItemIndexUnFinishedSnap = -1;
        }

        // PORTED_RVA: 0x903161c
        private void OnSnappingStarted()
        {
            if (SnappingStarted != null)
                SnappingStarted();
        }

        // PORTED_RVA: 0x90315fc
        private void OnSnappingEndedOrCancelled()
        {
            _SnappingDoneAndEndSnappingEventPending = false;
            if (SnappingEndedOrCancelled != null)
                SnappingEndedOrCancelled();
        }

        // PORTED_RVA: 0x9031838
        public Snapper8()
        {
        }
    }
}
