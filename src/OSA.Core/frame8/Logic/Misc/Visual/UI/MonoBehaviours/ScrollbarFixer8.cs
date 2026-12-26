// PORTED_CLASS: frame8.Logic.Misc.Visual.UI.MonoBehaviours.ScrollbarFixer8
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using frame8.Logic.Misc.Other.Extensions;

namespace frame8.Logic.Misc.Visual.UI.MonoBehaviours
{
    [RequireComponent(typeof(Scrollbar))]
    public class ScrollbarFixer8 : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IInitializePotentialDragHandler, IBeginDragHandler, IDragHandler, IPointerUpHandler, IEndDragHandler, IScrollRectProxy
    {
        private enum StateEnum
        {
            NONE = 0,
            PRE_DRAGGING = 1,
            DRAGGING = 2,
        }

        public bool hideWhenNotNeeded = true;
        public bool autoHide = true;
        [Tooltip("A CanvasGroup will be added to the Scrollbar, if not already present, and the fade effect will be achieved by changing its alpha property")]
        public bool autoHideFadeEffect = true;
        [Tooltip("The collapsing effect will change the localScale of the Scrollbar, so the pivot's position decides in what direction it'll grow/shrink.\n Note that sometimes a really nice effect is achieved by placing the pivot slightly outside the rect (the minimized scrollbar will move outside while collapsing)")]
        public bool autoHideCollapseEffect;
        [Tooltip("Used if autoHide is on. Duration in seconds")]
        public float autoHideTime = 1f;
        public float autoHideFadeEffectMinAlpha = 0.8f;
        public float autoHideCollapseEffectMinScale = 0.2f;
        [Range(0.01f, 1f)]
        public float minSize = 0.1f;
        [Range(0.01f, 1f)]
        [Tooltip("When using elasticity in the ScrollView and pulling the content outside bounds, this value determines how small can the scrollbar get")]
        public float minCompressedSize = 0.01f;
        [Range(0.01f, 1f)]
        public float maxSize = 1f;
        [Range(0.005f, 2f)]
        public float sizeUpdateInterval = 0.01f;
        [Tooltip("Used to prevent updates to be processed too often, in case this is a concern")]
        public int skippedFramesBetweenPositionChanges;
        [Tooltip("Enable this if the Scrollbar has any interractable children objects (Button, Image etc.), \nbecause they'll 'consume' some of the events that this script needs to function properly. \n\nHowever, sometimes you might want to keep this disabled even in the above case, but be \nwarned that we'll be in a slightly invalid state: 'pre-dragging' will start, but will \nnot end on 'pointer up' because the Scrollbar won't ever receive 'on pointer up' in the \nfirst place, it'll be 'consumed' by the respective child. Do your testing as this will \ncan be a problem in some cases")]
        public bool ignoreDragWithoutPointerDown;
        [Tooltip("If not assigned, will try to find a ScrollRect or an IScrollRectProxy in the parent. If viewport is assigned, the search starts from there")]
        public ScrollRect scrollRect;
        [Tooltip("If not assigned, will use the resolved scrollRect")]
        public RectTransform viewport;
        public UnityEvent OnScrollbarSizeChanged;
        private IScrollRectProxy _ExternalScrollRectProxy;
        private const float HIDE_EFFECT_START_DELAY_01 = 0.4f;
        private RectTransform _ScrollViewRT;
        private Scrollbar _Scrollbar;
        private CanvasGroup _CanvasGroupForFadeEffect;
        private bool _HorizontalScrollBar;
        private Vector3 _InitialScale = Vector3.one;
        private bool _Hidden;
        private bool _AutoHidden;
        private bool _HiddenNotNeeded;
        private double _LastValue;
        private float _TimeOnLastValueChange;
        private StateEnum _State;
        private IEnumerator _SlowUpdateCoroutine;
        private float _TransversalScaleOnLastDrag;
        private float _AlphaOnLastDrag;
        private bool _FullyInitialized;
        private int _FrameCountOnLastPositionUpdate;
        private bool _TriedToCallOnScrollbarSizeChangedAtLeastOnce;
        private int? _PrimaryEventID;
        private bool? _PointerDownReceivedForCurrentDrag;

