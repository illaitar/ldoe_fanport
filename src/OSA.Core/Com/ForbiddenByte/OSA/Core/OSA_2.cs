// PORTED_CLASS: Com.ForbiddenByte.OSA.Core.OSA`2
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using frame8.Logic.Misc.Other;
using frame8.Logic.Misc.Other.Extensions;
using frame8.Logic.Misc.Visual.UI;
using Com.ForbiddenByte.OSA.Core.Data.Gallery;
using Com.ForbiddenByte.OSA.Core.SubComponents;
using Com.ForbiddenByte.OSA.Core.SubComponents.List;

namespace Com.ForbiddenByte.OSA.Core
{
    public abstract class OSA<TParams, TItemViewsHolder> : MonoBehaviour, IOSA, IScrollRectProxy, IInitializePotentialDragHandler, IEventSystemHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IScrollHandler
        where TParams : BaseParams
        where TItemViewsHolder : BaseItemViewsHolder
    {
        [SerializeField]
        protected TParams _Params;

        protected internal ItemsDescriptor _ItemsDesc;
        protected internal InternalState<TItemViewsHolder> _InternalState;
        protected internal List<TItemViewsHolder> _VisibleItems;
        protected internal double _AVGVisibleItemsCount;
        protected internal List<TItemViewsHolder> _RecyclableItems = new List<TItemViewsHolder>();
        protected internal List<TItemViewsHolder> _BufferredRecyclableItems = new List<TItemViewsHolder>();

        private int _VisibleItemsCount;
        private Coroutine _SmoothScrollCoroutine;
        private bool _SkipComputeVisibilityInUpdateOrOnScroll;
        private float _PrevGalleryEffectAmount;
        private bool _Initialized;
        private bool _SkipInitializationChecks;
        private bool _ForceRebuildLayoutScheduled;
        private bool _Rebuilding;
        private Vector2 _Velocity;
        private Vector2 _VelocityToAddOnDragEnd;
        private bool _IsDragging;
        private int _StackedDragSpeeds;
        private Vector2 _OnInitializePotentialDragPointerPosInCTSpace;
        private Vector2 _OnBeginDragPointerPosInCTSpace;
        private Vector2 _LastOnDragPointerPosInCTSpace;
        private float _LastOnDragTime;
        private float _LastOnEndDragTime;
        private ComputeVisibilityManager<TParams, TItemViewsHolder> _ComputeVisibilityManager;
        private ReleaseFromPullManager<TParams, TItemViewsHolder> _ReleaseFromPull;
        private NestingManager<TParams, TItemViewsHolder> _NestingManager;
        private NavigationManager<TParams, TItemViewsHolder> _NavigationManager;
        private int? _PrimaryEventID;
        private int? _PrimaryEventIDOnLast_OnInitializePotentialDrag;
        private Action _SmoothScrollOnDone;
        private SimpleViewportSnapshot _OnScrollViewSizeChanged_ViewportSnapshot;
        private ComputeVisibilityParams _ComputeVisibilityParams_Reusable_Empty = new ComputeVisibilityParams();
        private ComputeVisibilityParams _ComputeVisibilityParams_Reusable_DragUnchecked = new ComputeVisibilityParams();
        private ComputeVisibilityParams _ComputeVisibilityParams_Reusable_SetNormalizedScrollPos = new ComputeVisibilityParams();

        // PORTED_RVA: 0x75e1dc4
        // PORTED_RVA: 0x75e1e74
        public event Action<double> ScrollPositionChanged;

        // PORTED_RVA: 0x75e2080
        // PORTED_RVA: 0x75e211c
        public virtual event Action Initialized;

        // PORTED_RVA: 0x75e21b8
        // PORTED_RVA: 0x75e2268
        public virtual event Action<int, int> ItemsRefreshed;

        // PORTED_RVA: 0x75e2318
        // PORTED_RVA: 0x75e23b4
        public virtual event Action ScrollViewSizeChanged;

        public bool IsInitialized
        {
            // PORTED_RVA: 0x75e1f24
            get { return _Initialized; }
        }

        public Vector2 Velocity
        {
            // PORTED_RVA: 0x75e1f2c
            get { return _Velocity; }
            // PORTED_RVA: 0x75e1f34
            set
            {
                _Velocity = value;
                float div = _Velocity.magnitude / _Params.effects.MaxSpeed;
                if (div > 1f)
                    _Velocity /= div;
            }
        }

        public bool IsHorizontal
        {
            // PORTED_RVA: 0x75e1fe8
            get { return _Params.IsHorizontal; }
        }

        public bool IsVertical
        {
            // PORTED_RVA: 0x75e2000
            get { return !_Params.IsHorizontal; }
        }

        public RectTransform Content
        {
            // PORTED_RVA: 0x75e2028
            get { return _Params.Content; }
        }

        public RectTransform Viewport
        {
            // PORTED_RVA: 0x75e2040
            get { return _Params.Viewport; }
        }

        double IScrollRectProxy.ContentInsetFromViewportStart
        {
            // PORTED_RVA: 0x75e2058
            get { return ContentVirtualInsetFromViewportStart; }
        }

        double IScrollRectProxy.ContentInsetFromViewportEnd
        {
            // PORTED_RVA: 0x75e2070
            get { return ContentVirtualInsetFromViewportEnd; }
        }

        public BaseParams BaseParameters
        {
            // PORTED_RVA: 0x75e2450
            get { return _Params; }
        }

        public MonoBehaviour AsMonoBehaviour
        {
            // PORTED_RVA: 0x75e2458
            get { return this; }
        }

        public double ContentVirtualInsetFromViewportStart
        {
            // PORTED_RVA: 0x75e245c
            get { return _InternalState.ctVirtualInsetFromVPS_Cached; }
        }

        public double ContentVirtualInsetFromViewportEnd
        {
            // PORTED_RVA: 0x75e2474
            get { return _InternalState.CTVirtualInsetFromVPE_Cached; }
        }

        public int VisibleItemsCount
        {
            // PORTED_RVA: 0x75e2494
            get { return _VisibleItemsCount; }
            // PORTED_RVA: 0x75e249c
            internal set { _VisibleItemsCount = value; }
        }

        public int RecyclableItemsCount
        {
            // PORTED_RVA: 0x75e24a4
            get { return _RecyclableItems.Count; }
        }

        public int BufferedRecyclableItemsCount
        {
            // PORTED_RVA: 0x75e24bc
            get { return _BufferredRecyclableItems.Count; }
        }

        public bool IsDragging
        {
            // PORTED_RVA: 0x75e24d4
            get { return _IsDragging; }
        }

        public virtual bool InsertAtIndexSupported
        {
            // PORTED_RVA: 0x75e24dc
            get { return true; }
        }

        public virtual bool RemoveFromIndexSupported
        {
            // PORTED_RVA: 0x75e24e4
            get { return true; }
        }

        public float Time
        {
            // PORTED_RVA: 0x75e24ec
            get { return _Params.UseUnscaledTime ? UnityEngine.Time.unscaledTime : UnityEngine.Time.time; }
        }

        public float DeltaTime
        {
            // PORTED_RVA: 0x75e2514
            get { return _Params.UseUnscaledTime ? UnityEngine.Time.unscaledDeltaTime : UnityEngine.Time.deltaTime; }
        }

        public TParams Parameters
        {
            // PORTED_RVA: 0x75e253c
            get { return _Params; }
        }

        GameObject IScrollRectProxy.gameObject
        {
            // PORTED_RVA: 0x75ecbe4
            get { return gameObject; }
        }

        // PORTED_RVA: 0x75e2544
        protected virtual void Awake()
        {
        }

        // PORTED_RVA: 0x75e2548
        protected virtual void OnEnable()
        {
        }

        // PORTED_RVA: 0x75e254c
        protected virtual void Start()
        {
            if (!IsInitialized)
                Init();
        }

        // PORTED_RVA: 0x75e2568
        protected virtual void Update()
        {
            if (IsInitialized)
                MyUpdate();
        }

        // PORTED_RVA: 0x75e2584
        protected virtual void LateUpdate()
        {
            if (IsInitialized)
                MyLateUpdate();
        }

        // PORTED_RVA: 0x75e25a0
        protected virtual void OnDisable()
        {
            if (IsInitialized)
                MyOnDisable();
        }

        // PORTED_RVA: 0x75e25cc
        protected virtual void OnDestroy()
        {
            Dispose();
        }

        // PORTED_RVA: 0x75e25dc
        public void SetNormalizedPosition(double normalizedPosition)
        {
            double abstractNormPos = _Params.IsHorizontal ? 1d - normalizedPosition : normalizedPosition;
            bool _;
            SetVirtualAbstractNormalizedScrollPosition(abstractNormPos, true, out _, false);
        }

        // PORTED_RVA: 0x75e2654
        public double GetNormalizedPosition()
        {
            double abstractVirtNormPos = _InternalState.GetVirtualAbstractNormalizedScrollPosition();
            return _Params.IsHorizontal ? 1d - abstractVirtNormPos : abstractVirtNormPos;
        }

        // PORTED_RVA: 0x75e26ac
        public double GetContentSize()
        {
            return Math.Min(_InternalState.ctVirtualSize, float.MaxValue);
        }

        // PORTED_RVA: 0x75e2724
        public double GetViewportSize()
        {
            return _InternalState.vpSize;
        }

        // PORTED_RVA: 0x75e2744
        public virtual void OnInitializePotentialDrag(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left)
                return;

            if (_PrimaryEventID.HasValue)
                return;

            _PrimaryEventIDOnLast_OnInitializePotentialDrag = eventData.pointerId;

            if (_Params.ForwardDragToParents)
                _NestingManager.OnInitializePotentialDrag(eventData);

            if (!_Params.DragEnabled)
                return;

            float vel = _Velocity[_InternalState.hor0_vert1];
            float velToAdd = _VelocityToAddOnDragEnd[_InternalState.hor0_vert1];

            bool transient = _Params.effects.TransientSpeedBetweenDrags;
            bool keepVelocityToAdd = false;
            if (transient)
            {
                float dt = Mathf.Max(0f, Time - _LastOnEndDragTime);
                if (dt > 0f && Mathf.Abs(vel) > 1f && dt < 0.5f && Mathf.Sign(vel) == Mathf.Sign(velToAdd))
                    keepVelocityToAdd = true;

                if (_Params.effects.CutMovementOnPointerDown)
                {
                    if (keepVelocityToAdd)
                        _VelocityToAddOnDragEnd += _Velocity;
                    StopMovement();
                    StopScrollingIfAny();
                }
            }
            else
            {
                StopMovement();
            }

            if (!keepVelocityToAdd)
            {
                _VelocityToAddOnDragEnd = Vector2.zero;
                _StackedDragSpeeds = 0;
            }

            _OnInitializePotentialDragPointerPosInCTSpace = _InternalState.GetPointerPositionInCTSpace(eventData);
            _ReleaseFromPull.inProgress = false;
        }

        // PORTED_RVA: 0x75e2a20
        public virtual void OnBeginDrag(PointerEventData eventData)
        {
            if (!_PrimaryEventIDOnLast_OnInitializePotentialDrag.HasValue || _PrimaryEventID.HasValue)
                return;

            if (!_PrimaryEventIDOnLast_OnInitializePotentialDrag.HasValue || eventData.pointerId != _PrimaryEventIDOnLast_OnInitializePotentialDrag.Value)
                return;

            _PrimaryEventID = _PrimaryEventIDOnLast_OnInitializePotentialDrag.Value;

            if (_Params.ForwardDragToParents)
            {
                _NestingManager.OnBeginDrag(eventData);
                if (_NestingManager.CurrentDragCapturedByParent)
                    return;
            }

            if (!isActiveAndEnabled || !_Params.DragEnabled)
            {
                _PrimaryEventID = null;
                return;
            }

            _OnBeginDragPointerPosInCTSpace = _InternalState.GetPointerPositionInCTSpace(eventData);
            _LastOnDragPointerPosInCTSpace = _OnBeginDragPointerPosInCTSpace;

            if (_Params.effects.TransientSpeedBetweenDrags)
                _VelocityToAddOnDragEnd += _Velocity;

            _Velocity = Vector2.zero;
            _IsDragging = true;
            _LastOnDragTime = Time;
            _ReleaseFromPull.inProgress = false;
        }

        // PORTED_RVA: 0x75e2bd0
        public virtual void OnDrag(PointerEventData eventData)
        {
            if (!_PrimaryEventID.HasValue || eventData.pointerId != _PrimaryEventID.Value)
                return;

            if (_Params.ForwardDragToParents && _NestingManager.CurrentDragCapturedByParent)
            {
                _NestingManager.OnDrag(eventData);
                return;
            }

            if (!isActiveAndEnabled)
                return;

            if (!_Params.DragEnabled)
                return;

            Vector2 pointerInCTSpace = _InternalState.GetPointerPositionInCTSpace(eventData);
            double dragDelta = _InternalState.GetCTAbstractSpaceVectorLongitudinalComponentFromCTSpaceVector(pointerInCTSpace - _LastOnDragPointerPosInCTSpace);

            AllowContentOutsideBoundsMode allowOutsideBoundsMode;
            if (_Params.effects.ElasticMovement || (_Params.effects.LoopItems && _InternalState.VirtualScrollableArea > 0d))
                allowOutsideBoundsMode = AllowContentOutsideBoundsMode.ALLOW;
            else
                allowOutsideBoundsMode = AllowContentOutsideBoundsMode.DO_NOT_ALLOW;

            bool done;
            bool looped;
            Drag(dragDelta, allowOutsideBoundsMode, true, out done, out looped);

            if (_Params.effects.Inertia)
            {
                float dt = Time - _LastOnDragTime;
                if (dt == 0f)
                    dt = DeltaTime;

                float curVel = _Velocity[_InternalState.hor0_vert1];
                double deltaToUse;
                if (_LastOnDragPointerPosInCTSpace == _OnBeginDragPointerPosInCTSpace)
                {
                    deltaToUse = _InternalState.GetCTAbstractSpaceVectorLongitudinalComponentFromCTSpaceVector(pointerInCTSpace - _OnInitializePotentialDragPointerPosInCTSpace);
                }
                else
                {
                    deltaToUse = Math.Abs(dragDelta) < 1d ? 0d : dragDelta;
                }

                float newVel = (float)(((deltaToUse / dt) * _InternalState.hor1_vertMinus1 + curVel) * 0.5d);
                _Velocity[_InternalState.hor0_vert1] = Mathf.Clamp(newVel, -_Params.effects.MaxSpeed, _Params.effects.MaxSpeed);
            }

            _LastOnDragPointerPosInCTSpace = pointerInCTSpace;
            _LastOnDragTime = Time;
        }

        // PORTED_RVA: 0x75e2fcc
        public virtual void OnEndDrag(PointerEventData eventData)
        {
            if (!_PrimaryEventID.HasValue || eventData.pointerId != _PrimaryEventID.Value)
                return;

            _PrimaryEventID = null;
            _PrimaryEventIDOnLast_OnInitializePotentialDrag = null;

            if (_Params.ForwardDragToParents && _NestingManager.CurrentDragCapturedByParent)
            {
                _NestingManager.OnEndDrag(eventData);
                return;
            }

            _IsDragging = false;

            if (!isActiveAndEnabled)
                return;

            if (!_Params.DragEnabled)
                return;

            if (_Params.effects.Inertia)
            {
                float dtSinceLastOnDrag = Mathf.Max(0f, Time - _LastOnDragTime);
                float maxAllowedDt = Mathf.Max(0.1f, DeltaTime);
                bool zeroVel = true;
                if (dtSinceLastOnDrag <= maxAllowedDt)
                {
                    Vector2 pointerInCTSpace = _InternalState.GetPointerPositionInCTSpace(eventData);
                    double totalDelta = _InternalState.GetCTAbstractSpaceVectorLongitudinalComponentFromCTSpaceVector(pointerInCTSpace - _OnInitializePotentialDragPointerPosInCTSpace);
                    if (Math.Abs(totalDelta) >= 3d)
                    {
                        zeroVel = false;
                        float velToAdd = _VelocityToAddOnDragEnd[_InternalState.hor0_vert1];
                        float curVel = _Velocity[_InternalState.hor0_vert1];
                        if (Mathf.Sign(velToAdd) == Mathf.Sign(curVel))
                        {
                            _Velocity[_InternalState.hor0_vert1] = Mathf.Clamp((velToAdd + curVel) * (_StackedDragSpeeds + 1), -_Params.effects.MaxSpeed, _Params.effects.MaxSpeed);
                            if (_Params.effects.TransientSpeedBetweenDrags && _StackedDragSpeeds < 10)
                                _StackedDragSpeeds++;
                        }
                        else
                        {
                            _StackedDragSpeeds = 0;
                            _VelocityToAddOnDragEnd = Vector2.zero;
                        }
                    }
                }

                if (zeroVel)
                    _Velocity[_InternalState.hor0_vert1] = 0f;
            }

            _LastOnEndDragTime = Time;
        }

