// PORTED_CLASS: Com.ForbiddenByte.OSA.Util.PullToRefresh.PullToRefreshBehaviour
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using frame8.Logic.Misc.Other.Extensions;
using frame8.Logic.Misc.Visual.UI;

namespace Com.ForbiddenByte.OSA.Util.PullToRefresh
{
    public class PullToRefreshBehaviour : global::UnityEngine.MonoBehaviour, global::frame8.Logic.Misc.Visual.UI.IScrollRectProxy, global::UnityEngine.EventSystems.IBeginDragHandler, global::UnityEngine.EventSystems.IEventSystemHandler, global::UnityEngine.EventSystems.IDragHandler, global::UnityEngine.EventSystems.IEndDragHandler
    {
        private enum StateEnum
        {
            NONE = 0,
            DRAGGING_WAITING_FOR_PULL = 1,
            PULLING_WAITING_FOR_RELEASE = 2,
            AFTER_RELEASE_WAITING_FOR_GIZMO_TO_HIDE = 3,
        }

        [global::System.Serializable]
        public class UnityEventFloat : global::UnityEngine.Events.UnityEvent<float>
        {
            // PORTED_RVA: 0x903ff00
            public UnityEventFloat()
            {
            }
        }

        [global::UnityEngine.SerializeField]
        [global::UnityEngine.RangeAttribute(0.1f, 1f)]
        [global::UnityEngine.TooltipAttribute("The normalized distance relative to screen size. Always between 0 and 1")]
        private float _PullAmountNormalized = 0.25f;
        [global::UnityEngine.SerializeField]
        [global::UnityEngine.TooltipAttribute("If null, will try to GetComponentInChildren()")]
        private global::Com.ForbiddenByte.OSA.Util.PullToRefresh.PullToRefreshGizmo _RefreshGizmo;
        [global::UnityEngine.SerializeField]
        private bool _AllowPullFromEnd;
        [global::UnityEngine.SerializeField]
        [global::UnityEngine.TooltipAttribute("If false, you'll need to call HideGizmo() manually after pull. Subscribe to PullToRefreshBehaviour.OnRefresh event to know when a refresh event occurred")]
        private bool _AutoHideRefreshGizmo = true;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.AudioClip _SoundOnPreRefresh;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.AudioClip _SoundOnRefresh;
        [global::UnityEngine.TooltipAttribute("Unity event fired when the pull was released")]
        public global::UnityEngine.Events.UnityEvent OnRefresh;
        [global::UnityEngine.TooltipAttribute("Same as OnRefresh, but also gives you the refresh sign.\n1 = top, -1 = bottom")]
        public global::Com.ForbiddenByte.OSA.Util.PullToRefresh.PullToRefreshBehaviour.UnityEventFloat OnRefreshWithSign;
        [global::UnityEngine.TooltipAttribute("Unity event (editable in inspector) fired when each frame the click/finger is dragged after it has touched the ScrollView.\nNegative values indicate pulling from end")]
        public global::Com.ForbiddenByte.OSA.Util.PullToRefresh.PullToRefreshBehaviour.UnityEventFloat OnPullProgress;
        public global::frame8.Logic.Misc.Visual.UI.IScrollRectProxy externalScrollRectProxy;
        private global::UnityEngine.UI.ScrollRect _ScrollRect;
        private float _ResolvedAVGScreenSize;
        private bool _PlayedPreSoundForCurrentDrag;
        private global::UnityEngine.RectTransform _RT;
        private int _CurrentDragSign;
        private global::Com.ForbiddenByte.OSA.Util.PullToRefresh.PullToRefreshBehaviour.StateEnum _State;
        public event global::System.Action<double> ScrollPositionChanged = delegate { };

        // PORTED_RVA: 0x903e8c0
        public bool IsInitialized
        {
            get => _ScrollRect != null;
        }

        public global::UnityEngine.Vector2 Velocity { get; set; }

        // PORTED_RVA: 0x903e930
        public bool IsHorizontal
        {
            get => _ScrollRect.horizontal;
        }