        event Action<double> IScrollRectProxy.ScrollPositionChanged
        {
            // PORTED_RVA: 0x9023c80
            add { }
            // PORTED_RVA: 0x9023c84
            remove { }
        }

        public IScrollRectProxy externalScrollRectProxy
        {
            // PORTED_RVA: 0x9021f7c
            get { return _ExternalScrollRectProxy; }
            // PORTED_RVA: 0x9021f84
            set
            {
                _ExternalScrollRectProxy = value;
                if (_ExternalScrollRectProxy != null)
                {
                    if (scrollRect)
                    {
                        scrollRect.onValueChanged.RemoveListener(ScrollRect_OnValueChangedCalled);
                        scrollRect = null;
                    }
                }
            }
        }

        public bool IsInitialized
        {
            // PORTED_RVA: 0x90220ac
            get { return scrollRect != null; }
        }

        // PORTED_RVA: 0x902210c
        // PORTED_RVA: 0x9022114
        public Vector2 Velocity { get; set; }

        public bool IsHorizontal
        {
            // PORTED_RVA: 0x902211c
            get { return scrollRect.horizontal; }
        }

        public bool IsVertical
        {
            // PORTED_RVA: 0x9022134
            get { return scrollRect.vertical; }
        }

        public RectTransform Content
        {
            // PORTED_RVA: 0x902214c
            get { return scrollRect.content; }
        }

        public RectTransform Viewport
        {
            // PORTED_RVA: 0x9022164
            get { return scrollRect.viewport != null ? scrollRect.viewport : (scrollRect.transform as RectTransform); }
        }

        double IScrollRectProxy.ContentInsetFromViewportStart
        {
            // PORTED_RVA: 0x9022220
            get { return Content.GetInsetFromParentEdge(Viewport, ScrollRectProxy.GetStartEdge()); }
        }

        double IScrollRectProxy.ContentInsetFromViewportEnd
        {
            // PORTED_RVA: 0x9022374
            get { return Content.GetInsetFromParentEdge(Viewport, ScrollRectProxy.GetEndEdge()); }
        }

        public bool IsPreDragging
        {
            // PORTED_RVA: 0x9022414
            get { return _State == StateEnum.PRE_DRAGGING; }
        }

        public bool IsDragging
        {
            // PORTED_RVA: 0x9022424
            get { return _State == StateEnum.DRAGGING; }
        }

        public bool IsDraggingOrPreDragging
        {
            // PORTED_RVA: 0x9022434
            get { return _State == StateEnum.DRAGGING || _State == StateEnum.PRE_DRAGGING; }
        }

        private float Time
        {
            // PORTED_RVA: 0x9022448
            get { return UnityEngine.Time.unscaledTime; }
        }

        private IScrollRectProxy ScrollRectProxy
        {
            // PORTED_RVA: 0x90222c0
            get { return _ExternalScrollRectProxy == null ? this : _ExternalScrollRectProxy; }
        }

        private StateEnum State
        {
            // PORTED_RVA: 0x9022450
            get { return _State; }
            // PORTED_RVA: 0x9022458
            set { _State = value; }
        }

        GameObject IScrollRectProxy.gameObject
        {
            // PORTED_RVA: 0x9024594
            get { return gameObject; }
        }