        // PORTED_RVA: 0x75e3320
        public virtual void OnScroll(PointerEventData eventData)
        {
            if (_IsDragging)
                return;

            if (_Params.ForwardDragToParents && !_NestingManager.CurrentDragCapturedByParent)
            {
                _NestingManager.OnScroll(eventData);
                if (_NestingManager.CurrentScrollConsumedByParent)
                    return;
            }

            if (!isActiveAndEnabled)
                return;

            if (!_Params.ScrollEnabled)
                return;

            Vector2 scrollDelta = eventData.scrollDelta;
            Vector2 scrollDeltaWithSens = scrollDelta;
            _Params.ApplyScrollSensitivityTo(ref scrollDeltaWithSens);

            float rawDelta;
            if (Mathf.Abs(scrollDelta.x) > Mathf.Abs(scrollDelta.y))
                rawDelta = scrollDeltaWithSens.x * _InternalState.hor1_vertMinus1;
            else
                rawDelta = scrollDeltaWithSens.y * -_InternalState.hor1_vertMinus1;

            if (rawDelta == 0f)
                return;

            StopMovement();
            Drag(rawDelta, AllowContentOutsideBoundsMode.DO_NOT_ALLOW, true, out _, out _);
        }

        // PORTED_RVA: 0x75e34a4
        public void Init()
        {
            if (!enabled || !gameObject.activeInHierarchy)
                throw new OSAException("Init should only be called when the GameObject is active in hierarchy and the OSA component is enabled");

            _Params.PrepareForInit(true);
            _Params.InitIfNeeded(this);
            _ReleaseFromPull = new ReleaseFromPullManager<TParams, TItemViewsHolder>(this);
            if (_Params.Snapper)
                _Params.Snapper.Adapter = this;

            _ItemsDesc = new ItemsDescriptor(_Params.DefaultItemSize);
            _InternalState = InternalState<TItemViewsHolder>.CreateFromSourceParamsOrThrow(_Params, _ItemsDesc);
            _InternalState.CacheScrollViewInfo();

            _NestingManager = new NestingManager<TParams, TItemViewsHolder>(this);
            _ComputeVisibilityManager = new ComputeVisibilityManager<TParams, TItemViewsHolder>(this);
            _NavigationManager = CreateNavigationManager();

            _VisibleItems = new List<TItemViewsHolder>();
            _AVGVisibleItemsCount = 0d;

            _SkipInitializationChecks = true;
            Refresh(false, false);
            _InternalState.UpdateLastProcessedCTVirtualInsetFromVPStart();
            bool _;
            SetVirtualAbstractNormalizedScrollPosition(1d, false, out _, false);
            OnScrollPositionChangedInternal();
            _SkipInitializationChecks = false;

            OnInitialized();
            if (_Initialized && Initialized != null)
                Initialized();
        }

        // PORTED_RVA: 0x75e3880
        public virtual void Refresh(bool contentPanelEndEdgeStationary = false, bool keepVelocity = false)
        {
            ChangeItemsCount(ItemCountChangeMode.RESET, _ItemsDesc.itemsCount, -1, contentPanelEndEdgeStationary, keepVelocity);
        }

        // PORTED_RVA: 0x75e38b8
        public virtual void ResetItems(int itemsCount, bool contentPanelEndEdgeStationary = false, bool keepVelocity = false)
        {
            ChangeItemsCount(ItemCountChangeMode.RESET, itemsCount, -1, contentPanelEndEdgeStationary, keepVelocity);
        }

        // PORTED_RVA: 0x75e38dc
        public virtual void InsertItems(int index, int itemsCount, bool contentPanelEndEdgeStationary = false, bool keepVelocity = false)
        {
            ChangeItemsCount(ItemCountChangeMode.INSERT, itemsCount, index, contentPanelEndEdgeStationary, keepVelocity);
        }

        // PORTED_RVA: 0x75e38fc
        public virtual void RemoveItems(int index, int itemsCount, bool contentPanelEndEdgeStationary = false, bool keepVelocity = false)
        {
            ChangeItemsCount(ItemCountChangeMode.REMOVE, itemsCount, index, contentPanelEndEdgeStationary, keepVelocity);
        }

        // PORTED_RVA: 0x75e391c
        public virtual void ChangeItemsCount(ItemCountChangeMode changeMode, int itemsCount, int indexIfInsertingOrRemoving = -1, bool contentPanelEndEdgeStationary = false, bool keepVelocity = false)
        {
            ChangeItemsCountInternal(changeMode, itemsCount, indexIfInsertingOrRemoving, contentPanelEndEdgeStationary, keepVelocity, false);
        }

        // PORTED_RVA: 0x75e3930
        public virtual int GetItemsCount()
        {
            return _ItemsDesc.itemsCount;
        }

        // PORTED_RVA: 0x75e3948
        public TItemViewsHolder GetItemViewsHolder(int vhIndex)
        {
            if (vhIndex >= _VisibleItemsCount)
                return null;
            return _VisibleItems[vhIndex];
        }

        // PORTED_RVA: 0x75e397c
        public BaseItemViewsHolder GetBaseItemViewsHolder(int vhIndex)
        {
            return GetItemViewsHolder(vhIndex);
        }

        // PORTED_RVA: 0x75e398c
        public Type GetViewsHolderType()
        {
            return typeof(TItemViewsHolder);
        }

        // PORTED_RVA: 0x75e39c4
        public TItemViewsHolder GetItemViewsHolderIfVisible(int withItemIndex)
        {
            for (int i = 0; i < _VisibleItemsCount; ++i)
            {
                TItemViewsHolder curVH = _VisibleItems[i];
                if (curVH.ItemIndex == withItemIndex)
                    return curVH;
            }
            return null;
        }

        // PORTED_RVA: 0x75e3a50
        public BaseItemViewsHolder GetBaseItemViewsHolderIfVisible(int withItemIndex)
        {
            return GetItemViewsHolderIfVisible(withItemIndex);
        }

        // PORTED_RVA: 0x75e3a60
        public TItemViewsHolder GetItemViewsHolderIfVisible(RectTransform withRoot)
        {
            for (int i = 0; i < _VisibleItemsCount; ++i)
            {
                TItemViewsHolder curVH = _VisibleItems[i];
                if (curVH.root == withRoot)
                    return curVH;
            }
            return null;
        }

        // PORTED_RVA: 0x75e3b30
        public BaseItemViewsHolder GetBaseItemViewsHolderIfVisible(RectTransform withRoot)
        {
            return GetItemViewsHolderIfVisible(withRoot);
        }

        // PORTED_RVA: 0x75e3b40
        public float ConvertViewportLocalPointToViewportLongitudinalPointStart0End1(Vector2 localPositionInViewport)
        {
            return ConvertLocalPointToLongitudinalPointStart0End1(_Params.Viewport, localPositionInViewport);
        }

        // PORTED_RVA: 0x75e3b64
        public float ConvertScrollViwLocalPointToScrollViewLongitudinalPointStart0End1(Vector2 localPosition)
        {
            return ConvertLocalPointToLongitudinalPointStart0End1(_Params.ScrollViewRT, localPosition);
        }

        // PORTED_RVA: 0x75e3b88
        public float ConvertLocalPointToLongitudinalPointStart0End1(RectTransform rectTransform, Vector2 localPosition)
        {
            Vector2 v = rectTransform.ConvertLocalPointToPointNormalizedBySize(localPosition);
            float point01 = v[_InternalState.hor0_vert1];
            if (!_Params.IsHorizontal)
                point01 = 1f - point01;
            return point01;
        }

        // PORTED_RVA: 0x75e3ca8
        public virtual TItemViewsHolder GetViewsHolderClosestToViewportPoint(Canvas c, RectTransform canvasRectTransform, Vector2 localPositionInViewport, float itemNormalizedAbstractPoint, out float distance)
        {
            float vpNormalizedAbstractPoint = ConvertViewportLocalPointToViewportLongitudinalPointStart0End1(localPositionInViewport);
            return GetViewsHolderClosestToViewportLongitudinalNormalizedAbstractPoint(c, canvasRectTransform, vpNormalizedAbstractPoint, itemNormalizedAbstractPoint, out distance) as TItemViewsHolder;
        }

        // PORTED_RVA: 0x75e3d44
        public virtual AbstractViewsHolder GetViewsHolderClosestToViewportLongitudinalNormalizedAbstractPoint(Canvas c, RectTransform canvasRectTransform, float viewportNormalizedAbstractPoint, float itemNormalizedAbstractPoint, out float distance)
        {
            int hor0_vert1 = _InternalState.hor0_vert1;
            int hor1_vert0 = 1 - hor0_vert1;
            Vector2 viewportPointNormalizedWithYInverted = new Vector2(
                hor0_vert1 / 2f + hor1_vert0 * viewportNormalizedAbstractPoint,
                hor0_vert1 * viewportNormalizedAbstractPoint + hor1_vert0 / 2f);
            Vector2 itemPointNormalizedWithYInverted = new Vector2(
                hor0_vert1 / 2f + hor1_vert0 * itemNormalizedAbstractPoint,
                hor0_vert1 * itemNormalizedAbstractPoint + hor1_vert0 / 2f);
            return GetViewsHolderClosestoViewportNormalizedAbastractPoint(_VisibleItems, c, canvasRectTransform, viewportPointNormalizedWithYInverted, itemPointNormalizedWithYInverted, out distance);
        }

        // PORTED_RVA: 0x75e3df4
        public LayoutInfo GetLayoutInfoReadonly()
        {
            return _InternalState.layoutInfo;
        }

        // PORTED_RVA: 0x75e3e0c
        public virtual void RemoveItemWithViewsHolder(TItemViewsHolder viewsHolder, bool stealViewsHolderInsteadOfRecycle, bool contentPanelEndEdgeStationary)
        {
            ChangeItemsCountInternal(ItemCountChangeMode.REMOVE, 1, viewsHolder.ItemIndex, contentPanelEndEdgeStationary, false, stealViewsHolderInsteadOfRecycle);
            if (stealViewsHolderInsteadOfRecycle && !viewsHolder.root)
                throw new OSAException("RemoveItemWithViewsHolder: Internal error: vh.root destroyed. ItemIndex " + viewsHolder.ItemIndex + ", viewsHolder.root " + viewsHolder.root);
        }

        // PORTED_RVA: 0x75e3f84
        public virtual void InsertItemWithViewsHolder(TItemViewsHolder viewsHolder, int atIndex, bool contentPanelEndEdgeStationary)
        {
            if (atIndex < 0 || atIndex > _ItemsDesc.itemsCount)
                throw new ArgumentOutOfRangeException("atIndex", atIndex, "should be >=0 and <= itemsCount(=" + _ItemsDesc.itemsCount + ")");

            if (!viewsHolder.root)
                throw new ArgumentOutOfRangeException("Could not give a viewsholder that has its root destroyed/set to null");

            ClearCachedRecyclableItems(false);
            _RecyclableItems.Insert(0, viewsHolder);
            ChangeItemsCountInternal(ItemCountChangeMode.INSERT, 1, atIndex, contentPanelEndEdgeStationary, false, false);
        }

        // PORTED_RVA: 0x75e4170
        public virtual bool ScrollByAbstractDelta(float abstractDeltaInCTSpace)
        {
            if (!isActiveAndEnabled)
                return false;
            if (_IsDragging)
                return false;

            StopMovement();
            Drag(abstractDeltaInCTSpace, AllowContentOutsideBoundsMode.DO_NOT_ALLOW, true, out _, out _);
            return true;
        }

        // PORTED_RVA: 0x75e421c
        public virtual void ScrollTo(int itemIndex, float normalizedOffsetFromViewportStart = 0f, float normalizedPositionOfItemPivotToUse = 0f)
        {
            CancelAnimations(true, _Params.Animation.Cancel.SmoothScroll.OnScrollTo, _Params.Animation.Cancel.UserAnimations.OnScrollTo);

            double vsa = _InternalState.VirtualScrollableArea;
            double newInset = ScrollToHelper_GetContentStartVirtualInsetFromViewportStart(vsa, itemIndex, normalizedOffsetFromViewportStart, normalizedPositionOfItemPivotToUse, false);

            var p = new ContentSizeOrPositionChangeParams
            {
                computeVisibilityParams = _ComputeVisibilityParams_Reusable_Empty,
                fireScrollPositionChangedEvent = true,
                allowOutsideBounds = _Params.effects.LoopItems && vsa > 0d,
            };
            bool _;
            SetContentVirtualInsetFromViewportStart(newInset, ref p, out _);

            if (_Params.effects.LoopItems)
            {
                ComputeVisibilityForCurrentPositionRawParams(false, false, -0.1f);
                ComputeVisibilityForCurrentPositionRawParams(true, false, 0.1f);
            }
        }

        // PORTED_RVA: 0x75e43bc
        public virtual bool SmoothScrollTo(int itemIndex, float duration, float normalizedOffsetFromViewportStart = 0f, float normalizedPositionOfItemPivotToUse = 0f, Func<float, bool> onProgress = null, Action onDone = null, bool overrideCurrentScrollingAnimation = false)
        {
            if (_SmoothScrollCoroutine != null)
            {
                if (overrideCurrentScrollingAnimation)
                    CancelAnimations(true, true, _Params.Animation.Cancel.UserAnimations.OnBeginSmoothScroll);
                else
                    return false;
            }

            _SmoothScrollCoroutine = StartCoroutine(SmoothScrollProgressCoroutine(itemIndex, duration, normalizedOffsetFromViewportStart, normalizedPositionOfItemPivotToUse, onProgress, onDone));
            return true;
        }

        // PORTED_RVA: 0x75e44b0
        public virtual void BringToView(int itemIndex, float? spacingFromViewportEdge = null)
        {
            float normalizedOffsetFromViewportStart;
            float itemPivotToUse;
            if (!BringToView_CalculateParameters(itemIndex, spacingFromViewportEdge, out normalizedOffsetFromViewportStart, out itemPivotToUse))
                return;

            ScrollTo(itemIndex, normalizedOffsetFromViewportStart, itemPivotToUse);
        }

        // PORTED_RVA: 0x75e4510
        public virtual bool SmoothBringToView(int itemIndex, float duration, float? spacingFromViewportEdge = null, Func<float, bool> onProgress = null, Action onDone = null, bool overrideCurrentScrollingAnimation = false)
        {
            float normalizedOffsetFromViewportStart;
            float itemPivotToUse;
            if (!BringToView_CalculateParameters(itemIndex, spacingFromViewportEdge, out normalizedOffsetFromViewportStart, out itemPivotToUse))
                return false;

            return SmoothScrollTo(itemIndex, duration, normalizedOffsetFromViewportStart, itemPivotToUse, onProgress, onDone, overrideCurrentScrollingAnimation);
        }

        // PORTED_RVA: 0x75e45ac
        internal bool BringToView_CalculateParameters(int itemIndex, float? spacingFromViewportEdge, out float normalizedOffsetFromViewportStart, out float itemPivotToUse)
        {
            double signedVisibility = GetItemSignedVisibility(itemIndex, spacingFromViewportEdge);
            float spacing = spacingFromViewportEdge ?? _Params.ContentSpacing;
            double spacing01 = spacing / _InternalState.vpSize;

            if (signedVisibility < 0d)
            {
                normalizedOffsetFromViewportStart = 0f + (float)spacing01;
                itemPivotToUse = 0f;
                return true;
            }
            if (signedVisibility > 0d)
            {
                normalizedOffsetFromViewportStart = 1f - (float)spacing01;
                itemPivotToUse = 1f;
                return true;
            }

            normalizedOffsetFromViewportStart = 0f;
            itemPivotToUse = 0f;
            return false;
        }

        // PORTED_RVA: 0x75e46d0
        public virtual double GetItemSignedVisibility(int itemIndex, float? spacingFromViewportEdge = null)
        {
            float spacing = spacingFromViewportEdge ?? _Params.ContentSpacing;
            TItemViewsHolder vh = GetItemViewsHolderIfVisible(itemIndex);
            int itemIndexInView = _ItemsDesc.GetItemViewIndexFromRealIndexChecked(itemIndex);
            double itemSizePlusSpacing = _ItemsDesc[itemIndex] + spacing;

            double insetStart;
            double insetEnd;
            if (vh == null)
            {
                insetStart = _InternalState.GetItemInferredRealInsetFromParentStart(itemIndexInView) - spacing;
                if (insetStart < 0d)
                    return Math.Max(-itemSizePlusSpacing, insetStart) / itemSizePlusSpacing;

                insetEnd = _InternalState.GetItemInferredRealInsetFromParentEnd(itemIndexInView) - spacing;
            }
            else
            {
                insetStart = GetItemRealInsetFromParentStart(vh.root) - spacing;
                if (insetStart < 0d)
                    return Math.Max(-itemSizePlusSpacing, insetStart) / itemSizePlusSpacing;

                insetEnd = GetItemRealInsetFromParentEnd(vh.root) - spacing;
            }

            if (insetEnd < 0d)
                return Math.Min(itemSizePlusSpacing, -insetEnd) / itemSizePlusSpacing;

            return 0d;
        }