        // PORTED_RVA: 0x903e948
        public bool IsVertical
        {
            get => _ScrollRect.vertical;
        }

        // PORTED_RVA: 0x903e960
        public global::UnityEngine.RectTransform Content
        {
            get => _ScrollRect.content;
        }

        // PORTED_RVA: 0x903e978
        public global::UnityEngine.RectTransform Viewport
        {
            get => _ScrollRect.viewport;
        }

        // PORTED_RVA: 0x903e990
        double global::frame8.Logic.Misc.Visual.UI.IScrollRectProxy.ContentInsetFromViewportStart
        {
            get => _ScrollRect.content.GetInsetFromParentEdge(_ScrollRect.viewport, ScrollRectProxy.GetStartEdge());
        }

        // PORTED_RVA: 0x903ea40
        double global::frame8.Logic.Misc.Visual.UI.IScrollRectProxy.ContentInsetFromViewportEnd
        {
            get => _ScrollRect.content.GetInsetFromParentEdge(_ScrollRect.viewport, ScrollRectProxy.GetEndEdge());
        }

        // PORTED_RVA: 0x903ea30
        private global::frame8.Logic.Misc.Visual.UI.IScrollRectProxy ScrollRectProxy
        {
            get => externalScrollRectProxy ?? this;
        }

        // PORTED_RVA: 0x903fef8
        global::UnityEngine.GameObject global::frame8.Logic.Misc.Visual.UI.IScrollRectProxy.gameObject
        {
            get => gameObject;
        }

        // PORTED_RVA: 0x903ec40
        private void Awake()
        {
            _RT = transform as global::UnityEngine.RectTransform;
            _ResolvedAVGScreenSize = (global::UnityEngine.Screen.width + global::UnityEngine.Screen.height) / 2f;
            _ScrollRect = GetComponent<global::UnityEngine.UI.ScrollRect>();
            _RefreshGizmo = GetComponentInChildren<global::Com.ForbiddenByte.OSA.Util.PullToRefresh.PullToRefreshGizmo>();
            if (_ScrollRect)
            {
                externalScrollRectProxy = _ScrollRect.GetComponent(typeof(global::frame8.Logic.Misc.Visual.UI.IScrollRectProxy)) as global::frame8.Logic.Misc.Visual.UI.IScrollRectProxy;
            }
            else
            {
                externalScrollRectProxy = GetComponentInParent(typeof(global::frame8.Logic.Misc.Visual.UI.IScrollRectProxy)) as global::frame8.Logic.Misc.Visual.UI.IScrollRectProxy;
                if (externalScrollRectProxy == null && enabled)
                {
                    global::UnityEngine.Debug.Log(GetType().Name + ": no scrollRect provided and found no " + typeof(global::frame8.Logic.Misc.Visual.UI.IScrollRectProxy).Name + " component among ancestors. Disabling...");
                    enabled = false;
                }
            }
        }

        // PORTED_RVA: 0x903efa4
        public void SetNormalizedPosition(double normalizedPosition)
        {
        }

        // PORTED_RVA: 0x903efa8
        public double GetNormalizedPosition()
        {
            if (_ScrollRect.horizontal)
                return _ScrollRect.horizontalNormalizedPosition;
            return _ScrollRect.verticalNormalizedPosition;
        }

        // PORTED_RVA: 0x903efe0
        public double GetContentSize()
        {
            var rect = _RT.rect;
            return _ScrollRect.horizontal ? rect.width : rect.height;
        }

        // PORTED_RVA: 0x903f06c
        public double GetViewportSize()
        {
            var rect = _ScrollRect.viewport.rect;
            return _ScrollRect.horizontal ? rect.width : rect.height;
        }

        // PORTED_RVA: 0x903f100
        public void StopMovement()
        {
            _ScrollRect.StopMovement();
        }