        // PORTED_RVA: 0x9022460
        private void Awake()
        {
            if (autoHideTime == 0f)
                autoHideTime = 1f;

            _Scrollbar = GetComponent<Scrollbar>();
            _InitialScale = _Scrollbar.transform.localScale;
            _LastValue = _Scrollbar.value;
            _TimeOnLastValueChange = Time;
            _HorizontalScrollBar = _Scrollbar.direction == Scrollbar.Direction.LeftToRight || _Scrollbar.direction == Scrollbar.Direction.RightToLeft;

            Transform searchStartTransform = viewport == null ? transform.parent : viewport;

            if (_ExternalScrollRectProxy == null && scrollRect == null)
            {
                var cur = searchStartTransform;
                while (cur != null)
                {
                    var proxy = cur.GetComponent(typeof(IScrollRectProxy)) as IScrollRectProxy;
                    if (proxy != null)
                    {
                        externalScrollRectProxy = proxy;
                        break;
                    }

                    var sr = cur.GetComponent<ScrollRect>();
                    if (sr != null)
                    {
                        scrollRect = sr;
                        break;
                    }

                    cur = cur.parent;
                }
            }

            if (scrollRect)
            {
                _ScrollViewRT = scrollRect.transform as RectTransform;
                if (_HorizontalScrollBar)
                {
                    if (!scrollRect.horizontal)
                        throw new UnityException("ScrollbarFixer8: Can't use horizontal scrollbar with non-horizontal scrollRect");

                    if (scrollRect.horizontalScrollbar)
                    {
                        Debug.Log("ScrollbarFixer8: setting scrollRect.horizontalScrollbar to null (the whole point of using ScrollbarFixer8 is to NOT have any scrollbars assigned)");
                        scrollRect.horizontalScrollbar = null;
                    }

                    if (scrollRect.verticalScrollbar == _Scrollbar)
                    {
                        Debug.Log("ScrollbarFixer8: Can't use the same scrollbar for both vert and hor");
                        scrollRect.verticalScrollbar = null;
                    }
                }
                else
                {
                    if (!scrollRect.vertical)
                        throw new UnityException("Can't use vertical scrollbar with non-vertical scrollRect");

                    if (scrollRect.verticalScrollbar)
                    {
                        Debug.Log("ScrollbarFixer8: setting scrollRect.verticalScrollbar to null (the whole point of using ScrollbarFixer8 is to NOT have any scrollbars assigned)");
                        scrollRect.verticalScrollbar = null;
                    }

                    if (scrollRect.horizontalScrollbar == _Scrollbar)
                    {
                        Debug.Log("ScrollbarFixer8: Can't use the same scrollbar for both vert and hor");
                        scrollRect.horizontalScrollbar = null;
                    }
                }
            }

            if (scrollRect)
            {
                scrollRect.onValueChanged.AddListener(ScrollRect_OnValueChangedCalled);
                externalScrollRectProxy = scrollRect.GetComponent(typeof(IScrollRectProxy)) as IScrollRectProxy;
            }
            else
            {
                if (_ExternalScrollRectProxy == null)
                    externalScrollRectProxy = searchStartTransform.GetComponentInParent(typeof(IScrollRectProxy)) as IScrollRectProxy;

                if (_ExternalScrollRectProxy == null)
                {
                    if (viewport && searchStartTransform != viewport)
                        externalScrollRectProxy = viewport.GetComponentInParent(typeof(IScrollRectProxy)) as IScrollRectProxy;
                }

                if (_ExternalScrollRectProxy == null)
                {
                    if (enabled)
                    {
                        Debug.Log(GetType().Name + ": no scrollRect provided and found no " + typeof(IScrollRectProxy).Name + " component among ancestors. Disabling...");
                        enabled = false;
                    }
                    return;
                }

                _ScrollViewRT = _ExternalScrollRectProxy.gameObject.transform as RectTransform;
            }

            if (!viewport)
                viewport = _ScrollViewRT;

            if (autoHide)
                UpdateStartingValuesForAutoHideEffect();
        }

        // PORTED_RVA: 0x9022f44
        private void OnEnable()
        {
            ResetPointerEvent();
            _SlowUpdateCoroutine = SlowUpdate();
            StartCoroutine(_SlowUpdateCoroutine);
        }

        // PORTED_RVA: 0x9023008
        private void Update()
        {
            if (!_FullyInitialized)
                InitializeInFirstUpdate();

            if (!scrollRect && (_ExternalScrollRectProxy == null || !_ExternalScrollRectProxy.IsInitialized))
                return;

            if (State == StateEnum.NONE)
                UpdateOnNoDragging();
            else if (State == StateEnum.PRE_DRAGGING)
                UpdateOnPreDragging();
        }