        // PORTED_RVA: 0x75e4874
        public void CancelAllAnimations()
        {
            CancelAnimations(true, true, true);
        }

        // PORTED_RVA: 0x75e4884
        protected void CancelAnimations(bool snapping, bool smoothScrolling, bool userAnimations)
        {
            if (snapping && _Params.Snapper)
                _Params.Snapper.CancelSnappingIfInProgress();

            if (smoothScrolling)
                StopScrollingIfAny();

            if (userAnimations)
                CancelUserAnimations();
        }

        // PORTED_RVA: 0x75e4960
        [Obsolete("Please override CancelUserAnimations instead, if the intention was to hook into this callback, or call CancelAllAnimations() if you manually want to cancel animations", true)]
        public virtual void CancelAnimationsIfAny()
        {
        }

        // PORTED_RVA: 0x75e4964
        public virtual void StopScrollingIfAny()
        {
            if (_SmoothScrollCoroutine != null)
            {
                StopCoroutine(_SmoothScrollCoroutine);
                if (_Params.Animation.CallDoneOnScrollCancel && _SmoothScrollOnDone != null)
                    _SmoothScrollOnDone();
                _SmoothScrollOnDone = null;
                _SmoothScrollCoroutine = null;
                _SkipComputeVisibilityInUpdateOrOnScroll = false;
            }
        }

        // PORTED_RVA: 0x75e49e8
        public virtual void StopMovement()
        {
            _Velocity = Vector2.zero;
        }

        // PORTED_RVA: 0x75e4a38
        public float RequestChangeItemSizeAndUpdateLayout(TItemViewsHolder withVH, float requestedSize, bool itemEndEdgeStationary = false, bool computeVisibility = true, bool correctItemPosition = false, bool keepVelocity = false)
        {
            return RequestChangeItemSizeAndUpdateLayout(withVH.ItemIndex, requestedSize, itemEndEdgeStationary, computeVisibility, correctItemPosition, keepVelocity);
        }

        // PORTED_RVA: 0x75e4ac4
        public float RequestChangeItemSizeAndUpdateLayout(int itemIndex, float requestedSize, bool itemEndEdgeStationary = false, bool computeVisibility = true, bool correctItemPosition = false, bool keepVelocity = false)
        {
            CancelAnimations(true, _Params.Animation.Cancel.SmoothScroll.OnSizeChanges, _Params.Animation.Cancel.UserAnimations.OnSizeChanges);

            bool skipCompute_oldValue = _SkipComputeVisibilityInUpdateOrOnScroll;
            _SkipComputeVisibilityInUpdateOrOnScroll = true;

            if (!keepVelocity)
                StopMovement();

            int itemIndexInView = _ItemsDesc.GetItemViewIndexFromRealIndexChecked(itemIndex);
            TItemViewsHolder vhIfVisible = GetItemViewsHolderIfVisible(itemIndex);
            double curSize = _ItemsDesc[itemIndexInView];
            double reqSize = requestedSize;
            ChangeItemSizeAndUpdateContentSizeAccordingly(vhIfVisible, itemIndexInView, curSize, reqSize, itemEndEdgeStationary);

            double resolvedDelta;
            if (itemEndEdgeStationary)
            {
                if (reqSize < curSize && _InternalState.ctVirtualInsetFromVPS_Cached < 0d)
                    resolvedDelta = 0.1d;
                else
                    resolvedDelta = -0.1d;
            }
            else
            {
                if (reqSize < curSize && _InternalState.CTVirtualInsetFromVPE_Cached < 0d)
                    resolvedDelta = -0.1d;
                else
                    resolvedDelta = 0.1d;
            }

            if (correctItemPosition)
                CorrectPositionsOfVisibleItems(!computeVisibility, false);

            if (computeVisibility)
                ComputeVisibilityForCurrentPositionRawParams(true, false, resolvedDelta);

            _SkipComputeVisibilityInUpdateOrOnScroll = skipCompute_oldValue;
            return requestedSize;
        }

        // PORTED_RVA: 0x75e4cb0
        public double GetItemVirtualInsetFromParentStart(int itemIndex)
        {
            return _InternalState.GetItemVirtualInsetFromParentStartUsingItemIndexInView(_ItemsDesc.GetItemViewIndexFromRealIndexChecked(itemIndex));
        }

        // PORTED_RVA: 0x75e4cfc
        public float GetItemRealInsetFromParentStart(RectTransform withRoot)
        {
            return withRoot.GetInsetFromParentEdge(_Params.Content, _InternalState.startEdge);
        }

        // PORTED_RVA: 0x75e4d9c
        public float GetItemRealInsetFromParentEnd(RectTransform withRoot)
        {
            return withRoot.GetInsetFromParentEdge(_Params.Content, _InternalState.endEdge);
        }

        // PORTED_RVA: 0x75e4e3c
        public double GetVirtualAbstractNormalizedScrollPosition()
        {
            return _InternalState.GetVirtualAbstractNormalizedScrollPosition();
        }

        // PORTED_RVA: 0x75e4e5c
        public double SetVirtualAbstractNormalizedScrollPosition(double pos, bool computeVisibilityNow, out bool looped, bool keepVelocity = false)
        {
            CancelAnimations(true, true, true);

            bool ignoreOnScroll_valueBefore = _SkipComputeVisibilityInUpdateOrOnScroll;
            _SkipComputeVisibilityInUpdateOrOnScroll = true;

            double virtualScrollableArea = _InternalState.VirtualScrollableArea;
            double virtualInset = -(virtualScrollableArea * (1d - pos));

            ComputeVisibilityParams computeVisibilityParams = null;
            if (computeVisibilityNow)
            {
                _ComputeVisibilityParams_Reusable_SetNormalizedScrollPos.overrideDelta = virtualInset - _InternalState.ctVirtualInsetFromVPS_Cached;
                computeVisibilityParams = _ComputeVisibilityParams_Reusable_SetNormalizedScrollPos;
            }

            var p = new ContentSizeOrPositionChangeParams
            {
                computeVisibilityParams = computeVisibilityParams,
                fireScrollPositionChangedEvent = true,
                keepVelocity = keepVelocity,
            };

            double delta = SetContentVirtualInsetFromViewportStart(virtualInset, ref p, out looped);

            if (computeVisibilityNow)
            {
                bool _;
                RecomputeVisibility_Auto(out _);
            }

            _SkipComputeVisibilityInUpdateOrOnScroll = ignoreOnScroll_valueBefore;
            return delta;
        }

        // PORTED_RVA: 0x75e4fd0
        public BaseNavigationManager GetBaseNavigationManager()
        {
            return _NavigationManager;
        }

        // PORTED_RVA: 0x75e4fd8
        public void ScheduleForceRebuildLayout()
        {
            _ForceRebuildLayoutScheduled = true;
        }

        // PORTED_RVA: 0x75e4fe4
        public void ForceRebuildLayoutNow()
        {
            ForceRebuildLayout();
        }

        // PORTED_RVA: 0x75e4ff4
        public void ForceUpdateVisibleItems()
        {
            if (_InternalState.computeVisibilityTwinPassScheduled)
                throw new OSAException("You shouldn't call ForceUpdateVisibleItems during a ComputeVisibilityForCurrentPosition, UpdateViewsHolder or CreateViewsHolder");

            for (int i = 0; i < _VisibleItemsCount; ++i)
                ForceUpdateViewsHolder(GetItemViewsHolder(i));
        }

        // PORTED_RVA: 0x75e50b0
        public bool ForceUpdateViewsHolderIfVisible(int itemIndex)
        {
            if (_InternalState.computeVisibilityTwinPassScheduled)
                throw new OSAException("You shouldn't call ForceUpdateViewsHolderIfVisible during a ComputeVisibilityForCurrentPosition, UpdateViewsHolder or CreateViewsHolder");

            TItemViewsHolder vh = GetItemViewsHolderIfVisible(itemIndex);
            if (vh != null)
            {
                ForceUpdateViewsHolder(vh);
                return true;
            }
            return false;
        }

        // PORTED_RVA: 0x75e5154
        public virtual bool IsAnyAnimationRunning()
        {
            return IsSnappingAnimationRunning() || IsScrollToAnimationRunning() || IsUserAnimationRunning();
        }

        // PORTED_RVA: 0x75e5190
        public bool IsSnappingAnimationRunning()
        {
            return _Params.Snapper && _Params.Snapper.SnappingInProgress;
        }

        // PORTED_RVA: 0x75e5224
        public bool IsScrollToAnimationRunning()
        {
            return _SmoothScrollCoroutine != null;
        }

        // PORTED_RVA: 0x75e5234
        protected virtual NavigationManager<TParams, TItemViewsHolder> CreateNavigationManager()
        {
            return new ListNavigationManager<TParams, TItemViewsHolder>(this);
        }

        // PORTED_RVA: 0x75e5298
        protected virtual void OnInitialized()
        {
            _Initialized = true;
        }

        // PORTED_RVA: 0x75e52a4
        protected virtual void OnItemsRefreshed(int prevCount, int newCount)
        {
        }

        // PORTED_RVA: 0x75e52a8
        protected virtual void CollectItemsSizes(ItemCountChangeMode changeMode, int count, int indexIfInsertingOrRemoving, ItemsDescriptor itemsDesc)
        {
            int prevCount = itemsDesc.itemsCount;
            var oldIndices = _ItemsDesc.GetIndicesInViewOfNonDefaultItems();
            var oldSizes = _ItemsDesc.GetSizeInfosOfNonDefaultItems();

            itemsDesc.ReinitializeSizes(changeMode, count, indexIfInsertingOrRemoving, _Params.DefaultItemSize);
            int itemIndexOfFirstVH = _VisibleItemsCount > 0 ? _VisibleItems[0].ItemIndex : -1;
            itemsDesc.ReinitializeRealIndexOfFirstItemInView(prevCount, changeMode, count, indexIfInsertingOrRemoving, itemIndexOfFirstVH, _Params.effects.LoopItems);

            if (_Rebuilding && _Params.optimization.KeepItemsSizesOnLayoutRebuild)
            {
                int oldCount = oldIndices.Count;
                if (oldCount > 0)
                {
                    int prevIdx = -1;
                    for (int i = 0; i < oldCount; ++i)
                    {
                        int idx = oldIndices[i];
                        if (i == 0)
                        {
                            itemsDesc.BeginChangingItemsSizes(idx);
                        }
                        else if (prevIdx + 1 != idx)
                        {
                            itemsDesc.EndChangingItemsSizes();
                            itemsDesc.BeginChangingItemsSizes(idx);
                        }
                        itemsDesc[idx] = oldSizes[idx].size;
                        prevIdx = idx;
                    }
                    if (oldCount > 0)
                        itemsDesc.EndChangingItemsSizes();
                }
            }
        }

        protected abstract TItemViewsHolder CreateViewsHolder(int itemIndex);

        protected abstract void UpdateViewsHolder(TItemViewsHolder newOrRecycled);

        // PORTED_RVA: 0x75e5500
        protected virtual void OnItemIndexChangedDueInsertOrRemove(TItemViewsHolder shiftedViewsHolder, int oldIndex, bool wasInsert, int removeOrInsertIndex)
        {
        }

        // PORTED_RVA: 0x75e5504
        protected virtual bool IsRecyclable(TItemViewsHolder potentiallyRecyclable, int indexOfItemThatWillBecomeVisible, double sizeOfItemThatWillBecomeVisible)
        {
            return true;
        }

        // PORTED_RVA: 0x75e550c
        internal bool InternalShouldDestroyRecyclableItem(TItemViewsHolder inRecycleBin, bool isInExcess)
        {
            return ShouldDestroyRecyclableItem(inRecycleBin, isInExcess);
        }

        // PORTED_RVA: 0x75e551c
        internal void InternalDestroyRecyclableItem(TItemViewsHolder vh, bool isVisible)
        {
            OnBeforeDestroyViewsHolder(vh, isVisible);
            Destroy(vh.root.gameObject);
        }

        // PORTED_RVA: 0x75e566c
        protected virtual bool ShouldDestroyRecyclableItem(TItemViewsHolder inRecycleBin, bool isInExcess)
        {
            return isInExcess;
        }

        // PORTED_RVA: 0x75e5674
        internal void InternalOnBeforeRecycleOrDisableViewsHolder(TItemViewsHolder inRecycleBinOrVisible, int newItemIndex)
        {
            OnBeforeRecycleOrDisableViewsHolder(inRecycleBinOrVisible, newItemIndex);
        }

        // PORTED_RVA: 0x75e5684
        protected virtual void OnBeforeRecycleOrDisableViewsHolder(TItemViewsHolder inRecycleBinOrVisible, int newItemIndex)
        {
            if (newItemIndex == -1)
                inRecycleBinOrVisible.UnmarkForRebuild();

            inRecycleBinOrVisible.OnBeforeRecycleOrDisable(newItemIndex);
        }

        // PORTED_RVA: 0x75e56d8
        protected virtual void OnBeforeDestroyViewsHolder(TItemViewsHolder vh, bool isActive)
        {
            vh.OnBeforeDestroy();
        }

        // PORTED_RVA: 0x75e56f8
        protected virtual void ClearCachedRecyclableItems(bool includingBufferred = true)
        {
            if (_RecyclableItems != null)
                DestroyAndClearItemsInList(_RecyclableItems);

            if (includingBufferred && _BufferredRecyclableItems != null)
                DestroyAndClearItemsInList(_BufferredRecyclableItems);
        }

        // PORTED_RVA: 0x75e5760
        protected virtual void CancelUserAnimations()
        {
        }

        // PORTED_RVA: 0x75e5764
        private void DestroyAndClearItemsInList(List<TItemViewsHolder> vhs)
        {
            foreach (TItemViewsHolder item in vhs)
            {
                if (item != null && item.root != null)
                    InternalDestroyRecyclableItem(item, false);
            }
            vhs.Clear();
        }

        // PORTED_RVA: 0x75e58f4
        protected virtual void ClearVisibleItems()
        {
            if (_VisibleItems != null)
            {
                foreach (TItemViewsHolder item in _VisibleItems)
                {
                    if (item != null)
                    {
                        OnBeforeRecycleOrDisableViewsHolder(item, -1);
                        if (item.root != null)
                            InternalDestroyRecyclableItem(item, true);
                    }
                }
                _VisibleItems.Clear();
                _VisibleItemsCount = 0;
            }

            if (_ReleaseFromPull != null)
                _ReleaseFromPull.inProgress = false;
        }

        // PORTED_RVA: 0x75e5ad8
        protected virtual void OnScrollViewSizeChanged()
        {
            _OnScrollViewSizeChanged_ViewportSnapshot = new SimpleViewportSnapshot(this, true);
        }

        // PORTED_RVA: 0x75e5b40
        protected virtual void RebuildLayoutDueToScrollViewSizeChange()
        {
            if (!_Params.optimization.KeepItemsPoolOnLayoutRebuild)
                ClearCachedRecyclableItems(true);

            _Params.PrepareForInit(false);
            _Params.InitIfNeeded(this);
            if (_Params.Snapper)
                _Params.Snapper.Adapter = this;

            _InternalState.CacheScrollViewInfo();
            _ItemsDesc.maxVisibleItemsSeenSinceLastScrollViewSizeChange = 0;
            _ItemsDesc.destroyedItemsSinceLastScrollViewSizeChange = 0;
        }

        // PORTED_RVA: 0x75e5c50
        protected virtual void PostRebuildLayoutDueToScrollViewSizeChange()
        {
            if (_OnScrollViewSizeChanged_ViewportSnapshot != null && _Params.optimization.ResponsiveOnScrollViewSizeChange)
            {
                _OnScrollViewSizeChanged_ViewportSnapshot.Restore();
                _OnScrollViewSizeChanged_ViewportSnapshot = null;
            }
        }

        // PORTED_RVA: 0x75e5ca0
        protected virtual float UpdateItemSizeOnTwinPass(TItemViewsHolder viewsHolder)
        {
            return ForceRebuildViewsHolder(viewsHolder);
        }

        // PORTED_RVA: 0x75e5cb0
        protected virtual void OnItemHeightChangedPreTwinPass(TItemViewsHolder viewsHolder)
        {
        }

        // PORTED_RVA: 0x75e5cb4
        protected virtual void OnItemWidthChangedPreTwinPass(TItemViewsHolder viewsHolder)
        {
        }

        // PORTED_RVA: 0x75e5cb8
        protected void ScheduleComputeVisibilityTwinPass(bool preferContentEndEdgeStationaryIfSizeChanges = false)
        {
            _InternalState.computeVisibilityTwinPassScheduled = true;
            _InternalState.preferKeepingCTEndEdgeStationaryInNextComputeVisibilityTwinPass = preferContentEndEdgeStationaryIfSizeChanges;
        }

