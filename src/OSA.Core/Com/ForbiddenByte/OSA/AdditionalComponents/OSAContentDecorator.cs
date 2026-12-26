// PORTED_CLASS: Com.ForbiddenByte.OSA.AdditionalComponents.OSAContentDecorator

using UnityEngine;
using Com.ForbiddenByte.OSA.Core;
using frame8.Logic.Misc.Other.Extensions;

namespace Com.ForbiddenByte.OSA.AdditionalComponents
{
    public class OSAContentDecorator : MonoBehaviour
    {
        public enum InsetEdgeEnum
        {
            START = 0,
            END = 1,
        }

        public enum ControlOSAPaddingMode
        {
            DONT_CONTROL = 0,
            ONCE_AT_INIT = 1,
            ADAPTIVE = 2,
        }

        [SerializeField]
        private InsetEdgeEnum _InsetEdge;

        [SerializeField]
        [Tooltip("How far from the InsetEdge should this be positioned. Can be normalized ([0, 1]), if InsetIsNormalized=true, or raw. Default is 0")]
        private float _Inset;

        [SerializeField]
        [Tooltip("If false, will interpret the Inset property as the raw distance from InsetEdge, rather than the normalized inset relative to the content's full size")]
        private bool _InsetIsNormalized = true;

        [SerializeField]
        private bool _DisableWhenNotVisible = true;

        [SerializeField]
        [Tooltip("If false, won't be dragged together with the OSA's content when it's pulled when already at the scrolling limit")]
        private bool _AffectedByElasticity;

        [SerializeField]
        [Tooltip("Sets when the OSA's padding from InsetEdge will be controlled to be the same as this object's size.\nOnce at initialization, or adapting continuously, or none (i.e. you'll probably set OSA's padding manually, in case the decorator shouldn't overlap with items).\nOnly works if Inset is 0")]
        private ControlOSAPaddingMode _ControlOSAPaddingAtInsetEdge = ControlOSAPaddingMode.ONCE_AT_INIT;

        [SerializeField]
        [Tooltip("If null, will use the first an implementation of IOSA found in parents")]
        private RectTransform _OSATransform;

        private RectTransform _ParentRT;
        private RectTransform _RT;
        private IOSA _OSA;
        private bool _Initialized;
        private double _LastKnownInset;
        private double _MyLastKnownSize;
        private RectOffset _OSALastKnownPadding = new RectOffset();

        // PORTED_RVA: 0x9033808
        public void Init()
        {
            _RT = transform as RectTransform;
            _ParentRT = _RT.parent as RectTransform;
            if (_OSA != null)
            {
                _OSA = _OSATransform.GetComponent(typeof(IOSA)) as IOSA;
                if (_OSA == null)
                    throw new OSAException("Component implementing IOSA not found on the specified object '" + _OSATransform.name + "'");
            }
            else
            {
                _OSA = _ParentRT.GetComponentInParent(typeof(IOSA)) as IOSA;
                if (_OSA == null)
                    throw new OSAException("Component implementing IOSA not found in parents");
            }

            if (_OSA.BaseParameters.Viewport != _ParentRT)
                throw new OSAException(typeof(OSAContentDecorator).Name + " can only work when attached to a direct child of OSA's Viewport.");

            if (_ControlOSAPaddingAtInsetEdge != ControlOSAPaddingMode.DONT_CONTROL)
            {
                if (_OSA.IsInitialized)
                    Debug.Log("OSA's content padding can't be set after OSA was initialized. You're most probably calling OSA.Init manually(), in which case make sure to also manually call Init() on this decorator, before OSA.Init()");
                else
                    SetOSAPadding();
            }

            _OSA.ScrollPositionChanged += OSAScrollPositionChanged;
            _Initialized = true;
        }

        // PORTED_RVA: 0x9033e58
        private void Awake()
        {
            gameObject.SetActive(false);
            if (!_Initialized)
                Init();
        }

        // PORTED_RVA: 0x9033e98
        private void OnEnable()
        {
            if (!_Initialized)
                return;

            _OSA.ScrollPositionChanged -= OSAScrollPositionChanged;
            _OSA.ScrollPositionChanged += OSAScrollPositionChanged;
        }

        // PORTED_RVA: 0x9034030
        private void OnDisable()
        {
            if (_Initialized && !_DisableWhenNotVisible)
                _OSA.ScrollPositionChanged -= OSAScrollPositionChanged;
        }

        // PORTED_RVA: 0x903413c
        private void OnDestroy()
        {
            if (_Initialized)
                _OSA.ScrollPositionChanged -= OSAScrollPositionChanged;
        }