        // PORTED_RVA: 0x9023220
        private void UpdateOnNoDragging()
        {
            double value = ScrollRectProxy.GetNormalizedPosition();
            _Scrollbar.value = (float)value;

            if (autoHide)
            {
                if (value == _LastValue)
                {
                    if (!_Hidden)
                    {
                        float t = Mathf.Clamp01((Time - _TimeOnLastValueChange) / autoHideTime);
                        if (t >= HIDE_EFFECT_START_DELAY_01)
                        {
                            float hideEffectT = (t - HIDE_EFFECT_START_DELAY_01) / (1f - HIDE_EFFECT_START_DELAY_01);
                            hideEffectT = hideEffectT * hideEffectT * hideEffectT;

                            if (CheckForAudoHideFadeEffectAndInitIfNeeded())
                                _CanvasGroupForFadeEffect.alpha = Mathf.Lerp(_AlphaOnLastDrag, autoHideFadeEffectMinAlpha, hideEffectT);

                            if (autoHideCollapseEffect)
                            {
                                Vector3 ls = transform.localScale;
                                ls[ScrollRectProxy.IsHorizontal ? 1 : 0] = Mathf.Lerp(_TransversalScaleOnLastDrag, autoHideCollapseEffectMinScale, hideEffectT);
                                transform.localScale = ls;
                            }
                        }

                        if (t == 1f)
                        {
                            _AutoHidden = true;
                            Hide();
                        }
                    }
                }
                else
                {
                    _TimeOnLastValueChange = Time;
                    _LastValue = value;
                    if (_Hidden && !_HiddenNotNeeded)
                        Show();
                }
            }
            else if (!hideWhenNotNeeded && _Hidden)
            {
                Show();
            }
        }

        // PORTED_RVA: 0x9023540
        private void UpdateOnPreDragging()
        {
            var _ = _PointerDownReceivedForCurrentDrag.Value;
            OnScrollRectValueChanged(false);
        }

        // PORTED_RVA: 0x902396c
        private void OnDisable()
        {
            if (_SlowUpdateCoroutine != null)
                StopCoroutine(_SlowUpdateCoroutine);
        }

        // PORTED_RVA: 0x9023980
        private void OnDestroy()
        {
            if (scrollRect)
                scrollRect.onValueChanged.RemoveListener(ScrollRect_OnValueChangedCalled);

            if (_ExternalScrollRectProxy != null)
                _ExternalScrollRectProxy.ScrollPositionChanged -= ExternalScrollRectProxy_OnScrollPositionChanged;
        }

        // PORTED_RVA: 0x9023b34
        private double GetOutsideBoundsAmountRaw()
        {
            if (ScrollRectProxy == null)
                return 0d;

            double amount = 0d;
            double startInset = ScrollRectProxy.ContentInsetFromViewportStart;
            if (startInset > 0d)
                amount += startInset;
            double endInset = ScrollRectProxy.ContentInsetFromViewportEnd;
            if (endInset > 0d)
                amount += endInset;

            return amount;
        }

        // PORTED_RVA: 0x9023c88
        public void SetNormalizedPosition(double normalizedPosition)
        {
            Debug.Log("SetNormalizedPosition: " + normalizedPosition);
            if (_HorizontalScrollBar)
                scrollRect.horizontalNormalizedPosition = (float)normalizedPosition;
            else
                scrollRect.verticalNormalizedPosition = (float)normalizedPosition;
        }

        // PORTED_RVA: 0x9023d68
        public double GetNormalizedPosition()
        {
            return _HorizontalScrollBar ? scrollRect.horizontalNormalizedPosition : scrollRect.verticalNormalizedPosition;
        }

        // PORTED_RVA: 0x9023da4
        public double GetContentSize()
        {
            return IsHorizontal ? Content.rect.width : Content.rect.height;
        }

        // PORTED_RVA: 0x9023e40
        public double GetViewportSize()
        {
            return IsHorizontal ? Viewport.rect.width : Viewport.rect.height;
        }

        // PORTED_RVA: 0x9023ee0
        public void StopMovement()
        {
            scrollRect.StopMovement();
        }

        // PORTED_RVA: 0x9023f00
        public void OnPointerDown(PointerEventData eventData)
        {
            _PointerDownReceivedForCurrentDrag = true;
        }