        // PORTED_RVA: 0x75e5cdc
        protected virtual float ForceRebuildViewsHolder(TItemViewsHolder viewsHolder)
        {
            viewsHolder.MarkForRebuild();
            _InternalState.RebuildLayoutImmediateCompat(viewsHolder.root);
            float size = viewsHolder.root.rect.size[_InternalState.hor0_vert1];
            viewsHolder.UnmarkForRebuild();
            return size;
        }

        // PORTED_RVA: 0x75e5e14
        protected void ForceRebuildViewsHolderAndUpdateSizeWithAutoEndEdge(TItemViewsHolder viewsHolder, bool keepVelocity = true)
        {
            bool endStationary = GuessShouldKeepEndStationaryOnResize(viewsHolder);
            ForceRebuildViewsHolderAndUpdateSize(viewsHolder, endStationary, true, keepVelocity);
        }

        // PORTED_RVA: 0x75e5e9c
        protected void ForceRebuildViewsHolderAndUpdateSize(TItemViewsHolder viewsHolder, bool itemEndEdgeStationary = false, bool correctPosition = true, bool keepVelocity = true)
        {
            float newSize = ForceRebuildViewsHolder(viewsHolder);
            RequestChangeItemSizeAndUpdateLayout(viewsHolder, newSize, itemEndEdgeStationary, true, correctPosition, keepVelocity);
        }

        // PORTED_RVA: 0x75e5f0c
        protected bool GuessShouldKeepEndStationaryOnResize(TItemViewsHolder viewsHolder)
        {
            float insetStart = GetItemRealInsetFromParentStart(viewsHolder.root);
            float insetEnd = GetItemRealInsetFromParentEnd(viewsHolder.root);
            float maxDistFromEnd = Mathf.Max(10f, _Params.ContentSpacing);
            return ContentVirtualInsetFromViewportEnd > -maxDistFromEnd || insetStart < insetEnd;
        }

        // PORTED_RVA: 0x75e5fb0
        protected virtual AbstractViewsHolder GetViewsHolderClosestToViewportNormalizedPoint(ICollection<TItemViewsHolder> viewsHolders, Canvas c, RectTransform canvasRectTransform, Vector2 viewportPointNormalized, Vector2 itemPointNormalized, out float distance)
        {
            TItemViewsHolder minDistVH = null;
            float minDist = float.MaxValue;
            foreach (TItemViewsHolder vh in viewsHolders)
            {
                float curDist = UIUtils8.Instance.GetWorldVectorBetweenCustomLocalPivots(
                    _Params.Viewport,
                    viewportPointNormalized,
                    vh.root,
                    itemPointNormalized,
                    c,
                    canvasRectTransform).magnitude;

                if (curDist < minDist)
                {
                    minDistVH = vh;
                    minDist = curDist;
                }
            }

            distance = minDist;
            return minDistVH;
        }

        // PORTED_RVA: 0x75e63d8
        protected virtual AbstractViewsHolder GetViewsHolderClosestoViewportNormalizedAbastractPoint(ICollection<TItemViewsHolder> viewsHolders, Canvas c, RectTransform canvasRectTransform, Vector2 viewportPointNormalizedWithYInverted, Vector2 itemPointNormalizedWithYInverted, out float distance)
        {
            viewportPointNormalizedWithYInverted.y = 1f - viewportPointNormalizedWithYInverted.y;
            itemPointNormalizedWithYInverted.y = 1f - itemPointNormalizedWithYInverted.y;
            return GetViewsHolderClosestToViewportNormalizedPoint(viewsHolders, c, canvasRectTransform, viewportPointNormalizedWithYInverted, itemPointNormalizedWithYInverted, out distance);
        }

        // PORTED_RVA: 0x75e63f4
        protected virtual void OnScrollPositionChanged(double normPos)
        {
        }

        // PORTED_RVA: 0x75e63f8
        protected virtual void OnApplyCustomGalleryEffects(TItemViewsHolder vh, double itemCenterDistFromStart01, double itemCenterPosRelativeToPivot01Signed)
        {
        }

        // PORTED_RVA: 0x75e63fc
        protected virtual void OnRemoveCustomGalleryEffects(TItemViewsHolder vh)
        {
        }

        // PORTED_RVA: 0x75e6400
        protected virtual bool IsUserAnimationRunning()
        {
            return false;
        }

        // PORTED_RVA: 0x75e6408
        public void SetViewsHolderEnabled(TItemViewsHolder vh, bool vhEnabled)
        {
            if (_Params.optimization.ScaleToZeroInsteadOfDisable)
            {
                Vector3 scale;
                if (vhEnabled)
                {
                    scale = Vector3.one;
                    if (!vh.root.gameObject.activeSelf)
                        vh.root.gameObject.SetActive(true);
                }
                else
                {
                    scale = Vector3.zero;
                }
                vh.root.localScale = scale;
            }
            else if (vh.root.gameObject.activeSelf != vhEnabled)
            {
                vh.root.gameObject.SetActive(vhEnabled);
            }
        }

        // PORTED_RVA: 0x75e659c
        public void SetViewsHolderEnabled(TItemViewsHolder vh)
        {
            if (_Params.optimization.ScaleToZeroInsteadOfDisable)
            {
                if (!vh.root.gameObject.activeSelf)
                    vh.root.gameObject.SetActive(true);
                vh.root.localScale = Vector3.one;
            }
            else if (!vh.root.gameObject.activeSelf)
            {
                vh.root.gameObject.SetActive(true);
            }
        }

        // PORTED_RVA: 0x75e66b4
        public bool IsViewsHolderEnabled(TItemViewsHolder vh)
        {
            if (!vh.root.gameObject.activeSelf)
                return false;

            if (_Params.optimization.ScaleToZeroInsteadOfDisable)
                return vh.root.localScale != Vector3.zero;

            return true;
        }

        // PORTED_RVA: 0x75e67b4
        public void SetViewsHolderDisabled(TItemViewsHolder vh)
        {
            if (_Params.optimization.ScaleToZeroInsteadOfDisable)
            {
                vh.root.localScale = Vector3.zero;
            }
            else if (vh.root.gameObject.activeSelf)
            {
                vh.root.gameObject.SetActive(false);
            }
        }

        // PORTED_RVA: 0x75e688c
        protected virtual void Dispose()
        {
            _Initialized = false;
            _ForceRebuildLayoutScheduled = false;
            _Rebuilding = false;
            _StackedDragSpeeds = 0;
            _PrimaryEventID = null;
            _PrimaryEventIDOnLast_OnInitializePotentialDrag = null;

            if (_SmoothScrollCoroutine != null)
            {
                StopCoroutine(_SmoothScrollCoroutine);
                _SmoothScrollCoroutine = null;
            }

            ClearCachedRecyclableItems(true);
            _RecyclableItems = null;
            _BufferredRecyclableItems = null;

            ClearVisibleItems();
            _VisibleItems = null;

            _Params = null;
            _InternalState = null;

            if (ItemsRefreshed != null)
                ItemsRefreshed = null;
        }

        // PORTED_RVA: 0x75e69dc
        private void Drag(double abstrDeltaInCTSpace, AllowContentOutsideBoundsMode allowOutsideBoundsMode, bool cancelSnappingIfAny)
        {
            bool _;
            bool __;
            Drag(abstrDeltaInCTSpace, allowOutsideBoundsMode, cancelSnappingIfAny, out _, out __);
        }

        // PORTED_RVA: 0x75e6a08
        private void Drag(double abstrDeltaInCTSpace, AllowContentOutsideBoundsMode allowOutsideBoundsMode, bool cancelSnappingIfAny, out bool done, out bool looped)
        {
            done = false;
            looped = false;

            double curInset;
            double absDelta;
            if (abstrDeltaInCTSpace > 0d)
            {
                curInset = _InternalState.ctVirtualInsetFromVPS_Cached;
                absDelta = abstrDeltaInCTSpace;
            }
            else
            {
                curInset = _InternalState.CTVirtualInsetFromVPE_Cached;
                absDelta = -abstrDeltaInCTSpace;
            }

            double newInset = curInset + absDelta;
            bool allowOutsideBounds;
            double dragFactor = 1d;

            if (newInset >= 0d)
            {
                bool applyElasticFactor = false;
                if (allowOutsideBoundsMode == AllowContentOutsideBoundsMode.ALLOW
                    || (allowOutsideBoundsMode == AllowContentOutsideBoundsMode.ALLOW_IF_OUTSIDE_AMOUNT_SHRINKS && newInset < curInset))
                {
                    applyElasticFactor = curInset >= 0d;
                    allowOutsideBounds = true;
                }
                else
                {
                    if (curInset >= 0d)
                        return;

                    abstrDeltaInCTSpace = Math.Min(absDelta, -curInset) * Math.Sign(abstrDeltaInCTSpace);
                    allowOutsideBounds = false;
                }

                if (applyElasticFactor && _Params.effects.ElasticMovement)
                {
                    double clampedRatio = Math.Min(1d, curInset / _InternalState.vpSize);
                    dragFactor = (1d - clampedRatio) * _Params.effects.PullElasticity;
                }
            }
            else
            {
                allowOutsideBounds = allowOutsideBoundsMode != AllowContentOutsideBoundsMode.DO_NOT_ALLOW;
            }

            looped = DragVisibleItemsRangeUnchecked(0, _VisibleItemsCount, dragFactor * abstrDeltaInCTSpace, true, true, allowOutsideBounds, cancelSnappingIfAny);
            done = true;
        }

        // PORTED_RVA: 0x75e6c10
        internal bool DragVisibleItemsRangeUnchecked(int vhStartIndex, int vhEndIndexExcl, double abstractDelta, bool updateCachedCTVirtualInset, bool updateCachedCTVirtualInset_ComputeVisibility, bool updateCachedCTVirtualInset_AllowOutsideBounds = true, bool updateCachedCTVirtualInset_CancelSnappingIfAny = true)
        {
            int hor1_vertMinus1 = _InternalState.hor1_vertMinus1;
            float deltaInUnitySpace = (float)(hor1_vertMinus1 * abstractDelta);

            for (int i = vhStartIndex; i < vhEndIndexExcl; ++i)
            {
                TItemViewsHolder vh = _VisibleItems[i];
                Vector3 localPos = vh.root.localPosition;
                localPos[_InternalState.hor0_vert1] += deltaInUnitySpace;
                vh.root.localPosition = localPos;
            }

            if (updateCachedCTVirtualInset)
            {
                _ComputeVisibilityParams_Reusable_DragUnchecked.overrideDelta = abstractDelta;
                double? contentInsetOverride = null;
                if (_VisibleItemsCount == 0)
                    contentInsetOverride = _InternalState.ctVirtualInsetFromVPS_Cached + abstractDelta;

                var p = new ContentSizeOrPositionChangeParams
                {
                    cancelSnappingIfAny = updateCachedCTVirtualInset_CancelSnappingIfAny,
                    computeVisibilityParams = updateCachedCTVirtualInset_ComputeVisibility ? _ComputeVisibilityParams_Reusable_DragUnchecked : null,
                    fireScrollPositionChangedEvent = true,
                    keepVelocity = true,
                    allowOutsideBounds = updateCachedCTVirtualInset_AllowOutsideBounds,
                    contentInsetOverride = contentInsetOverride,
                };
                return UpdateCTVrtInsetFromVPS(ref p);
            }

            return false;
        }

        // PORTED_RVA: 0x75e6f18
        private IEnumerator SmoothScrollProgressCoroutine(int itemIndex, double duration, double normalizedOffsetFromViewportStart = 0d, double normalizedPositionOfItemPivotToUse = 0d, Func<float, bool> onProgress = null, Action onDone = null)
        {
            double vsa = _InternalState.VirtualScrollableArea;
            if (vsa <= 0d)
            {
                _SmoothScrollCoroutine = null;
                if (onProgress != null)
                    onProgress(1f);
                if (onDone != null)
                    onDone();
                yield break;
            }

            bool ignorOnScroll_lastValue = _SkipComputeVisibilityInUpdateOrOnScroll;
            _SkipComputeVisibilityInUpdateOrOnScroll = true;

            StopMovement();

            if (_Params.optimization.ForceLayoutRebuildOnBeginSmoothScroll)
                _InternalState.RebuildLayoutImmediateCompat(_Params.ScrollViewRT);

            Func<double> getTargetVrtInset = () =>
            {
                vsa = _InternalState.VirtualScrollableArea;
                return ScrollToHelper_GetContentStartVirtualInsetFromViewportStart(
                    vsa,
                    itemIndex,
                    normalizedOffsetFromViewportStart,
                    normalizedPositionOfItemPivotToUse,
                    true);
            };

            yield return null;

            Coroutine mySmoothScrollCoroutine = _SmoothScrollCoroutine;
            if (_SmoothScrollCoroutine == null)
                throw new InvalidOperationException();

            _SmoothScrollOnDone = onDone;

            double initialVrtInsetFromParent = -1d;
            double targetVrtInsetFromParent = -1d;
            bool needToCalculateInitialInset = true;
            bool needToCalculateTargetInset = true;
            bool notCanceledByCaller = true;
            double startTime = Time;
            WaitForEndOfFrame endOfFrame = new WaitForEndOfFrame();

            ContentSizeOrPositionChangeParams contentPosChangeParams = new ContentSizeOrPositionChangeParams
            {
                cancelSnappingIfAny = false,
                fireScrollPositionChangedEvent = true,
                keepVelocity = false,
                allowOutsideBounds = true,
                contentEndEdgeStationary = false,
                computeVisibilityParams = _ComputeVisibilityParams_Reusable_Empty,
            };

            bool looped = false;
            Action<double> setInsetAndUpdateLocalsFn = inset =>
            {
                contentPosChangeParams.allowOutsideBounds = _Params.effects.LoopItems && _InternalState.VirtualScrollableArea > 0d;
                SetContentVirtualInsetFromViewportStart(inset, ref contentPosChangeParams, out looped);
            };

            Func<double, double> lerpFn = OSAMath.GetLerpFunction(_Params.Animation.SmoothScrollType);

            double originalStartTime = startTime;
            double originalDuration = duration;

            bool atLeastOneSizeChangeDetected = false;
            int sizeChanges_LastKnown = _InternalState.totalNumberOfSizeChanges;
            bool atLeastOneTwinPassOrItemSizeChangeDetected = false;
            Action detectTwinPassOrItemSizeChanges = () =>
            {
                if (atLeastOneSizeChangeDetected)
                {
                    atLeastOneTwinPassOrItemSizeChangeDetected = true;
                }
                else if (sizeChanges_LastKnown != _InternalState.totalNumberOfSizeChanges)
                {
                    sizeChanges_LastKnown = _InternalState.totalNumberOfSizeChanges;
                    atLeastOneSizeChangeDetected = true;
                    atLeastOneTwinPassOrItemSizeChangeDetected = true;
                }
                else
                {
                    atLeastOneTwinPassOrItemSizeChangeDetected = false;
                }
            };

            while (true)
            {
                yield return null;
                detectTwinPassOrItemSizeChanges();
                yield return endOfFrame;
                detectTwinPassOrItemSizeChanges();

                double now = Time;
                double elapsedTime = now - startTime;
                double progress01;
                double progress01_Original;
                if (elapsedTime >= duration)
                {
                    progress01 = 1d;
                    progress01_Original = 1d;
                }
                else
                {
                    progress01 = lerpFn(elapsedTime / duration);
                    progress01_Original = lerpFn((now - originalStartTime) / originalDuration);
                }

                if (needToCalculateInitialInset)
                {
                    initialVrtInsetFromParent = _InternalState.ctVirtualInsetFromVPS_Cached;
                    startTime = now;
                    duration -= elapsedTime;
                }

                if (needToCalculateTargetInset)
                    targetVrtInsetFromParent = getTargetVrtInset();

                double currentVrtInsetFromParent = (1d - progress01) * initialVrtInsetFromParent + progress01 * targetVrtInsetFromParent;
                if (Math.Abs(targetVrtInsetFromParent - currentVrtInsetFromParent) < 0.01d)
                {
                    currentVrtInsetFromParent = targetVrtInsetFromParent;
                    progress01_Original = 1d;
                }

                if (currentVrtInsetFromParent > 0d && !_Params.effects.LoopItems)
                    break;

                setInsetAndUpdateLocalsFn(currentVrtInsetFromParent);
                detectTwinPassOrItemSizeChanges();

                bool recalculate = _Params.effects.LoopItems || atLeastOneTwinPassOrItemSizeChangeDetected;
                needToCalculateInitialInset = recalculate;
                needToCalculateTargetInset = recalculate;

                if (progress01_Original >= 1d)
                    break;

                if (onProgress != null)
                {
                    notCanceledByCaller = onProgress((float)progress01_Original);
                    if (!notCanceledByCaller)
                        break;
                }
            }

            if (notCanceledByCaller)
            {
                detectTwinPassOrItemSizeChanges();
                setInsetAndUpdateLocalsFn(getTargetVrtInset());
                detectTwinPassOrItemSizeChanges();

                if (atLeastOneTwinPassOrItemSizeChangeDetected || looped)
                    setInsetAndUpdateLocalsFn(getTargetVrtInset());

                if (_Params.effects.LoopItems)
                {
                    ComputeVisibilityForCurrentPositionRawParams(false, false, -0.1d);
                    ComputeVisibilityForCurrentPositionRawParams(true, false, 0.1d);
                }

                _SmoothScrollCoroutine = null;
                _SmoothScrollOnDone = null;

                if (onProgress != null)
                    onProgress(1f);
            }
            else
            {
                if (mySmoothScrollCoroutine == _SmoothScrollCoroutine)
                    _SmoothScrollCoroutine = null;
                if (onDone == _SmoothScrollOnDone)
                    _SmoothScrollOnDone = null;
            }

            _SkipComputeVisibilityInUpdateOrOnScroll = ignorOnScroll_lastValue;
            if (notCanceledByCaller && onDone != null)
                onDone();
        }