        // PORTED_RVA: 0x903f120
        public void OnBeginDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (eventData.button != global::UnityEngine.EventSystems.PointerEventData.InputButton.Left)
                return;
            if (!isActiveAndEnabled)
                return;
            if (_State != global::Com.ForbiddenByte.OSA.Util.PullToRefresh.PullToRefreshBehaviour.StateEnum.NONE)
                return;
            if (_RefreshGizmo.IsShown)
                return;
            if (!ScrollRectProxy.IsInitialized)
                return;

            GetDragAmountNormalized(eventData, out double total, out _);
            if (!_AllowPullFromEnd && total < 0.0)
                return;

            _PlayedPreSoundForCurrentDrag = false;
            _CurrentDragSign = global::System.Math.Sign(total);
            _State = global::Com.ForbiddenByte.OSA.Util.PullToRefresh.PullToRefreshBehaviour.StateEnum.DRAGGING_WAITING_FOR_PULL;
        }

        // PORTED_RVA: 0x903f3dc
        public void OnDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (eventData.button != global::UnityEngine.EventSystems.PointerEventData.InputButton.Left)
                return;
            if (!isActiveAndEnabled)
                return;
            if (!ScrollRectProxy.IsInitialized)
                return;

            if (_State != global::Com.ForbiddenByte.OSA.Util.PullToRefresh.PullToRefreshBehaviour.StateEnum.PULLING_WAITING_FOR_RELEASE)
            {
                if (_State != global::Com.ForbiddenByte.OSA.Util.PullToRefresh.PullToRefreshBehaviour.StateEnum.DRAGGING_WAITING_FOR_PULL)
                    return;
                if (IsContentBiggerThanViewport() && !IsScrollRectAtTarget(_CurrentDragSign))
                    return;
                _State = global::Com.ForbiddenByte.OSA.Util.PullToRefresh.PullToRefreshBehaviour.StateEnum.PULLING_WAITING_FOR_RELEASE;
            }

            if (IsContentBiggerThanViewport() && !IsScrollRectAtTarget(_CurrentDragSign))
            {
                HideGizmoInternal();
                _State = global::Com.ForbiddenByte.OSA.Util.PullToRefresh.PullToRefreshBehaviour.StateEnum.DRAGGING_WAITING_FOR_PULL;
                return;
            }

            GetDragAmountNormalized(eventData, out double total, out _);
            if (global::System.Math.Sign(total) != _CurrentDragSign)
                return;

            ShowGizmoIfNeeded();
            if (_RefreshGizmo)
                _RefreshGizmo.OnPull(total);
            if (OnPullProgress != null)
                OnPullProgress.Invoke((float)total);