        // PORTED_RVA: 0x9023f64
        public void OnInitializePotentialDrag(PointerEventData eventData)
        {
            if (State == StateEnum.PRE_DRAGGING)
            {
                if (_PointerDownReceivedForCurrentDrag.Value)
                    return;

                ResetPointerEvent();
                if (ignoreDragWithoutPointerDown)
                    return;
            }

            if (_PrimaryEventID != null)
                return;

            if (_PointerDownReceivedForCurrentDrag == null)
                _PointerDownReceivedForCurrentDrag = false;

            if (!_PointerDownReceivedForCurrentDrag.Value && ignoreDragWithoutPointerDown)
                return;

            _PrimaryEventID = eventData.pointerId;
            if (_ExternalScrollRectProxy != null && _ExternalScrollRectProxy.IsInitialized)
                _ExternalScrollRectProxy.StopMovement();
            State = StateEnum.PRE_DRAGGING;
        }

        // PORTED_RVA: 0x9024180
        public void OnBeginDrag(PointerEventData eventData)
        {
            if (_PrimaryEventID == null || eventData.pointerId != _PrimaryEventID.Value)
                return;

            State = StateEnum.DRAGGING;
        }

        // PORTED_RVA: 0x90241f4
        public void OnDrag(PointerEventData eventData)
        {
            if (_PrimaryEventID == null || eventData.pointerId != _PrimaryEventID.Value)
                return;

            OnScrollRectValueChanged(false);
        }

        // PORTED_RVA: 0x9024274
        public void OnPointerUp(PointerEventData eventData)
        {
            if (_PrimaryEventID == null || eventData.pointerId != _PrimaryEventID.Value)
                return;

            FinishDrag();
        }

        // PORTED_RVA: 0x902440c
        public void OnEndDrag(PointerEventData eventData)
        {
            if (_PrimaryEventID == null || eventData.pointerId != _PrimaryEventID.Value)
                return;

            FinishDrag();
        }

        // PORTED_RVA: 0x90242f0
        private void FinishDrag()
        {
            if (_ExternalScrollRectProxy != null && _ExternalScrollRectProxy.IsInitialized)
                _ExternalScrollRectProxy.StopMovement();
            ResetPointerEvent();
        }

        // PORTED_RVA: 0x9022f8c
        private void ResetPointerEvent()
        {
            _PointerDownReceivedForCurrentDrag = null;
            _PrimaryEventID = null;
            State = StateEnum.NONE;
        }

        // PORTED_RVA: 0x9023128
        private void InitializeInFirstUpdate()
        {
            if (_ExternalScrollRectProxy != null)
                _ExternalScrollRectProxy.ScrollPositionChanged += ExternalScrollRectProxy_OnScrollPositionChanged;
            _FullyInitialized = true;
        }

        // PORTED_RVA: 0x9022f9c
        // PORTED_RVA: 0x9024488
        // PORTED_RVA: 0x902459c
        // PORTED_RVA: 0x90245a0
        // PORTED_RVA: 0x90249b0
        // PORTED_RVA: 0x90249b8
        // PORTED_RVA: 0x90249f0
        private IEnumerator SlowUpdate()
        {
            var waitAmount = new WaitForSecondsRealtime(sizeUpdateInterval);
            while (true)
            {
                yield return waitAmount;

                if (!enabled)
                    break;

                if (!_ScrollViewRT || !((scrollRect && scrollRect.content) || (_ExternalScrollRectProxy != null && _ExternalScrollRectProxy.IsInitialized)))
                    continue;

                double size = ScrollRectProxy.GetContentSize();
                float viewportSize = _HorizontalScrollBar ? viewport.rect.width : viewport.rect.height;
                double sizeSpanned;
                double rawRatio = 1d;
                if (double.IsInfinity(size) || size <= 0d || size == double.Epsilon)
                {
                    sizeSpanned = 1d;
                }
                else
                {
                    rawRatio = viewportSize / size;
                    sizeSpanned = ClampDouble(rawRatio, minSize, maxSize);
                    double outsideAmount = GetOutsideBoundsAmountRaw();
                    if (minCompressedSize < minSize)
                    {
                        if (outsideAmount < 0d)
                            outsideAmount = 0d;
                        sizeSpanned = LerpDouble(sizeSpanned, minCompressedSize, outsideAmount / viewportSize);
                    }
                }

                float oldSize = _Scrollbar.size;
                _Scrollbar.size = (float)sizeSpanned;
                float newSize = _Scrollbar.size;

                if (hideWhenNotNeeded)
                {
                    if (rawRatio > 0.99d)
                    {
                        if (!_Hidden)
                        {
                            _HiddenNotNeeded = true;
                            Hide();
                        }
                    }
                    else if (_Hidden && !_AutoHidden)
                    {
                        Show();
                    }
                }
                else if (!autoHide && _Hidden)
                {
                    Show();
                }

                if (oldSize != newSize || !_TriedToCallOnScrollbarSizeChangedAtLeastOnce)
                {
                    _TriedToCallOnScrollbarSizeChangedAtLeastOnce = true;
                    if (OnScrollbarSizeChanged != null)
                        OnScrollbarSizeChanged.Invoke();
                }
            }
        }