        // PORTED_RVA: 0x75e6ff0
        private double ScrollToHelper_GetContentStartVirtualInsetFromViewportStart(double vsa, int itemIndex, double normalizedItemOffsetFromStart, double normalizedPositionOfItemPivotToUse, bool shortestPathWhenLooping)
        {
            int itemViewIndex = _ItemsDesc.GetItemViewIndexFromRealIndexChecked(itemIndex);
            double itemVrtInsetFromStart = _InternalState.GetItemVirtualInsetFromParentStartUsingItemIndexInView(itemViewIndex);
            double itemSize = _ItemsDesc[itemViewIndex];
            double vpSize = _InternalState.vpSize;
            double insetToAddFromFineTunedOffsets = vpSize * normalizedItemOffsetFromStart - itemSize * normalizedPositionOfItemPivotToUse;

            if (shortestPathWhenLooping && _Params.effects.LoopItems)
            {
                double? shorterPath = _ScrollToHelper_GetContentStartVirtualInsetFromViewportStart_Looping_ShorterPathIfExists(
                    itemViewIndex,
                    itemVrtInsetFromStart,
                    normalizedItemOffsetFromStart,
                    normalizedPositionOfItemPivotToUse,
                    insetToAddFromFineTunedOffsets);
                if (shorterPath.HasValue)
                    return shorterPath.Value;
            }

            double maxAllowedOutsideBounds = _Params.effects.LoopItems && vsa > 0d ? _InternalState.vpSize * 0.5d : 0d;
            double minContentInsetFromVPAllowed = -vsa - maxAllowedOutsideBounds;
            double maxContentInsetFromVPAllowed = maxAllowedOutsideBounds;

            return ClampDouble(insetToAddFromFineTunedOffsets - itemVrtInsetFromStart, minContentInsetFromVPAllowed, maxContentInsetFromVPAllowed);
        }

        // PORTED_RVA: 0x75e71a4
        private double? _ScrollToHelper_GetContentStartVirtualInsetFromViewportStart_Looping_ShorterPathIfExists(int itemViewIndex, double itemVrtInsetFromStart, double normalizedItemOffsetFromStart, double normalizedPositionOfItemPivotToUse, double insetToAddFromFineTunedOffsets)
        {
            if (_VisibleItemsCount == 0)
                return null;

            double ctSize = _InternalState.ctVirtualSize;
            double vpSize = _InternalState.vpSize;
            double itemSize = _ItemsDesc[itemViewIndex];
            double ctInsetFromVPS = _InternalState.ctVirtualInsetFromVPS_Cached;
            double itemPivotVrtInsetFromStart = itemVrtInsetFromStart + itemSize * normalizedPositionOfItemPivotToUse;

            if (itemVrtInsetFromStart + itemSize < -ctInsetFromVPS)
            {
                double directDist = (-ctInsetFromVPS - itemPivotVrtInsetFromStart) + vpSize * normalizedItemOffsetFromStart;
                double wrappedDist = itemPivotVrtInsetFromStart + (ctSize - (itemPivotVrtInsetFromStart + directDist));
                if (wrappedDist <= directDist)
                    return ctInsetFromVPS - wrappedDist;
            }
            else if (itemVrtInsetFromStart > vpSize - ctInsetFromVPS)
            {
                double itemDistFromEnd = ctSize - itemPivotVrtInsetFromStart;
                double directDist = (((ctSize + ctInsetFromVPS) - vpSize) - itemDistFromEnd) + (1d - normalizedItemOffsetFromStart) * vpSize;
                double wrappedDist = itemDistFromEnd + (itemPivotVrtInsetFromStart - directDist);
                if (wrappedDist <= directDist)
                    return ctInsetFromVPS + wrappedDist;
            }

            return null;
        }

        // PORTED_RVA: 0x75e72f0
        internal double SetContentVirtualInsetFromViewportStart(double virtualInset, ref ContentSizeOrPositionChangeParams p, out bool looped)
        {
            _ReleaseFromPull.inProgress = false;

            double prevInset = _InternalState.ctVirtualInsetFromVPS_Cached;
            if (!p.keepVelocity)
                StopMovement();

            AllowContentOutsideBoundsMode allowOutsideBoundsMode =
                _Params.effects.LoopItems && _InternalState.VirtualScrollableArea > 0d
                    ? AllowContentOutsideBoundsMode.ALLOW
                    : AllowContentOutsideBoundsMode.ALLOW_IF_OUTSIDE_AMOUNT_SHRINKS;

            double delta = virtualInset - prevInset;
            bool _;
            Drag(delta, allowOutsideBoundsMode, p.cancelSnappingIfAny, out _, out looped);
            CorrectPositionsOfVisibleItems(false, p.fireScrollPositionChangedEvent);
            return delta;
        }

        // PORTED_RVA: 0x75e73f0
        private void RecycleAllVisibleViewsHolders()
        {
            while (_VisibleItemsCount > 0)
                RecycleOrStealViewsHolder(0, false);
        }

        // PORTED_RVA: 0x75e7440
        private void RecycleOrStealViewsHolder(int vhIndex, bool steal)
        {
            TItemViewsHolder vh = _VisibleItems[vhIndex];
            if (!steal)
            {
                OnBeforeRecycleOrDisableViewsHolder(vh, -1);
                SetViewsHolderDisabled(vh);
            }

            _VisibleItems.RemoveAt(vhIndex);
            --_VisibleItemsCount;
            if (!steal)
                _RecyclableItems.Add(vh);
        }

        // PORTED_RVA: 0x75e7564
        private bool UpdateCTVrtInsetFromVPS(ref ContentSizeOrPositionChangeParams p)
        {
            double prevInset = _InternalState.ctVirtualInsetFromVPS_Cached;
            double paddingStart = _InternalState.paddingContentStart;

            double newInset;
            if (p.contentInsetOverride.HasValue)
            {
                newInset = p.contentInsetOverride.Value;
            }
            else if (_VisibleItemsCount > 0)
            {
                TItemViewsHolder firstVH = _VisibleItems[0];
                int indexInView = firstVH.itemIndexInView;
                double itemVirtualInsetFromStart = paddingStart;
                if (indexInView > 0)
                    itemVirtualInsetFromStart += _ItemsDesc.GetItemSizeCumulative(indexInView - 1, false) + _InternalState.spacing * indexInView;

                float realInset = firstVH.root.GetInsetFromParentEdge(_Params.Content, _InternalState.startEdge);
                newInset = realInset - itemVirtualInsetFromStart;
            }
            else
            {
                newInset = 0d;
            }

            bool skipCompute_oldValue = _SkipComputeVisibilityInUpdateOrOnScroll;
            _SkipComputeVisibilityInUpdateOrOnScroll = true;

            if (p.cancelSnappingIfAny && _Params.Snapper)
                _Params.Snapper.CancelSnappingIfInProgress();

            if (!p.keepVelocity)
                StopMovement();

            _InternalState.UpdateCachedCTVirtInsetFromVPS(newInset, p.allowOutsideBounds);

            bool looped = false;
            if (p.computeVisibilityParams != null)
                looped = ComputeVisibilityForCurrentPosition(p.computeVisibilityParams);

            if (p.fireScrollPositionChangedEvent)
                OnScrollPositionChangedInternal();

            _SkipComputeVisibilityInUpdateOrOnScroll = skipCompute_oldValue;

            if (_Params.effects.HasContentVisual)
            {
                Rect uvRect = _Params.effects.ContentVisual.uvRect;
                double curInset = _InternalState.ctVirtualInsetFromVPS_Cached;
                float parallax = _Params.effects.ContentVisualParallaxEffect;
                Vector2 uvPos = uvRect.position;
                double deltaInset = curInset - prevInset;
                double uvDelta = ((deltaInset + deltaInset * parallax) / _InternalState.vpSize) % 1d * -_InternalState.hor1_vertMinus1;
                if (uvDelta < 0d)
                    uvDelta += 1d;
                double newUV = (uvDelta + uvPos[_InternalState.hor0_vert1]) % 1d;
                if (newUV < 0d)
                    newUV += 1d;
                uvPos[_InternalState.hor0_vert1] = (float)newUV;
                uvRect.position = uvPos;
                _Params.effects.ContentVisual.uvRect = uvRect;
            }

            return looped;
        }

        // PORTED_RVA: 0x75e7a5c
        private void ShiftViewsHolderItemIndexAndFireEvent(TItemViewsHolder vh, int shift, bool wasInsert, int insertOrRemoveIndex)
        {
            int prev = vh.ItemIndex;
            vh.ShiftIndex(shift, _ItemsDesc.itemsCount);
            OnItemIndexChangedDueInsertOrRemove(vh, prev, wasInsert, insertOrRemoveIndex);
        }

        // PORTED_RVA: 0x75e7af0
        private void ShiftViewsHolderItemIndexInView(TItemViewsHolder vh, int shift)
        {
            vh.ShiftIndexInView(shift, _ItemsDesc.itemsCount);
        }