            if (global::System.Math.Abs(total) >= 1.0 && !_PlayedPreSoundForCurrentDrag)
            {
                _PlayedPreSoundForCurrentDrag = true;
                if (_SoundOnPreRefresh)
                    global::UnityEngine.AudioSource.PlayClipAtPoint(_SoundOnPreRefresh, global::UnityEngine.Camera.main.transform.position);
            }
        }

        // PORTED_RVA: 0x903fab8
        public void OnEndDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (eventData.button != global::UnityEngine.EventSystems.PointerEventData.InputButton.Left)
                return;
            if (!ScrollRectProxy.IsInitialized)
                return;

            if (_State == global::Com.ForbiddenByte.OSA.Util.PullToRefresh.PullToRefreshBehaviour.StateEnum.DRAGGING_WAITING_FOR_PULL)
            {
                HideGizmoInternal();
                _State = global::Com.ForbiddenByte.OSA.Util.PullToRefresh.PullToRefreshBehaviour.StateEnum.NONE;
                return;
            }

            if (_State != global::Com.ForbiddenByte.OSA.Util.PullToRefresh.PullToRefreshBehaviour.StateEnum.PULLING_WAITING_FOR_RELEASE)
                return;

            bool cancelled = false;
            if (!isActiveAndEnabled || (IsContentBiggerThanViewport() && !IsScrollRectAtTarget(_CurrentDragSign)))
            {
                cancelled = true;
            }
            else
            {
                GetDragAmountNormalized(eventData, out double total, out _);
                if (global::System.Math.Sign(total) != _CurrentDragSign || global::System.Math.Abs(total) < 1.0)
                {
                    cancelled = true;
                }
                else
                {
                    if (OnRefresh != null)
                        OnRefresh.Invoke();
                    if (OnRefreshWithSign != null)
                        OnRefreshWithSign.Invoke(_CurrentDragSign);
                    if (_RefreshGizmo)
                        _RefreshGizmo.OnRefreshed(_AutoHideRefreshGizmo);
                    if (_SoundOnRefresh)
                        global::UnityEngine.AudioSource.PlayClipAtPoint(_SoundOnRefresh, global::UnityEngine.Camera.main.transform.position);
                }
            }

            if (cancelled)
            {
                if (_RefreshGizmo)
                    _RefreshGizmo.OnRefreshCancelled();
                _State = global::Com.ForbiddenByte.OSA.Util.PullToRefresh.PullToRefreshBehaviour.StateEnum.NONE;
            }

            if (_RefreshGizmo && _RefreshGizmo.IsShown)
            {
                if (_AutoHideRefreshGizmo)
                {
                    HideGizmoInternal();
                    _State = global::Com.ForbiddenByte.OSA.Util.PullToRefresh.PullToRefreshBehaviour.StateEnum.NONE;
                }
                else
                {
                    _State = global::Com.ForbiddenByte.OSA.Util.PullToRefresh.PullToRefreshBehaviour.StateEnum.AFTER_RELEASE_WAITING_FOR_GIZMO_TO_HIDE;
                }
            }
        }

        // PORTED_RVA: 0x903f81c
        private bool IsScrollRectAtTarget(int targetDragSign)
        {
            double pos = ScrollRectProxy.GetNormalizedPosition();
            if (ScrollRectProxy.IsHorizontal)
                pos = 1.0 - pos;

            if (targetDragSign == -1)
                return pos <= 0.0;
            if (targetDragSign == 1)
                return pos >= 1.0;
            return false;
        }

        // PORTED_RVA: 0x903f69c
        private bool IsContentBiggerThanViewport()
        {
            double contentSize = ScrollRectProxy.GetContentSize();
            var rect = _RT.rect;
            double viewportSize = ScrollRectProxy.IsHorizontal ? rect.width : rect.height;
            return contentSize > viewportSize;
        }

        // PORTED_RVA: 0x903fa18
        public void ShowGizmoIfNeeded()
        {
            if (_RefreshGizmo && !_RefreshGizmo.IsShown)
                _RefreshGizmo.IsShown = true;
        }

        // PORTED_RVA: 0x903fdd4
        public void HideGizmo()
        {
            HideGizmoInternal();
            if (_State == global::Com.ForbiddenByte.OSA.Util.PullToRefresh.PullToRefreshBehaviour.StateEnum.AFTER_RELEASE_WAITING_FOR_GIZMO_TO_HIDE)
                _State = global::Com.ForbiddenByte.OSA.Util.PullToRefresh.PullToRefreshBehaviour.StateEnum.NONE;
        }

        // PORTED_RVA: 0x903f990
        private void HideGizmoInternal()
        {
            if (_RefreshGizmo)
                _RefreshGizmo.IsShown = false;
        }

        // PORTED_RVA: 0x903f290
        private void GetDragAmountNormalized(global::UnityEngine.EventSystems.PointerEventData eventData, out double total, out double delta)
        {
            double denom = _PullAmountNormalized * _ResolvedAVGScreenSize;
            if (ScrollRectProxy.IsVertical)
            {
                total = -(eventData.position.y - eventData.pressPosition.y);
                delta = -eventData.delta.y;
            }
            else
            {
                total = eventData.position.x - eventData.pressPosition.x;
                delta = eventData.delta.x;
            }
            total /= denom;
            delta /= denom;
        }

        // PORTED_RVA: 0x903fdf8
        public PullToRefreshBehaviour()
        {
        }
    }
}