        // PORTED_RVA: 0x90236a4
        private void Hide()
        {
            _Hidden = true;
            if (!autoHide || _HiddenNotNeeded)
                gameObject.transform.localScale = Vector3.zero;
        }

        // PORTED_RVA: 0x902373c
        private void Show()
        {
            gameObject.transform.localScale = _InitialScale;
            _HiddenNotNeeded = _AutoHidden = _Hidden = false;
            if (CheckForAudoHideFadeEffectAndInitIfNeeded())
                _CanvasGroupForFadeEffect.alpha = 1f;
            UpdateStartingValuesForAutoHideEffect();
        }

        // PORTED_RVA: 0x9022e34
        private void UpdateStartingValuesForAutoHideEffect()
        {
            if (CheckForAudoHideFadeEffectAndInitIfNeeded())
                _AlphaOnLastDrag = _CanvasGroupForFadeEffect.alpha;
            if (autoHideCollapseEffect)
                _TransversalScaleOnLastDrag = transform.localScale[ScrollRectProxy.IsHorizontal ? 1 : 0];
        }

        // PORTED_RVA: 0x9023594
        private bool CheckForAudoHideFadeEffectAndInitIfNeeded()
        {
            if (autoHideFadeEffect && !_CanvasGroupForFadeEffect)
            {
                _CanvasGroupForFadeEffect = GetComponent<CanvasGroup>();
                if (!_CanvasGroupForFadeEffect)
                    _CanvasGroupForFadeEffect = gameObject.AddComponent<CanvasGroup>();
            }
            return autoHideFadeEffect;
        }

        // PORTED_RVA: 0x90244b0
        private void ScrollRect_OnValueChangedCalled(Vector2 _)
        {
            if (_ExternalScrollRectProxy == null)
                OnScrollRectValueChanged(true);
        }

        // PORTED_RVA: 0x90244c4
        private void ExternalScrollRectProxy_OnScrollPositionChanged(double _)
        {
            OnScrollRectValueChanged(true);
        }

        // PORTED_RVA: 0x90237a4
        private void OnScrollRectValueChanged(bool fromScrollRect)
        {
            if (!fromScrollRect)
            {
                ScrollRectProxy.StopMovement();
                if (_FrameCountOnLastPositionUpdate + skippedFramesBetweenPositionChanges < UnityEngine.Time.frameCount)
                {
                    ScrollRectProxy.SetNormalizedPosition(_Scrollbar.value);
                    _FrameCountOnLastPositionUpdate = UnityEngine.Time.frameCount;
                }
            }

            _TimeOnLastValueChange = Time;
            if (autoHide)
                UpdateStartingValuesForAutoHideEffect();

            if (!_HiddenNotNeeded && _Scrollbar.size < 1f)
                Show();
        }

        // PORTED_RVA: 0x90244cc
        private double ClampDouble(double t, double min, double max)
        {
            if (t < min)
                return min;
            if (t > max)
                return max;
            return t;
        }

        // PORTED_RVA: 0x90244ec
        private double LerpDouble(double a, double b, double t)
        {
            return a * (1d - t) + b * t;
        }

        // PORTED_RVA: 0x9024504
        public ScrollbarFixer8()
        {
        }
    }
}