        // PORTED_RVA: 0x75e7b28
        private void ChangeItemsCountInternal(ItemCountChangeMode changeMode, int count, int indexIfInsertingOrRemoving, bool contentPanelEndEdgeStationary, bool keepVelocity, bool stealInsteadOfRecycle)
        {
            if (!_Initialized && !_SkipInitializationChecks)
                throw new OSAException("ChangeItemsCountInternal: OSA not initialized. Before using it, make sure the GameObject is active in hierarchy, the OSA component is enabled, and Start has been called. If you overrode OnInitialized, please call base.OnInitialized() on the first line of your function");

            int prevCount = _ItemsDesc.itemsCount;
            if (changeMode == ItemCountChangeMode.INSERT)
            {
                if (indexIfInsertingOrRemoving < 0 || indexIfInsertingOrRemoving > prevCount)
                    throw new ArgumentOutOfRangeException("indexIfInsertingOrRemoving", indexIfInsertingOrRemoving, "should be >=0 and <= than itemsCount(=" + prevCount + ")");

                long newCount = (long)prevCount + count;
                if (newCount > OSAConst.MAX_ITEMS)
                    throw new ArgumentOutOfRangeException("newCount", newCount, "should be <= MAX_COUNT(=" + OSAConst.MAX_ITEMS + ")");
            }
            else if (changeMode == ItemCountChangeMode.REMOVE)
            {
                if (indexIfInsertingOrRemoving < 0 || indexIfInsertingOrRemoving >= prevCount)
                    throw new ArgumentOutOfRangeException("indexIfInsertingOrRemoving", indexIfInsertingOrRemoving, "should be >=0 and < than itemsCount(=" + prevCount + ")");

                if (count < 1)
                    throw new ArgumentOutOfRangeException("count", count, "should be > 0");

                if (indexIfInsertingOrRemoving + count > prevCount)
                    throw new ArgumentOutOfRangeException("indexIfInsertingOrRemoving + count", count, "indexIfInsertingOrRemoving+count = " + (indexIfInsertingOrRemoving + count) + " should be <= itemsCount(=" + _ItemsDesc.itemsCount + ")");
            }

            if (changeMode != ItemCountChangeMode.RESET && _Params.effects.LoopItems)
                throw new OSAException("ChangeItemsCountInternal: At the moment, only ItemCountChangeMode.RESET is supported when looping. Use ResetItems()");

            CancelAnimations(true, _Params.Animation.Cancel.SmoothScroll.OnCountChanges, _Params.Animation.Cancel.UserAnimations.OnCountChanges);

            if (_ReleaseFromPull.inProgress)
            {
                if (_VisibleItemsCount > 0)
                    _ReleaseFromPull.FinishNowByDraggingItems(false);
                else
                    _ReleaseFromPull.FinishNowBySettingContentInset(false);
            }

            bool ignoreOnScroll_valueBefore = _SkipComputeVisibilityInUpdateOrOnScroll;
            _SkipComputeVisibilityInUpdateOrOnScroll = true;

            int indexInViewIfInsertingOrRemoving = -1;
            if (prevCount > 0 && changeMode != ItemCountChangeMode.RESET)
            {
                if (indexIfInsertingOrRemoving == prevCount)
                    indexInViewIfInsertingOrRemoving = _ItemsDesc.GetItemViewIndexFromRealIndexChecked(indexIfInsertingOrRemoving - 1) + 1;
                else
                    indexInViewIfInsertingOrRemoving = _ItemsDesc.GetItemViewIndexFromRealIndexChecked(indexIfInsertingOrRemoving);
            }

            Vector2 velocity = _Velocity;
            if (!keepVelocity)
                StopMovement();

            double ctSizeBefore = _InternalState.CalculateContentVirtualSize();
            CollectItemsSizes(changeMode, count, indexIfInsertingOrRemoving, _ItemsDesc);
            int newCountFinal = _ItemsDesc.itemsCount;
            double ctSizeAfter = _InternalState.CalculateContentVirtualSize();
            double deltaSize = ctSizeAfter - ctSizeBefore;

            double? ctInsetFromVPSOverride;
            double additionalCTDragAbstrDelta = 0d;
            _InternalState.CorrectParametersOnCTSizeChange(contentPanelEndEdgeStationary, out ctInsetFromVPSOverride, ref additionalCTDragAbstrDelta, ctSizeAfter, deltaSize);

            double vsa = _InternalState.VirtualScrollableArea;
            double prevCTInsetFromVPE = _InternalState.CTVirtualInsetFromVPE_Cached;

            if (GetNumExcessRecycleableItems() > 0)
                throw new OSAException("ChangeItemsCountInternal: GetNumExcessObjects() > 0 when calling ChangeItemsCountInternal(); this may be due ComputeVisibility not being finished executing yet");

            int firstInsertedOrRemovedVHIndex = -1;
            if (changeMode != ItemCountChangeMode.RESET && _VisibleItemsCount > 0)
                firstInsertedOrRemovedVHIndex = indexInViewIfInsertingOrRemoving - _VisibleItems[0].itemIndexInView;

            bool recycleAll = false;
            bool allowOutsideBounds = false;
            double? contentInsetOverride = null;
            bool hasOverrideDelta = false;
            double overrideDelta = 0d;
            bool someVisibleItemsRemoved = false;

            if (changeMode == ItemCountChangeMode.RESET)
            {
                double inset = contentPanelEndEdgeStationary
                    ? (_InternalState.ctVirtualInsetFromVPS_Cached - deltaSize) + additionalCTDragAbstrDelta
                    : _InternalState.ctVirtualInsetFromVPS_Cached + additionalCTDragAbstrDelta;
                contentInsetOverride = inset;
                recycleAll = true;
            }
            else if (changeMode == ItemCountChangeMode.INSERT)
            {
                int visCount = _VisibleItemsCount;
                for (int i = 0; i < visCount; ++i)
                {
                    TItemViewsHolder vh = _VisibleItems[i];
                    if (vh.itemIndexInView >= indexInViewIfInsertingOrRemoving)
                        ShiftViewsHolderItemIndexInView(vh, count);
                    if (vh.ItemIndex >= indexIfInsertingOrRemoving)
                        ShiftViewsHolderItemIndexAndFireEvent(vh, count, true, indexIfInsertingOrRemoving);
                }

                bool overrideInset = vsa < 0d;
                if (contentPanelEndEdgeStationary)
                {
                    if (overrideInset)
                        contentInsetOverride = _InternalState.ctVirtualInsetFromVPS_Cached - deltaSize;

                    if (visCount > 0)
                    {
                        int vhBeforeFirstInserted = firstInsertedOrRemovedVHIndex - 1;
                        if (vhBeforeFirstInserted < 0)
                        {
                            hasOverrideDelta = true;
                            overrideDelta = 0.1d;
                        }
                        else if (firstInsertedOrRemovedVHIndex < visCount)
                        {
                            float endInset = _VisibleItems[vhBeforeFirstInserted].root.GetInsetFromParentEdge(_Params.Content, _InternalState.endEdge);
                            DragVisibleItemsRangeUnchecked(0, firstInsertedOrRemovedVHIndex, -deltaSize, false, false);

                            int vhToCheck = vhBeforeFirstInserted;
                            int insertAtVHIndex = firstInsertedOrRemovedVHIndex;
                            while (vhToCheck >= 0)
                            {
                                float curEndInset = _VisibleItems[vhToCheck].root.GetInsetFromParentEdge(_Params.Content, _InternalState.endEdge);
                                if (curEndInset > _InternalState.vpSize)
                                {
                                    for (int j = vhToCheck; j >= 0; --j)
                                        RecycleOrStealViewsHolder(j, stealInsteadOfRecycle);
                                    insertAtVHIndex = vhBeforeFirstInserted - vhToCheck;
                                    break;
                                }
                                --vhToCheck;
                            }

                            double insertedSize = AddViewsHoldersAndMakeVisible(
                                endInset,
                                _InternalState.endEdge,
                                insertAtVHIndex,
                                indexInViewIfInsertingOrRemoving + count - 1,
                                count,
                                0,
                                -1);

                            if (vsa < 0d)
                                contentInsetOverride = contentInsetOverride.Value - insertedSize;
                            else
                                contentInsetOverride = _InternalState.ctVirtualInsetFromVPS_Cached - insertedSize;

                            hasOverrideDelta = true;
                            overrideDelta = -0.1d;
                            allowOutsideBounds = true;
                        }
                        else
                        {
                            DragVisibleItemsRangeUnchecked(0, visCount, -deltaSize, false, false);
                            hasOverrideDelta = true;
                            overrideDelta = -0.1d;
                        }
                    }
                }
                else
                {
                    if (overrideInset)
                        contentInsetOverride = _InternalState.ctVirtualInsetFromVPS_Cached;

                    if (visCount > 0)
                    {
                        if (firstInsertedOrRemovedVHIndex >= visCount)
                        {
                            hasOverrideDelta = true;
                            overrideDelta = -0.1d;
                        }
                        else if (firstInsertedOrRemovedVHIndex < 0)
                        {
                            DragVisibleItemsRangeUnchecked(0, visCount, deltaSize, false, false);
                            hasOverrideDelta = true;
                            overrideDelta = 0.1d;
                        }
                        else
                        {
                            float startInset = _VisibleItems[firstInsertedOrRemovedVHIndex].root.GetInsetFromParentEdge(_Params.Content, _InternalState.startEdge);
                            DragVisibleItemsRangeUnchecked(firstInsertedOrRemovedVHIndex, _VisibleItemsCount, deltaSize, false, false);

                            int vhIdx = firstInsertedOrRemovedVHIndex;
                            while (vhIdx < _VisibleItemsCount)
                            {
                                float curStartInset = _VisibleItems[vhIdx].root.GetInsetFromParentEdge(_Params.Content, _InternalState.startEdge);
                                if (curStartInset > _InternalState.vpSize)
                                    break;
                                ++vhIdx;
                            }

                            while (vhIdx < _VisibleItemsCount)
                                RecycleOrStealViewsHolder(vhIdx, stealInsteadOfRecycle);

                            AddViewsHoldersAndMakeVisible(
                                startInset,
                                _InternalState.startEdge,
                                firstInsertedOrRemovedVHIndex,
                                indexInViewIfInsertingOrRemoving,
                                count,
                                1,
                                1);
                        }
                    }
                }

                if (!allowOutsideBounds)
                {
                    if (contentInsetOverride.HasValue)
                    {
                        allowOutsideBounds = true;
                    }
                    else if (_Params.effects.ElasticMovement && _IsDragging)
                    {
                        allowOutsideBounds = !(_Params.ForwardDragToParents && _NestingManager.CurrentDragCapturedByParent);
                    }
                }
            }
            else if (changeMode == ItemCountChangeMode.REMOVE)
            {
                int visCount = _VisibleItemsCount;
                if (visCount > 0)
                {
                    allowOutsideBounds = vsa < 0d;
                    int lastRemovedVHIndexExcl = firstInsertedOrRemovedVHIndex + count;
                    int lastRemovedVHIndex = lastRemovedVHIndexExcl - 1;

                    if (contentPanelEndEdgeStationary)
                    {
                        if (vsa < 0d)
                            contentInsetOverride = (_InternalState.ctVirtualInsetFromVPS_Cached - deltaSize) + additionalCTDragAbstrDelta;

                        bool allVisibleRemoved = false;
                        int startIdx;
                        if (lastRemovedVHIndexExcl > visCount)
                        {
                            if (firstInsertedOrRemovedVHIndex < 0)
                            {
                                allVisibleRemoved = true;
                                startIdx = 0;
                                contentInsetOverride = (_InternalState.ctVirtualInsetFromVPS_Cached - deltaSize) + additionalCTDragAbstrDelta;
                                recycleAll = true;
                            }
                            else if (firstInsertedOrRemovedVHIndex < visCount)
                            {
                                int numToRecycle = visCount - firstInsertedOrRemovedVHIndex;
                                for (int i = 0; i < numToRecycle; ++i)
                                    RecycleOrStealViewsHolder(firstInsertedOrRemovedVHIndex, stealInsteadOfRecycle);
                                startIdx = firstInsertedOrRemovedVHIndex;
                                someVisibleItemsRemoved = true;
                                hasOverrideDelta = true;
                                overrideDelta = 0.1d;
                            }
                            else
                            {
                                startIdx = visCount;
                                hasOverrideDelta = true;
                                overrideDelta = 0.1d;
                            }
                        }
                        else if (firstInsertedOrRemovedVHIndex >= 0)
                        {
                            for (int i = 0; i < count; ++i)
                                RecycleOrStealViewsHolder(firstInsertedOrRemovedVHIndex, stealInsteadOfRecycle);
                            startIdx = firstInsertedOrRemovedVHIndex;
                            someVisibleItemsRemoved = true;
                            hasOverrideDelta = true;
                            overrideDelta = 0.1d;
                        }
                        else if (lastRemovedVHIndex >= 0)
                        {
                            for (int i = 0; i < lastRemovedVHIndexExcl; ++i)
                                RecycleOrStealViewsHolder(0, stealInsteadOfRecycle);
                            startIdx = 0;
                            someVisibleItemsRemoved = true;
                            hasOverrideDelta = true;
                            overrideDelta = 0.1d;
                        }
                        else
                        {
                            startIdx = 0;
                        }

                        if (!allVisibleRemoved)
                        {
                            DragVisibleItemsRangeUnchecked(0, startIdx, additionalCTDragAbstrDelta - deltaSize, false, false);
                            if (startIdx < _VisibleItemsCount)
                            {
                                if (additionalCTDragAbstrDelta != 0d)
                                    DragVisibleItemsRangeUnchecked(startIdx, _VisibleItemsCount, additionalCTDragAbstrDelta, false, false);

                                for (int i = startIdx; i < _VisibleItemsCount; ++i)
                                {
                                    TItemViewsHolder vh = _VisibleItems[i];
                                    ShiftViewsHolderItemIndexInView(vh, -count);
                                    ShiftViewsHolderItemIndexAndFireEvent(vh, -count, false, indexIfInsertingOrRemoving);
                                }
                            }
                        }
                    }
                    else
                    {
                        if (vsa < 0d)
                            contentInsetOverride = _InternalState.ctVirtualInsetFromVPS_Cached + additionalCTDragAbstrDelta;

                        bool allVisibleRemoved = false;
                        int startIdx = 0;
                        int numNotVisible = count;

                        if (firstInsertedOrRemovedVHIndex >= 0)
                        {
                            if (firstInsertedOrRemovedVHIndex >= visCount)
                            {
                                startIdx = visCount;
                                numNotVisible = count;
                            }
                            else
                            {
                                numNotVisible = Math.Max(0, lastRemovedVHIndexExcl - visCount);
                                startIdx = firstInsertedOrRemovedVHIndex;
                                someVisibleItemsRemoved = true;
                                hasOverrideDelta = true;
                                overrideDelta = -0.1d;
                            }
                        }
                        else if (lastRemovedVHIndex < 0)
                        {
                            startIdx = 0;
                            numNotVisible = count;
                            hasOverrideDelta = true;
                            overrideDelta = -0.1d;
                        }
                        else if (lastRemovedVHIndex >= visCount)
                        {
                            allVisibleRemoved = true;
                            contentInsetOverride = _InternalState.ctVirtualInsetFromVPS_Cached + additionalCTDragAbstrDelta;
                            recycleAll = true;
                        }
                        else
                        {
                            numNotVisible = -firstInsertedOrRemovedVHIndex;
                            startIdx = 0;
                            someVisibleItemsRemoved = true;
                            hasOverrideDelta = true;
                            overrideDelta = -0.1d;
                        }

                        if (!allVisibleRemoved)
                        {
                            int numToRecycle = count - numNotVisible;
                            for (int i = 0; i < numToRecycle; ++i)
                                RecycleOrStealViewsHolder(startIdx, stealInsteadOfRecycle);

                            if (additionalCTDragAbstrDelta != 0d)
                                DragVisibleItemsRangeUnchecked(0, startIdx, additionalCTDragAbstrDelta, false, false);

                            if (startIdx < _VisibleItemsCount)
                            {
                                DragVisibleItemsRangeUnchecked(startIdx, _VisibleItemsCount, deltaSize + additionalCTDragAbstrDelta, false, false);
                                for (int i = startIdx; i < _VisibleItemsCount; ++i)
                                {
                                    TItemViewsHolder vh = _VisibleItems[i];
                                    ShiftViewsHolderItemIndexInView(vh, -count);
                                    ShiftViewsHolderItemIndexAndFireEvent(vh, -count, false, indexIfInsertingOrRemoving);
                                }
                            }
                        }
                    }
                }
            }

            var p = new ContentSizeOrPositionChangeParams
            {
                keepVelocity = keepVelocity,
                allowOutsideBounds = allowOutsideBounds,
                contentEndEdgeStationary = contentPanelEndEdgeStationary,
                contentInsetOverride = contentInsetOverride,
            };
            OnCumulatedSizesOfAllItemsChanged(ref p);

            if (newCountFinal == 0)
            {
                if (_Params.optimization.KeepItemsPoolOnEmptyList)
                {
                    RecycleAllVisibleViewsHolders();
                }
                else
                {
                    ClearVisibleItems();
                    ClearCachedRecyclableItems(true);
                }
            }
            else if (recycleAll)
            {
                RecycleAllVisibleViewsHolders();
            }

            if (!hasOverrideDelta)
            {
                if (prevCount == 0)
                    overrideDelta = 0d;
                else if (contentPanelEndEdgeStationary)
                    overrideDelta = 0.1d;
                else
                    overrideDelta = prevCTInsetFromVPE < 0d ? -0.1d : 0.1d;
            }

            double newVsa = _InternalState.VirtualScrollableArea;
            bool skipSecondPass = !someVisibleItemsRemoved || (additionalCTDragAbstrDelta == 0d && newVsa > 0d);

            if (_InternalState.ConsumeFlag_computeVisibilityTwinPassScheduled())
            {
                bool twinEndStationary = _InternalState.ConsumeFlag_preferKeepingCTEndEdgeStationaryInNextComputeVisibilityTwinPass();
                ComputeVisibilityTwinPass(twinEndStationary);
            }

            if (someVisibleItemsRemoved)
                CorrectPositionsOfVisibleItems(true, false);

            ComputeVisibilityForCurrentPositionRawParams(false, true, overrideDelta);
            if (!skipSecondPass)
                ComputeVisibilityForCurrentPositionRawParams(false, true, -overrideDelta);

            CorrectPositionsOfVisibleItems(true, true);

            if (keepVelocity)
                _Velocity = velocity;

            OnItemsRefreshed(prevCount, newCountFinal);
            if (ItemsRefreshed != null)
                ItemsRefreshed(prevCount, newCountFinal);

            _SkipComputeVisibilityInUpdateOrOnScroll = ignoreOnScroll_valueBefore;
        }

        // PORTED_RVA: 0x75e8f34
        private void MyUpdate()
        {
            if (_InternalState.computeVisibilityTwinPassScheduled)
                throw new OSAException(OSAConst.EXCEPTION_SCHEDULE_TWIN_PASS_CALL_ALLOWANCE);

            if (_ForceRebuildLayoutScheduled || _InternalState.HasScrollViewSizeChanged)
            {
                ForceRebuildLayout();
                return;
            }

            _NavigationManager.OnUpdate();
        }

        // PORTED_RVA: 0x75e8fe8
        private void MyLateUpdate()
        {
            bool releaseFromPullWasInProgress = _ReleaseFromPull.inProgress;
            double vsa = _InternalState.VirtualScrollableArea;
            double emptyAreaWhenCTSmallerThanVP = Math.Max(0d, -vsa);

            bool snappingInProgress = false;
            if (!releaseFromPullWasInProgress && vsa >= 0d && !_IsDragging)
            {
                Snapper8 snapper = _Params.Snapper;
                bool sizeChanged = _InternalState.totalNumberOfSizeChangesLastFrame != _InternalState.totalNumberOfSizeChanges;
                if (!_ReleaseFromPull.IsPulled() && !sizeChanged && !_SkipComputeVisibilityInUpdateOrOnScroll && snapper)
                {
                    snapper.StartSnappingIfNeeded();
                    snappingInProgress = snapper.SnappingInProgress;
                }
            }

            UpdateGalleryEffectIfNeeded(true);

            float dt = DeltaTime;
            float curVel = _Velocity[_InternalState.hor0_vert1];

            bool dragUncheckedInsteadOfDrag = false;
            bool applyInertia = true;
            AllowContentOutsideBoundsMode allowOutsideBoundsMode = AllowContentOutsideBoundsMode.DO_NOT_ALLOW;

            if (vsa < 0d)
            {
                _ReleaseFromPull.targetCTInsetFromVPS = _InternalState.GetTargetCTVirtualInsetFromVPSWhenCTSmallerThanVP(emptyAreaWhenCTSmallerThanVP);
                if (_IsDragging)
                {
                    _ReleaseFromPull.inProgress = false;
                    _Velocity[_InternalState.hor0_vert1] = 0f;
                }
                else
                {
                    double curInset;
                    double targetInset;
                    if (_VisibleItemsCount > 0)
                    {
                        curInset = _ReleaseFromPull.CalculateFirstItemInsetFromVPS();
                        targetInset = _ReleaseFromPull.CalculateFirstItemTargetInsetFromVPS();
                    }
                    else
                    {
                        curInset = _InternalState.ctVirtualInsetFromVPS_Cached;
                        targetInset = _ReleaseFromPull.targetCTInsetFromVPS;
                    }

                    _ReleaseFromPull.inProgress = Math.Abs((float)curInset - (float)targetInset) >= 1f;
                    if (_Params.effects.ElasticMovement)
                    {
                        float velAbstr = curVel * _InternalState.hor1_vertMinus1;
                        Mathf.SmoothDamp((float)curInset, (float)targetInset, ref velAbstr, _Params.effects.ReleaseTime, float.PositiveInfinity, dt);
                        curVel = _ReleaseFromPull.inProgress ? velAbstr * _InternalState.hor1_vertMinus1 : 0f;
                    }
                    else
                    {
                        if (_ReleaseFromPull.inProgress)
                        {
                            if (_VisibleItemsCount > 0)
                                _ReleaseFromPull.FinishNowByDraggingItems(true);
                            else
                                _ReleaseFromPull.FinishNowBySettingContentInset(false);
                        }
                        curVel = 0f;
                    }

                    _Velocity[_InternalState.hor0_vert1] = curVel;
                    dragUncheckedInsteadOfDrag = true;
                }
            }
            else if (_IsDragging || snappingInProgress)
            {
                _ReleaseFromPull.inProgress = false;
            }
            else
            {
                double ctInsetFromVPS = _InternalState.ctVirtualInsetFromVPS_Cached;
                double distOutsideBounds;
                bool isPulled;
                if (ctInsetFromVPS > 0d)
                {
                    _ReleaseFromPull.targetCTInsetFromVPS = 0d;
                    distOutsideBounds = ctInsetFromVPS;
                    isPulled = true;
                }
                else
                {
                    double ctInsetFromVPE = _InternalState.CTVirtualInsetFromVPE_Cached;
                    if (ctInsetFromVPE > 0d)
                    {
                        _ReleaseFromPull.targetCTInsetFromVPS = -vsa;
                        distOutsideBounds = ctInsetFromVPE;
                        isPulled = true;
                    }
                    else
                    {
                        distOutsideBounds = 0d;
                        isPulled = false;
                    }
                }

                _ReleaseFromPull.inProgress = isPulled;

                if (_Params.effects.ElasticMovement)
                {
                    if (isPulled)
                    {
                        double clampedDist = Math.Min(distOutsideBounds, float.MaxValue);
                        double signedDist = ctInsetFromVPS > 0d
                            ? clampedDist * _InternalState.hor1_vertMinus1
                            : -clampedDist * _InternalState.hor1_vertMinus1;

                        float nextVal = Mathf.SmoothDamp((float)signedDist, 0f, ref curVel, _Params.effects.ReleaseTime, float.PositiveInfinity, dt);
                        _ReleaseFromPull.inProgress = Mathf.Abs(nextVal) >= 1f;
                        applyInertia = false;
                        allowOutsideBoundsMode = AllowContentOutsideBoundsMode.ALLOW_IF_OUTSIDE_AMOUNT_SHRINKS;
                        if (_ReleaseFromPull.inProgress)
                        {
                            _Velocity[_InternalState.hor0_vert1] = curVel;
                        }
                        else
                        {
                            curVel = 0f;
                            _Velocity[_InternalState.hor0_vert1] = 0f;
                            _ReleaseFromPull.FinishNowBySettingContentInset(true);
                        }
                    }
                    else
                    {
                        bool finishNow = releaseFromPullWasInProgress && distOutsideBounds < 0.1d;
                        applyInertia = !finishNow;
                        allowOutsideBoundsMode = finishNow ? AllowContentOutsideBoundsMode.DO_NOT_ALLOW : AllowContentOutsideBoundsMode.ALLOW;
                        if (releaseFromPullWasInProgress)
                        {
                            curVel = 0f;
                            _Velocity[_InternalState.hor0_vert1] = 0f;
                            if (finishNow)
                                _ReleaseFromPull.FinishNowBySettingContentInset(true);
                        }
                    }
                }
                else if (_Params.effects.LoopItems)
                {
                    allowOutsideBoundsMode = AllowContentOutsideBoundsMode.ALLOW;
                    if (isPulled && !(vsa > 0d && _VisibleItemsCount == _ItemsDesc.itemsCount))
                        _ReleaseFromPull.FinishNowBySettingContentInset(true);
                }
                else
                {
                    allowOutsideBoundsMode = AllowContentOutsideBoundsMode.DO_NOT_ALLOW;
                    if (isPulled)
                        _ReleaseFromPull.FinishNowBySettingContentInset(true);
                }
            }

            if (_Params.effects.Inertia && !snappingInProgress)
            {
                float velocityFactor = Mathf.Pow(1f - _Params.effects.InertiaDecelerationRate, dt);
                if (_IsDragging)
                {
                    _VelocityToAddOnDragEnd *= velocityFactor;
                    float mag = _VelocityToAddOnDragEnd.magnitude;
                    if (mag < 1f)
                    {
                        _VelocityToAddOnDragEnd = Vector2.zero;
                    }
                    else
                    {
                        float div = mag / _Params.effects.MaxSpeed;
                        if (div > 1f)
                            _VelocityToAddOnDragEnd /= div;
                    }
                }
                else if (applyInertia)
                {
                    if (Mathf.Abs(curVel) < 2f)
                    {
                        _Velocity[_InternalState.hor0_vert1] = 0f;
                        int transvAxis = 1 - _InternalState.hor0_vert1;
                        _Velocity[transvAxis] *= velocityFactor;
                    }
                    else
                    {
                        _Velocity *= velocityFactor;
                    }
                }
            }

            Velocity = _Velocity;

            curVel = _Velocity[_InternalState.hor0_vert1];
            if (!_IsDragging && !snappingInProgress && curVel != 0f)
            {
                float abstrVel = curVel * _InternalState.hor1_vertMinus1;
                if (Math.Abs(abstrVel) > 0.001d)
                {
                    double abstrDelta = (double)dt * abstrVel;
                    if (dragUncheckedInsteadOfDrag)
                        DragVisibleItemsRangeUnchecked(0, _VisibleItemsCount, abstrDelta, true, true, true, true);
                    else
                        Drag(abstrDelta, allowOutsideBoundsMode, false, out _, out _);
                }
            }

            _InternalState.totalNumberOfSizeChangesLastFrame = _InternalState.totalNumberOfSizeChanges;
        }