        // PORTED_RVA: 0x903423c
        private void Update()
        {
            if (_Initialized && _ControlOSAPaddingAtInsetEdge == ControlOSAPaddingMode.ADAPTIVE)
                AdaptToPadding();
        }

        // PORTED_RVA: 0x903455c
        public void SetInset(float newInset)
        {
            _Inset = newInset;
            if (_OSA != null && _Initialized)
                OSAScrollPositionChanged(0d);
        }

        // PORTED_RVA: 0x9034258
        public void AdaptToPadding()
        {
            if (_ControlOSAPaddingAtInsetEdge != ControlOSAPaddingMode.ADAPTIVE || _OSA == null || !_OSA.IsInitialized)
                return;

            float myNewSize = _RT.rect.size[_OSA.GetLayoutInfoReadonly().hor0_vert1];
            if (_LastKnownInset == (double)_Inset && _MyLastKnownSize == (double)myNewSize && IsSamePadding(_OSALastKnownPadding, _OSA.BaseParameters.ContentPadding))
                return;

            SetPadding(myNewSize);
            _OSA.ForceRebuildLayoutNow();
        }

        // PORTED_RVA: 0x9033d58
        private void SetOSAPadding()
        {
            Rect rect = _RT.rect;
            float mySize = _OSA.IsHorizontal ? rect.width : rect.height;
            SetPadding(mySize);
        }

        // PORTED_RVA: 0x9034a14
        private void SetPadding(double myNewSize)
        {
            BaseParams baseParams = _OSA.BaseParameters;
            int padding = (int)((double)_Inset + myNewSize + 0.6f);
            RectOffset contentPadding = baseParams.ContentPadding;
            if (_InsetEdge == InsetEdgeEnum.START)
            {
                if (baseParams.Orientation == BaseParams.OrientationEnum.HORIZONTAL)
                    contentPadding.left = padding;
                else
                    contentPadding.top = padding;
            }
            else
            {
                if (baseParams.Orientation == BaseParams.OrientationEnum.HORIZONTAL)
                    contentPadding.right = padding;
                else
                    contentPadding.bottom = padding;
            }

            _LastKnownInset = _Inset;
            _MyLastKnownSize = myNewSize;
            _OSALastKnownPadding = new RectOffset(contentPadding.left, contentPadding.right, contentPadding.top, contentPadding.bottom);
        }

        // PORTED_RVA: 0x9034954
        private bool IsSamePadding(RectOffset a, RectOffset b)
        {
            return a.left == b.left && a.right == b.right && a.top == b.top && a.bottom == b.bottom;
        }

        // PORTED_RVA: 0x9034578
        private void OSAScrollPositionChanged(double scrollPos)
        {
            LayoutInfo layoutInfo = _OSA.GetLayoutInfoReadonly();
            double contentInset;
            RectTransform.Edge edge;
            if (_InsetEdge == InsetEdgeEnum.START)
            {
                contentInset = _OSA.ContentVirtualInsetFromViewportStart;
                edge = layoutInfo.startEdge;
            }
            else
            {
                contentInset = _OSA.ContentVirtualInsetFromViewportEnd;
                edge = layoutInfo.endEdge;
            }

            float mySize = _RT.rect.size[layoutInfo.hor0_vert1];
            double inset = _Inset;
            double vpSize = layoutInfo.vpSize;
            if (_InsetIsNormalized)
                inset = (_OSA.GetContentSize() - (double)mySize) * inset;

            double finalInset = contentInset + inset;
            bool shouldDisable = false;
            if (finalInset >= 0d)
            {
                if (finalInset >= vpSize)
                {
                    finalInset = vpSize;
                    shouldDisable = _DisableWhenNotVisible;
                }
            }
            else
            {
                double minInset = -(double)mySize;
                if (finalInset <= minInset)
                {
                    finalInset = minInset;
                    shouldDisable = _DisableWhenNotVisible;
                }
            }

            bool shouldBeActive = !shouldDisable;
            if (gameObject.activeSelf != shouldBeActive)
                gameObject.SetActive(shouldBeActive);

            if (shouldDisable)
                return;

            if (finalInset > 0d && contentInset > 0.1d && !_AffectedByElasticity)
                finalInset = _Inset;

            _RT.SetInsetAndSizeFromParentEdgeWithCurrentAnchors(edge, (float)finalInset, mySize);
        }

        // PORTED_RVA: 0x9034c08
        public OSAContentDecorator()
        {
        }
    }
}