        // PORTED_RVA: 0x75e99dc
        private void MyOnDisable()
        {
            CancelAnimations(true, true, true);
            _SkipComputeVisibilityInUpdateOrOnScroll = false;
        }

        // PORTED_RVA: 0x75e9a00
        private void OnScrollPositionChangedInternal()
        {
            UpdateGalleryEffectIfNeeded(false);
            double normPos = GetNormalizedPosition();
            OnScrollPositionChanged(normPos);
            if (ScrollPositionChanged != null)
                ScrollPositionChanged(normPos);
        }

        // PORTED_RVA: 0x75e9a8c
        private double GetDeltaForComputeVisibility()
        {
            return _InternalState.ctVirtualInsetFromVPS_Cached - _InternalState.lastProcessedCTVirtualInsetFromVPS;
        }

        // PORTED_RVA: 0x75e9aa8
        private bool ComputeVisibilityForCurrentPosition(ComputeVisibilityParams p)
        {
            if (p.overrideDelta.HasValue)
                return ComputeVisibilityForCurrentPositionRawParams(p.forceFireScrollPositionChangedEvent, p.potentialTwinPassCTEndStationaryPrioritizeUserPreference, p.overrideDelta.Value);

            return ComputeVisibilityForCurrentPosition(p.forceFireScrollPositionChangedEvent, p.potentialTwinPassCTEndStationaryPrioritizeUserPreference);
        }

        // PORTED_RVA: 0x75e9b68
        private bool ComputeVisibilityForCurrentPositionRawParams(bool forceFireScrollViewPositionChangedEvent, bool potentialTwinPassCTEndStationaryPrioritizeUserPreference, double overrideScrollingDelta)
        {
            _InternalState.lastProcessedCTVirtualInsetFromVPS = _InternalState.ctVirtualInsetFromVPS_Cached - overrideScrollingDelta;
            return ComputeVisibilityForCurrentPosition(forceFireScrollViewPositionChangedEvent, potentialTwinPassCTEndStationaryPrioritizeUserPreference);
        }

        // PORTED_RVA: 0x75e9b9c
        private bool ComputeVisibilityForCurrentPosition(bool forceFireScrollViewPositionChangedEvent, bool potentialTwinPassCTEndStationaryPrioritizeUserPreference)
        {
            if (_InternalState.computeVisibilityTwinPassScheduled)
                throw new OSAException(OSAConst.EXCEPTION_SCHEDULE_TWIN_PASS_CALL_ALLOWANCE);

            Vector2 velocityBefore = _Velocity;
            double delta = GetDeltaForComputeVisibility();

            bool looped = false;
            if (_Params.effects.LoopItems)
                looped = LoopIfNeeded(delta);

            _ComputeVisibilityManager.ComputeVisibility(delta);

            double resolvedDelta = delta;
            if (_InternalState.ConsumeFlag_computeVisibilityTwinPassScheduled())
            {
                bool endEdgeStationary = _InternalState.ConsumeFlag_preferKeepingCTEndEdgeStationaryInNextComputeVisibilityTwinPass();
                if (delta == 0d)
                {
                    resolvedDelta = -0.1d;
                }
                else
                {
                    if (!potentialTwinPassCTEndStationaryPrioritizeUserPreference)
                        endEdgeStationary = delta > 0d;
                }

                int maxIterations = 20;
                int remaining = maxIterations;
                double ctSizeBefore;
                do
                {
                    ComputeVisibilityTwinPass(endEdgeStationary);
                    ctSizeBefore = _InternalState.ctVirtualSize;

                    _ComputeVisibilityManager.ComputeVisibility(resolvedDelta);
                    _ComputeVisibilityManager.ComputeVisibility(-resolvedDelta);

                    if (_InternalState.ConsumeFlag_computeVisibilityTwinPassScheduled())
                    {
                        ComputeVisibilityTwinPass(endEdgeStationary);
                        _InternalState.ConsumeFlag_computeVisibilityTwinPassScheduled();
                    }

                    --remaining;
                    if (remaining == 0)
                        throw new OSAException(
                            "Max iterations (" + maxIterations +
                            ") reached for TwinPass. \nIf you're using ContentSizeFitter, make sure the DefaultItemSize is smaller than the size of any generated item.\nIf you're also using BaseParamsWithPrefab for the params, DefaultItemSize will be automatically set to the prefab's size, so in this case make the prefab as small as possible instead.");
                }
                while (ctSizeBefore != _InternalState.ctVirtualSize);
            }

            _InternalState.UpdateLastProcessedCTVirtualInsetFromVPStart();

            if (!_IsDragging)
                _Velocity = velocityBefore;

            if (forceFireScrollViewPositionChangedEvent || resolvedDelta != 0d)
                OnScrollPositionChangedInternal();

            return looped;
        }

        // PORTED_RVA: 0x75e9e80
        private void ComputeVisibilityTwinPass(bool contentEndEdgeStationary)
        {
            if (_VisibleItemsCount == 0)
                throw new OSAException("computeVisibilityTwinPassScheduled, but there are no visible items." + OSAConst.EXCEPTION_SCHEDULE_TWIN_PASS_CALL_ALLOWANCE);

            int itemsCount = GetItemsCount();
            if (itemsCount > OSAConst.MAX_ITEMS_WHILE_LOOPING_TO_ALLOW_TWIN_PASS && _Params.effects.LoopItems)
                throw new OSAException(
                    "If looping is enabled, ComputeVisibilityTwinPass can only be used if item count is less than " +
                    OSAConst.MAX_ITEMS_WHILE_LOOPING_TO_ALLOW_TWIN_PASS +
                    " (currently having " + itemsCount +
                    "). This prevents UI overlaps due to rounding errors");

            bool ignoreOnScroll_valueBefore = _SkipComputeVisibilityInUpdateOrOnScroll;
            _SkipComputeVisibilityInUpdateOrOnScroll = true;

            double[] sizes = new double[_VisibleItemsCount];
            Action<TItemViewsHolder> onSizeChangedPreTwinPass = _Params.IsHorizontal
                ? (Action<TItemViewsHolder>)OnItemWidthChangedPreTwinPass
                : OnItemHeightChangedPreTwinPass;

            for (int i = 0; i < _VisibleItemsCount; ++i)
            {
                TItemViewsHolder vh = _VisibleItems[i];
                sizes[i] = UpdateItemSizeOnTwinPass(vh);
                onSizeChangedPreTwinPass(vh);
            }

            OnItemsSizesChangedExternally(_VisibleItems, sizes, contentEndEdgeStationary);
            _SkipComputeVisibilityInUpdateOrOnScroll = ignoreOnScroll_valueBefore;
        }

        // PORTED_RVA: 0x75ea1ac
        private bool LoopIfNeeded(double delta)
        {
            if (delta == 0d)
                return false;

            double vsa = _InternalState.VirtualScrollableArea;
            if (vsa <= 0d)
                return false;

            if (_VisibleItemsCount == 0)
            {
                int _ = _ItemsDesc.itemsCount;
                return false;
            }

            var p = new ContentSizeOrPositionChangeParams
            {
                cancelSnappingIfAny = false,
                fireScrollPositionChangedEvent = false,
                keepVelocity = true,
                allowOutsideBounds = true,
            };

            TItemViewsHolder firstVH = _VisibleItems[0];
            TItemViewsHolder lastVH = _VisibleItems[_VisibleItemsCount - 1];
            int lastVHIndexInView = lastVH.itemIndexInView;
            int lastPossibleIndexInView = _ItemsDesc.itemsCount - 1;
            int newRealIndexOfFirstItemInView;

            if (delta > 0d)
            {
                if (firstVH.itemIndexInView != 0)
                    return false;

                if (lastVHIndexInView == lastPossibleIndexInView)
                {
                    if (lastVH.root.GetInsetFromParentEdge(_Params.Content, _InternalState.endEdge) >= 0f)
                        return false;
                }

                if (firstVH.root.GetInsetFromParentEdge(_Params.Content, _InternalState.startEdge) < 0f)
                    return false;

                newRealIndexOfFirstItemInView = _ItemsDesc.GetItemRealIndexFromViewIndex(lastVHIndexInView + 1);
                for (int i = 0; i < _VisibleItemsCount; ++i)
                    _VisibleItems[i].itemIndexInView = _ItemsDesc.itemsCount - _VisibleItemsCount + i;
            }
            else
            {
                if (lastVHIndexInView != lastPossibleIndexInView)
                    return false;

                if (firstVH.itemIndexInView == 0)
                {
                    if (firstVH.root.GetInsetFromParentEdge(_Params.Content, _InternalState.startEdge) >= 0f)
                        return false;
                }

                if (lastVH.root.GetInsetFromParentEdge(_Params.Content, _InternalState.endEdge) < 0f)
                    return false;

                newRealIndexOfFirstItemInView = firstVH.ItemIndex;
                for (int i = 0; i < _VisibleItemsCount; ++i)
                    _VisibleItems[i].itemIndexInView = i;
            }

            _ItemsDesc.RotateItemsSizesOnScrollViewLooped(newRealIndexOfFirstItemInView);
            UpdateCTVrtInsetFromVPS(ref p);
            CorrectPositionsOfVisibleItems(true, true);
            _InternalState.UpdateLastProcessedCTVirtualInsetFromVPStart();
            return true;
        }

        // PORTED_RVA: 0x75ea5bc
        private void CorrectPositionsOfVisibleItems(bool alsoCorrectTransversalPositioning, bool fireScrollPositionChangedEvent)
        {
            if (_VisibleItemsCount > 0)
                _InternalState.CorrectPositions(_VisibleItems, alsoCorrectTransversalPositioning);

            if (fireScrollPositionChangedEvent)
                OnScrollPositionChangedInternal();
        }

        // PORTED_RVA: 0x75ea630
        internal TItemViewsHolder ExtractRecyclableViewsHolderOrCreateNew(int indexOfItemThatWillBecomeVisible, double sizeOfItem)
        {
            TItemViewsHolder vh = TryExtractRecyclableViewsHolderFrom(_RecyclableItems, indexOfItemThatWillBecomeVisible, sizeOfItem);
            if (vh == null)
                vh = TryExtractRecyclableViewsHolderFrom(_BufferredRecyclableItems, indexOfItemThatWillBecomeVisible, sizeOfItem);
            if (vh == null)
                vh = CreateViewsHolder(indexOfItemThatWillBecomeVisible);
            return vh;
        }

        // PORTED_RVA: 0x75ea6c4
        private TItemViewsHolder TryExtractRecyclableViewsHolderFrom(IList<TItemViewsHolder> vhsToChooseFrom, int indexOfItemThatWillBecomeVisible, double sizeOfItem)
        {
            for (int i = 0; i < vhsToChooseFrom.Count; ++i)
            {
                TItemViewsHolder vh = vhsToChooseFrom[i];
                if (IsRecyclable(vh, indexOfItemThatWillBecomeVisible, sizeOfItem))
                {
                    OnBeforeRecycleOrDisableViewsHolder(vh, indexOfItemThatWillBecomeVisible);
                    vhsToChooseFrom.RemoveAt(i);
                    return vh;
                }
            }
            return null;
        }

        // PORTED_RVA: 0x75ea8e4
        internal void AddViewsHolderAndMakeVisible(TItemViewsHolder vh, int vhIndex, int itemIndex, int itemIndexInView, double realInsetFromEdge, RectTransform.Edge insetEdge, double size)
        {
            _VisibleItems.Insert(vhIndex, vh);
            ++_VisibleItemsCount;

            if (itemIndexInView < 0 || itemIndexInView >= _ItemsDesc.itemsCount)
                throw new OSAException("OSA internal error: itemIndexInView " + itemIndexInView + ", while itemsCount is " + _ItemsDesc.itemsCount);

            vh.ItemIndex = itemIndex;
            vh.itemIndexInView = itemIndexInView;

            RectTransform root = vh.root;
            root.SetParent(_Params.Content, false);
            SetViewsHolderEnabled(vh);

            UpdateViewsHolder(vh);
            if (!IsViewsHolderEnabled(vh))
            {
                string reason = _Params.optimization.ScaleToZeroInsteadOfDisable ? "have a zero scale" : "be disabled";
                throw new OSAException("AddViewsHolderAndMakeVisible: VH detected to " + reason + " after UpdateViewsHolder() was called on it. This is not allowed. " + vh.root);
            }

            Vector2 anchor = _InternalState.layoutInfo.constantAnchorPosForAllItems;
            root.anchorMax = anchor;
            root.anchorMin = anchor;

            if (_Params.optimization.KeepItemsSortedInHierarchy && vhIndex < _Params.Content.childCount)
                root.SetSiblingIndex(vhIndex);

            root.SetInsetAndSizeFromParentEdgeWithCurrentAnchors(insetEdge, (float)realInsetFromEdge, (float)size);

            float transvInsetStart;
            float transvSize;
            _InternalState.GetTransversalInsetStartAndSizeToUse(vh, out transvInsetStart, out transvSize);
            root.SetInsetAndSizeFromParentEdgeWithCurrentAnchors(_InternalState.transvStartEdge, transvInsetStart, transvSize);
        }

        // PORTED_RVA: 0x75eac4c
        private double AddViewsHoldersAndMakeVisible(double firstVHInsetFromEdge, RectTransform.Edge insetEdge, int vhStartIndex, int startIndexInView, int maxCount, int vhIndexIncrement, int itemIndexInViewIncrementSign)
        {
            int curVHIndex = vhStartIndex;
            int curItemIndexInView = startIndexInView;
            double curInsetFromEdge = firstVHInsetFromEdge;

            for (int i = 0; i < maxCount && curInsetFromEdge <= _InternalState.vpSize; ++i)
            {
                double itemSize = _ItemsDesc[curItemIndexInView];
                int realItemIndex = _ItemsDesc.GetItemRealIndexFromViewIndex(curItemIndexInView);
                TItemViewsHolder vh = ExtractRecyclableViewsHolderOrCreateNew(realItemIndex, itemSize);
                AddViewsHolderAndMakeVisible(vh, curVHIndex, realItemIndex, curItemIndexInView, curInsetFromEdge, insetEdge, itemSize);

                curInsetFromEdge += itemSize + _InternalState.spacing;
                curVHIndex += vhIndexIncrement;
                curItemIndexInView += itemIndexInViewIncrementSign;
            }

            double prevCumul = startIndexInView > 0 ? _ItemsDesc.GetItemSizeCumulative(startIndexInView - 1, false) : 0d;
            double afterCumul = _ItemsDesc.GetItemSizeCumulative(startIndexInView + maxCount - 1, false);
            return (afterCumul - prevCumul) + _InternalState.spacing * maxCount;
        }

        // PORTED_RVA: 0x75eae00
        internal int GetNumExcessRecycleableItems()
        {
            if (_RecyclableItems.Count > 1)
            {
                int maxToKeep = GetMaxNumObjectsToKeepInMemory();
                int excess = (_RecyclableItems.Count - maxToKeep) + _VisibleItemsCount;
                if (excess > 0)
                    return excess;
            }
            return 0;
        }

        // PORTED_RVA: 0x75eae50
        private int GetMaxNumObjectsToKeepInMemory()
        {
            int cap = _Params.optimization.RecycleBinCapacity;
            if (cap > 0)
                return _VisibleItemsCount + cap;

            return _ItemsDesc.maxVisibleItemsSeenSinceLastScrollViewSizeChange + _ItemsDesc.destroyedItemsSinceLastScrollViewSizeChange + 1;
        }

        // PORTED_RVA: 0x75eae9c
        protected internal IList<TItemViewsHolder> CreateBufferredRecycleableItems(int count, int indexToPass = -1)
        {
            var list = new List<TItemViewsHolder>(count);
            for (int i = 0; i < count; ++i)
            {
                TItemViewsHolder vh = CreateViewsHolder(indexToPass);
                vh.root.SetParent(_Params.Content, false);
                SetViewsHolderDisabled(vh);
                list.Add(vh);
            }
            return list;
        }

        // PORTED_RVA: 0x75eafe0
        protected internal void AddBufferredRecycleableItems(IList<TItemViewsHolder> vhs)
        {
            foreach (TItemViewsHolder vh in vhs)
                AddBufferredRecycleableItem(vh);
        }

        // PORTED_RVA: 0x75eb2a8
        protected internal void AddBufferredRecycleableItem(TItemViewsHolder vh)
        {
            _BufferredRecyclableItems.Add(vh);
        }

        // PORTED_RVA: 0x75eb318
        private void UpdateGalleryEffectIfNeeded(bool onlyIfEffectAmountChanged)
        {
            float overallAmount = _Params.effects.Gallery.OverallAmount;
            if (onlyIfEffectAmountChanged && _PrevGalleryEffectAmount == overallAmount)
                return;

            if (overallAmount == 0f)
            {
                if (_PrevGalleryEffectAmount == overallAmount)
                    return;

                RemoveGalleryEffectFromItems(_RecyclableItems, false);
                RemoveGalleryEffectFromItems(_BufferredRecyclableItems, false);
                RemoveGalleryEffectFromItems(_VisibleItems, true);
            }
            else
            {
                if (_VisibleItemsCount == 0 || _ItemsDesc.itemsCount == 0)
                    return;

                for (int i = 0; i < _VisibleItemsCount; ++i)
                {
                    TItemViewsHolder vh = _VisibleItems[i];
                    float vhRealInsetFromStart = vh.root.GetInsetFromParentEdge(_Params.Content, _InternalState.startEdge);
                    double vhSize = _ItemsDesc[vh.itemIndexInView];
                    double vhCenterRealInsetFromStart01 = Math.Min(1d, Math.Max(0d, (vhRealInsetFromStart + vhSize * 0.5d) / _InternalState.vpSize));

                    double vhDistFromVPPivot01Signed;
                    vh.root.localScale = ComposeGalleryEffectFinalAmount(_Params.effects.Gallery.Scale, vhCenterRealInsetFromStart01, out vhDistFromVPPivot01Signed);
                    vh.root.localEulerAngles = ComposeGalleryEffectFinalAmount(_Params.effects.Gallery.Rotation, vhCenterRealInsetFromStart01, out vhDistFromVPPivot01Signed);
                    OnApplyCustomGalleryEffects(vh, vhCenterRealInsetFromStart01, vhDistFromVPPivot01Signed * 2d);
                }
            }

            _PrevGalleryEffectAmount = _Params.effects.Gallery.OverallAmount;
        }

        // PORTED_RVA: 0x75eb628
        private Vector3 ComposeGalleryEffectFinalAmount(GalleryAnimation effectParams, double vhCenterRealInsetFromStart01, out double vhDistFromVPPivot01Signed)
        {
            float vpPivot = effectParams.ViewportPivot;
            double distFromPivotSigned = vhCenterRealInsetFromStart01 - vpPivot;
            int sign = Math.Sign(distFromPivotSigned);
            double distAbs = Math.Min(2d, Math.Abs(distFromPivotSigned));
            vhDistFromVPPivot01Signed = distAbs * sign;

            float exponent = Mathf.Clamp(effectParams.Exponent, 1f, 50f);
            float t = Mathf.Clamp01(Mathf.Pow(1f - (float)(distAbs / (Math.Abs(vpPivot - 0.5d) + 0.5d)), exponent));
            float amount = effectParams.Amount * _Params.effects.Gallery.OverallAmount;

            if (effectParams == _Params.effects.Gallery.Scale)
            {
                Vector3 baseVal = Vector3.one;
                Vector3 transformed = effectParams.TransformSpace.Transform(t);
                float minVal = _Params.effects.Gallery.Scale.MinValue;
                transformed.x = Mathf.Max(minVal, transformed.x);
                transformed.y = Mathf.Max(minVal, transformed.y);
                transformed.z = Mathf.Max(minVal, transformed.z);
                return Vector3.Lerp(baseVal, transformed, amount);
            }
            else
            {
                Vector3 baseVal = Vector3.zero;
                Quaternion q = Quaternion.Lerp(
                    Quaternion.Euler(effectParams.TransformSpace.From),
                    Quaternion.Euler(effectParams.TransformSpace.To),
                    t);
                Vector3 _ = q.eulerAngles;
                return Quaternion.Lerp(Quaternion.Euler(baseVal), q, amount).eulerAngles;
            }
        }

        // PORTED_RVA: 0x75eb9ec
        private void RemoveGalleryEffectFromItems(IList<TItemViewsHolder> vhs, bool areEnabled)
        {
            if (vhs == null)
                return;

            bool scaleToZero = _Params.optimization.ScaleToZeroInsteadOfDisable;
            Vector3 targetScaleIfScaleToZero = areEnabled ? Vector3.one : Vector3.zero;

            foreach (TItemViewsHolder vh in vhs)
            {
                if (vh != null && vh.root)
                {
                    if (scaleToZero)
                    {
                        if (vh.root.localScale != targetScaleIfScaleToZero)
                            vh.root.localScale = targetScaleIfScaleToZero;
                    }
                    else
                    {
                        vh.root.localScale = Vector3.one;
                    }
                    vh.root.localEulerAngles = Vector3.zero;
                    OnRemoveCustomGalleryEffects(vh);
                }
            }
        }

        // PORTED_RVA: 0x75ebed0
        private void OnCumulatedSizesOfAllItemsChanged(ref ContentSizeOrPositionChangeParams p)
        {
            _InternalState.ctVirtualSize = _InternalState.CalculateContentVirtualSize();
            _ReleaseFromPull.inProgress = false;
            UpdateCTVrtInsetFromVPS(ref p);
            ++_InternalState.totalNumberOfSizeChanges;
        }

        // PORTED_RVA: 0x75ebf54
        private double ChangeItemSizeAndUpdateContentSizeAccordingly(TItemViewsHolder viewsHolder, int itemIndexInView, double curSize, double requestedSize, bool itemEndEdgeStationary)
        {
            double deltaSize = requestedSize - curSize;
            double? ctInsetFromVPSOverride;
            double additionalCTDragAbstrDelta = 0d;
            _InternalState.CorrectParametersOnCTSizeChange(itemEndEdgeStationary, out ctInsetFromVPSOverride, ref additionalCTDragAbstrDelta, _InternalState.ctVirtualSize + deltaSize, deltaSize);

            int vhIndex;
            if (viewsHolder == null)
            {
                if (itemIndexInView < _VisibleItems[0].itemIndexInView)
                {
                    vhIndex = -1;
                }
                else if (itemIndexInView > _VisibleItems[_VisibleItemsCount - 1].itemIndexInView)
                {
                    vhIndex = _VisibleItemsCount;
                }
                else
                {
                    throw new OSAException("ChangeItemSizeAndUpdateContentSizeAccordingly: the item with itemIndexInView " + itemIndexInView + " is neither visible, nor before, nor after the visible items?");
                }
            }
            else
            {
                if (viewsHolder.root == null)
                    throw new OSAException("ChangeItemSizeAndUpdateContentSizeAccordingly: Unexpected state: ViewsHolder not found among visible items. Shouldn't happen if implemented according to documentation/examples");

                RectTransform.Edge edge;
                double inset;
                if (itemEndEdgeStationary)
                {
                    edge = _InternalState.endEdge;
                    inset = viewsHolder.root.GetInsetFromParentEdge(_Params.Content, edge) - additionalCTDragAbstrDelta;
                }
                else
                {
                    edge = _InternalState.startEdge;
                    inset = viewsHolder.root.GetInsetFromParentEdge(_Params.Content, edge) + additionalCTDragAbstrDelta;
                }

                viewsHolder.root.SetInsetAndSizeFromParentEdgeWithCurrentAnchors(edge, (float)inset, (float)requestedSize);
                vhIndex = _VisibleItems.IndexOf(viewsHolder);
            }

            if (itemEndEdgeStationary)
            {
                DragVisibleItemsRangeUnchecked(0, vhIndex, additionalCTDragAbstrDelta - deltaSize, false, false);
                if (additionalCTDragAbstrDelta != 0d)
                    DragVisibleItemsRangeUnchecked(vhIndex + 1, _VisibleItemsCount, additionalCTDragAbstrDelta, false, false);
            }
            else
            {
                DragVisibleItemsRangeUnchecked(vhIndex + 1, _VisibleItemsCount, deltaSize + additionalCTDragAbstrDelta, false, false);
                if (additionalCTDragAbstrDelta != 0d)
                    DragVisibleItemsRangeUnchecked(0, vhIndex, additionalCTDragAbstrDelta, false, false);
            }

            _ItemsDesc.BeginChangingItemsSizes(itemIndexInView);
            _ItemsDesc[itemIndexInView] = requestedSize;
            _ItemsDesc.EndChangingItemsSizes();

            var p = new ContentSizeOrPositionChangeParams
            {
                cancelSnappingIfAny = false,
                fireScrollPositionChangedEvent = true,
                keepVelocity = true,
                allowOutsideBounds = true,
                contentEndEdgeStationary = itemEndEdgeStationary,
                computeVisibilityParams = _ComputeVisibilityParams_Reusable_Empty,
            };
            OnCumulatedSizesOfAllItemsChanged(ref p);
            return requestedSize;
        }

        // PORTED_RVA: 0x75ec3ec
        private void OnItemsSizesChangedExternally(List<TItemViewsHolder> vhs, double[] sizes, bool itemEndEdgeStationary)
        {
            if (_ItemsDesc.itemsCount == 0)
                throw new OSAException("Cannot change item sizes externally if the items count is 0!");

            int count = vhs.Count;
            double ctSizeBefore = _InternalState.CalculateContentVirtualSize();

            _ItemsDesc.BeginChangingItemsSizes(vhs[0].itemIndexInView);
            for (int i = 0; i < count; ++i)
                _ItemsDesc[vhs[i].itemIndexInView] = sizes[i];
            _ItemsDesc.EndChangingItemsSizes();

            double ctSizeAfter = _InternalState.CalculateContentVirtualSize();
            double deltaSize = ctSizeAfter - ctSizeBefore;

            double? ctInsetFromVPSOverride;
            double additionalCTDragAbstrDelta = 0d;
            _InternalState.CorrectParametersOnCTSizeChange(itemEndEdgeStationary, out ctInsetFromVPSOverride, ref additionalCTDragAbstrDelta, ctSizeAfter, deltaSize);

            double newCTInset = _InternalState.ctVirtualInsetFromVPS_Cached - (itemEndEdgeStationary ? deltaSize : 0d) + additionalCTDragAbstrDelta;

            var p = new ContentSizeOrPositionChangeParams
            {
                cancelSnappingIfAny = true,
                fireScrollPositionChangedEvent = false,
                keepVelocity = true,
                allowOutsideBounds = true,
                contentEndEdgeStationary = itemEndEdgeStationary,
                contentInsetOverride = newCTInset,
            };
            OnCumulatedSizesOfAllItemsChanged(ref p);
            CorrectPositionsOfVisibleItems(true, true);
        }

        // PORTED_RVA: 0x75ec650
        private void OnScrollViewSizeChangedBase()
        {
            if (ScrollViewSizeChanged != null)
                ScrollViewSizeChanged();
            OnScrollViewSizeChanged();
        }

        // PORTED_RVA: 0x75ec688
        private void RecomputeVisibility_Auto(out bool looped)
        {
            looped = false;
            if (_InternalState.VirtualScrollableArea <= 0d || GetItemsCount() == 0)
                return;

            if (_VisibleItemsCount == 0)
            {
                looped = ComputeVisibilityForCurrentPositionRawParams(false, true, -0.1f);
                looped |= ComputeVisibilityForCurrentPositionRawParams(false, true, 0.1f);
                return;
            }

            float firstInsetStart = GetItemRealInsetFromParentStart(_VisibleItems[0].root);
            double paddingStart = _InternalState.paddingContentStart;

            if (GetItemsCount() > 1)
            {
                float lastInsetEnd = GetItemRealInsetFromParentEnd(_VisibleItems[_VisibleItemsCount - 1].root);
                double paddingEnd = _InternalState.paddingContentEnd;
                if (lastInsetEnd > paddingEnd + 1d)
                    looped = ComputeVisibilityForCurrentPositionRawParams(false, true, -0.1f);
            }

            if (firstInsetStart > paddingStart + 1d)
                looped |= ComputeVisibilityForCurrentPositionRawParams(false, true, 0.1f);
        }

        // PORTED_RVA: 0x75ec884
        private void ForceRebuildLayout()
        {
            if (_InternalState.computeVisibilityTwinPassScheduled)
                throw new OSAException(OSAConst.EXCEPTION_SCHEDULE_TWIN_PASS_CALL_ALLOWANCE);

            _ForceRebuildLayoutScheduled = false;
            _Rebuilding = true;
            OnScrollViewSizeChangedBase();
            RebuildLayoutDueToScrollViewSizeChange();
            Refresh(false, true);
            _Rebuilding = false;
            PostRebuildLayoutDueToScrollViewSizeChange();
        }

        // PORTED_RVA: 0x75ec968
        private bool ForceUpdateViewsHolder(TItemViewsHolder vh)
        {
            if (_InternalState.computeVisibilityTwinPassScheduled)
                throw new OSAException("You shouldn't call ForceUpdateViewsHolderIfVisible during a ComputeVisibilityForCurrentPosition, UpdateViewsHolder or CreateViewsHolder");

            UpdateViewsHolder(vh);
            bool twinPass = _InternalState.ConsumeFlag_computeVisibilityTwinPassScheduled();
            if (twinPass)
            {
                bool endStationary = _InternalState.ConsumeFlag_preferKeepingCTEndEdgeStationaryInNextComputeVisibilityTwinPass();
                ForceRebuildViewsHolderAndUpdateSize(vh, endStationary, true, true);
            }
            return twinPass;
        }

        // PORTED_RVA: 0x75eca7c
        private double ClampDouble(double t, double min, double max)
        {
            if (t < min)
                return min;
            if (t > max)
                return max;
            return t;
        }

        // PORTED_RVA: 0x75eca9c
        protected OSA()
        {
        }
    }
}
