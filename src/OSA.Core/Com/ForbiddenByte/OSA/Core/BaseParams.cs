// PORTED_CLASS: Com.ForbiddenByte.OSA.Core.BaseParams
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using frame8.Logic.Misc.Other.Extensions;
using Com.ForbiddenByte.OSA.Core.Data.Animations;
using Com.ForbiddenByte.OSA.Core.Data.Gallery;

namespace Com.ForbiddenByte.OSA.Core
{
    [Serializable]
    public class BaseParams
    {
        public enum OrientationEnum
        {
            VERTICAL = 0,
            HORIZONTAL = 1,
        }

        public enum ContentGravity
        {
            FROM_PIVOT = 0,
            START = 1,
            CENTER = 2,
            END = 3,
        }

        [Serializable]
        public class Effects
        {
            public const float DEFAULT_MAX_SPEED = 10000f;
            public const float MAX_SPEED = 1000000f;
            public const float MAX_SPEED_IF_LOOPING = 10000f;

            [Tooltip("This RawImage will be scrolled together with the content. \nThe content is always stationary (this is the way the recycling process works), so the scrolling effect is faked by scrolling the texture's x/y.\nTip: use a seamless/looping background texture for best visual results")]
            [SerializeField]
            [FormerlySerializedAs("contentVisual")]
            private RawImage _ContentVisual;

            [SerializeField]
            [FormerlySerializedAs("elasticMovement")]
            private bool _ElasticMovement = true;

            [SerializeField]
            [FormerlySerializedAs("pullElasticity")]
            private float _PullElasticity = 0.3f;

            [SerializeField]
            [FormerlySerializedAs("releaseTime")]
            private float _ReleaseTime = 0.1f;

            [SerializeField]
            [FormerlySerializedAs("inertia")]
            private bool _Inertia = true;

            [Tooltip("What percent (0=0%, 1=100%) of the velociy will be lost per second after the drag ended. 1=all(immediate stop), 0=none(maitain constant scrolling speed indefinitely)")]
            [Range(0f, 1f)]
            [SerializeField]
            [FormerlySerializedAs("inertiaDecelerationRate")]
            private float _InertiaDecelerationRate = 0.865f;

            [SerializeField]
            [Tooltip("Stop any movement from inertia or scrolling animations when a mouse click/touch begins")]
            private bool _CutMovementOnPointerDown = true;

            [SerializeField]
            [FormerlySerializedAs("maxSpeed")]
            private float _MaxSpeed = DEFAULT_MAX_SPEED;

            [Tooltip("If enabled, multiple drags in the same direction will lead to greater speeds")]
            [SerializeField]
            private bool _TransientSpeedBetweenDrags = true;

            [Tooltip("If true: When the last item is reached, the first one appears after it, basically allowing you to scroll infinitely.\n Initially intended for things like spinners, but it can be used for anything alike.\n It may interfere with other functionalities in some very obscure/complex contexts/setups, so be sure to test the hell out of it.\n Also please note that sometimes during dragging the content, the actual looping changes the Unity's internal PointerEventData for the current click/touch pointer id, so if you're also externally tracking the current click/touch, in this case only 'PointerEventData.pointerCurrentRaycast' and 'PointerEventData.position'(current position) are preserved, the other ones are reset to defaults to assure a smooth loop transition. Sorry for the long decription. Here's an ASCII potato: @")]
            [SerializeField]
            [FormerlySerializedAs("loopItems")]
            private bool _LoopItems;

            [Tooltip("The contentVisual's additional drag factor. Examples:\n-2: the contentVisual will move exactly by the same amount as the items, but in the opposite direction\n-1: no movement\n 0: same speed (together with the items)\n 1: 2x faster in the same direction\n 2: 3x faster etc.")]
            [Range(-5f, 5f)]
            [SerializeField]
            private float _ContentVisualParallaxEffect = -0.85f;

            [SerializeField]
            private GalleryEffectParams _Gallery = new GalleryEffectParams();

            [Range(0f, 1f)]
            [SerializeField]
            [HideInInspector]
            [FormerlySerializedAs("galleryEffectAmount")]
            private float _GalleryEffectAmount;

            [Range(0f, 1f)]
            [SerializeField]
            [HideInInspector]
            [FormerlySerializedAs("galleryEffectViewportPivot")]
            private float _GalleryEffectViewportPivot = 0.5f;

            private bool _HasContentVisual;

            [Obsolete("Use ContentVisual instead", true)]
            public RawImage contentVisual
            {
                // PORTED_RVA: 0x902bf34
                get { return _ContentVisual; }
                // PORTED_RVA: 0x902bf3c
                set { _ContentVisual = value; }
            }

            public RawImage ContentVisual
            {
                // PORTED_RVA: 0x902bf44
                get { return _ContentVisual; }
                // PORTED_RVA: 0x902bf4c
                set { _ContentVisual = value; }
            }

            [Obsolete("Use ElasticMovement instead", true)]
            public bool elasticMovement
            {
                // PORTED_RVA: 0x902bf54
                get { return _ElasticMovement; }
                // PORTED_RVA: 0x902bf5c
                set { _ElasticMovement = value; }
            }

            public bool ElasticMovement
            {
                // PORTED_RVA: 0x902bf64
                get { return _ElasticMovement; }
                // PORTED_RVA: 0x902bf6c
                set { _ElasticMovement = value; }
            }

            [Obsolete("Use PullElasticity instead", true)]
            public float pullElasticity
            {
                // PORTED_RVA: 0x902bf74
                get { return _PullElasticity; }
                // PORTED_RVA: 0x902bf7c
                set { _PullElasticity = value; }
            }

            public float PullElasticity
            {
                // PORTED_RVA: 0x902bf84
                get { return _PullElasticity; }
                // PORTED_RVA: 0x902bf8c
                set { _PullElasticity = value; }
            }

            [Obsolete("Use ReleaseTime instead", true)]
            public float releaseTime
            {
                // PORTED_RVA: 0x902bf94
                get { return _ReleaseTime; }
                // PORTED_RVA: 0x902bf9c
                set { _ReleaseTime = value; }
            }

            public float ReleaseTime
            {
                // PORTED_RVA: 0x902bfa4
                get { return _ReleaseTime; }
                // PORTED_RVA: 0x902bfac
                set { _ReleaseTime = value; }
            }

            [Obsolete("Use Inertia instead", true)]
            public bool inertia
            {
                // PORTED_RVA: 0x902bfb4
                get { return _Inertia; }
                // PORTED_RVA: 0x902bfbc
                set { _Inertia = value; }
            }

            public bool Inertia
            {
                // PORTED_RVA: 0x902bfc4
                get { return _Inertia; }
                // PORTED_RVA: 0x902bfcc
                set { _Inertia = value; }
            }

            [Obsolete("Use InertiaDecelerationRate instead", true)]
            public float inertiaDecelerationRate
            {
                // PORTED_RVA: 0x902bfd4
                get { return _InertiaDecelerationRate; }
                // PORTED_RVA: 0x902bfdc
                set { _InertiaDecelerationRate = value; }
            }

            public float InertiaDecelerationRate
            {
                // PORTED_RVA: 0x902bfe4
                get { return _InertiaDecelerationRate; }
                // PORTED_RVA: 0x902bfec
                set { _InertiaDecelerationRate = value; }
            }

            public bool CutMovementOnPointerDown
            {
                // PORTED_RVA: 0x902bff4
                get { return _CutMovementOnPointerDown; }
                // PORTED_RVA: 0x902bffc
                set { _CutMovementOnPointerDown = value; }
            }

            [Obsolete("Use MaxSpeed instead", true)]
            public float maxSpeed
            {
                // PORTED_RVA: 0x902c004
                get { return _MaxSpeed; }
                // PORTED_RVA: 0x902c00c
                set { _MaxSpeed = value; }
            }

            public float MaxSpeed
            {
                // PORTED_RVA: 0x902c014
                get { return _MaxSpeed; }
                // PORTED_RVA: 0x902c01c
                set { _MaxSpeed = value; }
            }

            public bool TransientSpeedBetweenDrags
            {
                // PORTED_RVA: 0x902c024
                get { return _TransientSpeedBetweenDrags; }
                // PORTED_RVA: 0x902c02c
                protected set { _TransientSpeedBetweenDrags = value; }
            }

            [Obsolete("Use LoopItems instead", true)]
            public bool loopItems
            {
                // PORTED_RVA: 0x902c034
                get { return _LoopItems; }
                // PORTED_RVA: 0x902c03c
                set { _LoopItems = value; }
            }

            public bool LoopItems
            {
                // PORTED_RVA: 0x902c044
                get { return _LoopItems; }
                // PORTED_RVA: 0x902c04c
                set { _LoopItems = value; }
            }

            public float ContentVisualParallaxEffect
            {
                // PORTED_RVA: 0x902c054
                get { return _ContentVisualParallaxEffect; }
                // PORTED_RVA: 0x902c05c
                set { _ContentVisualParallaxEffect = value; }
            }

            public GalleryEffectParams Gallery
            {
                // PORTED_RVA: 0x902c064
                get { return _Gallery; }
                // PORTED_RVA: 0x902c06c
                set { _Gallery = value; }
            }

            [Obsolete("Use GalleryEffectAmount instead", true)]
            public float galleryEffectAmount
            {
                // PORTED_RVA: 0x902c074
                get { return _Gallery.OverallAmount; }
                // PORTED_RVA: 0x902c08c
                set { _Gallery.OverallAmount = value; }
            }

            [Obsolete("Use Gallery.OverallAmount instead")]
            public float GalleryEffectAmount
            {
                // PORTED_RVA: 0x902c0a4
                get { return _Gallery.OverallAmount; }
                // PORTED_RVA: 0x902c0bc
                set { _Gallery.OverallAmount = value; }
            }

            [Obsolete("Use GalleryEffectViewportPivot instead", true)]
            public float galleryEffectViewportPivot
            {
                // PORTED_RVA: 0x902c0d4
                get { return _Gallery.Scale.ViewportPivot; }
                // PORTED_RVA: 0x902c0f8
                set { _Gallery.Scale.ViewportPivot = value; }
            }

            [Obsolete("Use Gallery.Scale.ViewportPivot instead")]
            public float GalleryEffectViewportPivot
            {
                // PORTED_RVA: 0x902c11c
                get { return _Gallery.Scale.ViewportPivot; }
                // PORTED_RVA: 0x902c140
                set { _Gallery.Scale.ViewportPivot = value; }
            }

            public bool HasContentVisual
            {
                // PORTED_RVA: 0x902c164
                get { return _HasContentVisual; }
            }

            // PORTED_RVA: 0x902bab0
            public void InitIfNeeded()
            {
                _HasContentVisual = ContentVisual != null;

                float maxAllowed = LoopItems ? MAX_SPEED_IF_LOOPING : MAX_SPEED;
                string maxAllowedName = LoopItems ? "MAX_SPEED_IF_LOOPING" : "MAX_SPEED";
                float clamped = Mathf.Clamp(MaxSpeed, 0f, maxAllowed);
                if (Math.Abs(clamped - MaxSpeed) > 1f)
                {
                    Debug.Log(
                        "OSA: maxSpeed(" + MaxSpeed.ToString("#########.00") +
                        ") value is negative or exceeded " + maxAllowedName + "(" +
                        maxAllowed.ToString("#########.00") + "). Clamped it to " +
                        clamped.ToString("#########.00"));
                    MaxSpeed = clamped;
                }

                if (ElasticMovement && LoopItems)
                {
                    ElasticMovement = false;
                    Debug.Log("OSA: 'elasticMovement' was set to false, because 'loopItems' is true. Elasticity only makes sense when there is an end");
                }

                if (HasContentVisual)
                    ContentVisual.rectTransform.MatchParentSize(true);

                InitGalleryEffectMigrations();
            }

            // PORTED_RVA: 0x902c16c
            private void InitGalleryEffectMigrations()
            {
                float defaultVal = 0f;
                if (_GalleryEffectAmount != defaultVal)
                {
                    string msg =
                        "OSA: Please go to BaseParams.cs, comment the [HideInInspector] attribute on _GalleryEffectAmount, then set this property to " +
                        defaultVal.ToString() +
                        " (the default) in inspector, as this property will be removed in next versions. Use Gallery.OverallAmount instead to set the gallery effect amount. It's available through inspector. Will use _GalleryEffectAmount as the active one.";
                    if (Gallery.OverallAmount != defaultVal)
                    {
                        msg +=
                            ". Additional migration warning: Both _GalleryEffectAmount and Gallery.OverallAmount are non-default (non " +
                            defaultVal.ToString() + ").";
                    }
                    Gallery.OverallAmount = _GalleryEffectAmount;
                    Debug.Log(msg);
                }

                defaultVal = 0.5f;
                if (_GalleryEffectViewportPivot != defaultVal)
                {
                    string msg =
                        "OSA: Please go to BaseParams.cs, comment the [HideInInspector] attribute on _GalleryEffectViewportPivot, then set this property to " +
                        defaultVal.ToString() +
                        " (the default) in inspector, as this property will be removed in next versions. Use Gallery.Scale.ViewportPivot instead to set the gallery effect pivot. It's available through inspector. Preserving the value of _GalleryEffectViewportPivot as the active one.";
                    if (Gallery.Scale.ViewportPivot != defaultVal)
                    {
                        msg +=
                            ". Additional migration warning: Both _GalleryEffectViewportPivot and Gallery.Scale.ViewportPivot are non-default (non " +
                            defaultVal.ToString() + ").";
                    }
                    Gallery.Scale.ViewportPivot = _GalleryEffectViewportPivot;
                    Debug.Log(msg);
                }
            }

            // PORTED_RVA: 0x902b864
            public Effects()
            {
            }
        }

        [Serializable]
        public class NavigationParams
        {
            [Tooltip("Uses EventSystem.current (by default) to scroll to the currently selected item, if it's a ViewsHolder. Disabled by default for backward-compatibility.")]
            [SerializeField]
            private bool _Enabled;

            [Tooltip("Maximum depth up to which to search for a ViewsHolder in the parents of the currently selected GameObject (By default, EventSystem.current.currentSelectedGameObject). \nA value of 0 means the selected GameObject itself should be the same as ViewsHolder.root. \nIf you have a Button that's selectable and it's a direct child of the ViewsHolder.root, the depth is 1.  \nDon't use a high value unnecessarily, as it affects performance. Default is 2.")]
            [SerializeField]
            private int _MaxSearchDepthForViewsHolder = 2;

            [Tooltip("Duration of scrolling to outside items when they're selected. Use 0 for no animation (immediate jump).\nClamped to (0, 1) and then again based on the input module's 'max actions per second'. Default is 0.1")]
            [SerializeField]
            private float _ScrollDuration = 0.1f;

            [Tooltip("If on, will center the selected item in the Viewport. Default is false")]
            [SerializeField]
            private bool _Centered;

            [Tooltip("Increase this to add more space between the focused (selected) item and the edge towards which you navigate. This is useful for scenarios like when you have some items that aren't selectable, but still want to see the ones after them (and thus, select them).\nHas no effect if Centered=true")]
            [SerializeField]
            private float _AdditionalSpacingTowardsEdge;

            public bool Enabled
            {
                // PORTED_RVA: 0x902c450
                get { return _Enabled; }
                // PORTED_RVA: 0x902c458
                set { _Enabled = value; }
            }

            public int MaxSearchDepthForViewsHolder
            {
                // PORTED_RVA: 0x902c460
                get { return _MaxSearchDepthForViewsHolder; }
                // PORTED_RVA: 0x902c468
                set { _MaxSearchDepthForViewsHolder = value; }
            }

            public float ScrollDuration
            {
                // PORTED_RVA: 0x902c470
                get { return _ScrollDuration; }
                // PORTED_RVA: 0x902c478
                set { _ScrollDuration = value; }
            }

            public bool Centered
            {
                // PORTED_RVA: 0x902c480
                get { return _Centered; }
                // PORTED_RVA: 0x902c488
                set { _Centered = value; }
            }

            public float AdditionalSpacingTowardsEdge
            {
                // PORTED_RVA: 0x902c490
                get { return _AdditionalSpacingTowardsEdge; }
                // PORTED_RVA: 0x902c498
                set { _AdditionalSpacingTowardsEdge = value; }
            }

            // PORTED_RVA: 0x902be8c
            public void InitIfNeeded()
            {
            }

            // PORTED_RVA: 0x902b918
            public NavigationParams()
            {
            }
        }

        [Serializable]
        public class Optimization
        {
            [Tooltip("How many objects besides the visible ones to keep in memory at max. \nBy default, no more than the heuristically found \"ideal\" number of items will be held in memory.\nSet to a positive integer to limit it. In this case, you'll either use more RAM than needed or more CPU than needed. One advantage is that you can get a predictable usage of the resources (for example, by specifying a constant bin size, no item will be destroyed if the actual visible items count won't exceed that).\nNote that this doesn't include the 'buffered' items, which by design can't be directly destroyed")]
            [SerializeField]
            [FormerlySerializedAs("recycleBinCapacity")]
            private int _RecycleBinCapacity = -1;

            [SerializeField]
            [FormerlySerializedAs("scaleToZeroInsteadOfDisable")]
            private bool _ScaleToZeroInsteadOfDisable;

            [SerializeField]
            [FormerlySerializedAs("forceLayoutRebuildOnBeginSmoothScroll")]
            private bool _ForceLayoutRebuildOnBeginSmoothScroll = true;

            [SerializeField]
            [FormerlySerializedAs("forceLayoutRebuildOnDrag")]
            private bool _ForceLayoutRebuildOnDrag;

            [SerializeField]
            [Tooltip("Whether to sort the actual GameObjects representing the items under the Content. Only use if needed, as it slightly affects performance. Off by default")]
            private bool _KeepItemsSortedInHierarchy;

            [SerializeField]
            [Tooltip("When the list becomes empty, should the currently cached item views be kept (True) or destroyed in order to start with a fresh state (False)? False by default")]
            private bool _KeepItemsPoolOnEmptyList;

            [SerializeField]
            [Tooltip("When the ScrollView is rebuilt (as when its size changes), should the currently cached item views be kept (True) or destroyed in order to start with a fresh state (False)? False by default")]
            private bool _KeepItemsPoolOnLayoutRebuild;

            [SerializeField]
            [Tooltip("When the ScrollView is rebuilt (as when its size changes), should the currently cached item sizes views be kept (True)? False by default")]
            private bool _KeepItemsSizesOnLayoutRebuild;

            [SerializeField]
            [Tooltip("When the ScrollView changes its size (as when the orientation changes), should we try (best-effort) to preserve the exact position of all visible items and OSA's velocity?\nOf course you usually want this, and at least the position of all items is already preserved by default, but in some cases, such as when you're changing items' sizes on the fly or applying CSF patterns, the scroll position jumps a few times to accommodate those dynamic changes\nThis property handles that. And it's off by default for backwards-compatibility, but also because of a small performance hit")]
            private bool _ResponsiveOnScrollViewSizeChange;

            [Obsolete("Use RecycleBinCapacity instead", true)]
            public int recycleBinCapacity
            {
                // PORTED_RVA: 0x902c4a0
                get { return _RecycleBinCapacity; }
                // PORTED_RVA: 0x902c4a8
                set { _RecycleBinCapacity = value; }
            }

            public int RecycleBinCapacity
            {
                // PORTED_RVA: 0x902c4b0
                get { return _RecycleBinCapacity; }
                // PORTED_RVA: 0x902c4b8
                set { _RecycleBinCapacity = value; }
            }

            [Obsolete("Use ScaleToZeroInsteadOfDisable instead", true)]
            public bool scaleToZeroInsteadOfDisable
            {
                // PORTED_RVA: 0x902c4c0
                get { return _ScaleToZeroInsteadOfDisable; }
                // PORTED_RVA: 0x902c4c8
                set { _ScaleToZeroInsteadOfDisable = value; }
            }

            public bool ScaleToZeroInsteadOfDisable
            {
                // PORTED_RVA: 0x902c4d0
                get { return _ScaleToZeroInsteadOfDisable; }
                // PORTED_RVA: 0x902c4d8
                set { _ScaleToZeroInsteadOfDisable = value; }
            }

            [Obsolete("Use ForceLayoutRebuildOnBeginSmoothScroll instead", true)]
            public bool forceLayoutRebuildOnBeginSmoothScroll
            {
                // PORTED_RVA: 0x902c4e0
                get { return _ForceLayoutRebuildOnBeginSmoothScroll; }
                // PORTED_RVA: 0x902c4e8
                set { _ForceLayoutRebuildOnBeginSmoothScroll = value; }
            }

            public bool ForceLayoutRebuildOnBeginSmoothScroll
            {
                // PORTED_RVA: 0x902c4f0
                get { return _ForceLayoutRebuildOnBeginSmoothScroll; }
                // PORTED_RVA: 0x902c4f8
                set { _ForceLayoutRebuildOnBeginSmoothScroll = value; }
            }

            [Obsolete("Use ForceLayoutRebuildOnDrag instead", true)]
            public bool forceLayoutRebuildOnDrag
            {
                // PORTED_RVA: 0x902c500
                get { return _ForceLayoutRebuildOnDrag; }
                // PORTED_RVA: 0x902c508
                set { _ForceLayoutRebuildOnDrag = value; }
            }

            public bool ForceLayoutRebuildOnDrag
            {
                // PORTED_RVA: 0x902c510
                get { return _ForceLayoutRebuildOnDrag; }
                // PORTED_RVA: 0x902c518
                set { _ForceLayoutRebuildOnDrag = value; }
            }

            public bool KeepItemsSortedInHierarchy
            {
                // PORTED_RVA: 0x902c520
                get { return _KeepItemsSortedInHierarchy; }
                // PORTED_RVA: 0x902c528
                set { _KeepItemsSortedInHierarchy = value; }
            }

            public bool KeepItemsPoolOnEmptyList
            {
                // PORTED_RVA: 0x902c530
                get { return _KeepItemsPoolOnEmptyList; }
                // PORTED_RVA: 0x902c538
                set { _KeepItemsPoolOnEmptyList = value; }
            }

            public bool KeepItemsPoolOnLayoutRebuild
            {
                // PORTED_RVA: 0x902c540
                get { return _KeepItemsPoolOnLayoutRebuild; }
                // PORTED_RVA: 0x902c548
                set { _KeepItemsPoolOnLayoutRebuild = value; }
            }

            public bool KeepItemsSizesOnLayoutRebuild
            {
                // PORTED_RVA: 0x902c550
                get { return _KeepItemsSizesOnLayoutRebuild; }
                // PORTED_RVA: 0x902c558
                set { _KeepItemsSizesOnLayoutRebuild = value; }
            }

            public bool ResponsiveOnScrollViewSizeChange
            {
                // PORTED_RVA: 0x902c560
                get { return _ResponsiveOnScrollViewSizeChange; }
                // PORTED_RVA: 0x902c568
                set { _ResponsiveOnScrollViewSizeChange = value; }
            }

            // PORTED_RVA: 0x902b998
            public Optimization()
            {
            }
        }

        [SerializeField]
        private RectTransform _Content;

        [Tooltip("If null, the scrollRect is considered to be the viewport")]
        [SerializeField]
        [FormerlySerializedAs("viewport")]
        private RectTransform _Viewport;

        [SerializeField]
        private OrientationEnum _Orientation;

        [SerializeField]
        private Scrollbar _Scrollbar;

        [Tooltip("The sensivity to the Mouse's scrolling wheel or similar input methods. Not related to dragging or scrolling via scrollbar")]
        [SerializeField]
        private float _ScrollSensivity = 100f;

        [Tooltip("The sensivity to the Mouse's horizontal scrolling wheel (where supported) or similar input methods that send scroll signals on the horizontal axis. Not related to dragging or scrolling via scrollbar. \nIt's set to a positive value by default to comply with Unity's ScrollRect (which for some reason inverts the left and right directions). \nIf you'll nest OSA in a regular horizontal ScrollRect, set the ScrollRect's sensivity to a positive value and OSA's ScrollSensivityOnXAxis to a negative value to get an intuitive scroll")]
        [SerializeField]
        private float _ScrollSensivityOnXAxis = 100f;

        [SerializeField]
        [Tooltip("Padding for the 4 edges of the content panel.\nTip: if using a fixed, constant ItemTransversalSize, also set the paddings in the transversal direction to -1 (left/right for vertical ScrollView and vice-versa). This aligns the item in the center, transversally")]
        [FormerlySerializedAs("contentPadding")]
        private RectOffset _ContentPadding = new RectOffset();

        [SerializeField]
        [FormerlySerializedAs("contentGravity")]
        private ContentGravity _Gravity = ContentGravity.START;

        [Tooltip("The space between items")]
        [SerializeField]
        [FormerlySerializedAs("contentSpacing")]
        private float _ContentSpacing;

        [Tooltip("The size of all items for which the size is not specified in CollectItemSizes()")]
        [SerializeField]
        private float _DefaultItemSize = 60f;

        [Tooltip("You'll probably need this if the scroll view is a child of another scroll view. If enabled, the first parent that implements all of IInitializePotentialDragHandler, IBeginDragHandler, IDragHandler and IEndDragHandler, as well as the first IScrollHandler found in parents (but it should be on the same game object as other handlers, IF they're found),  will receive these events when they occur on this scroll view. This works both with Unity's ScrollRect and OSA")]
        [SerializeField]
        private bool _ForwardDragToParents;

        [Tooltip("It forwards the drag/scroll in the same direction to the parent when the current scrolled position is at boundary, thus allowing scrolling through nested Scroll Views that have the same scroll direction. \nForwardDragToParents also needs to be enabled for this to work.")]
        [SerializeField]
        private bool _ForwardDragSameDirectionAtBoundary;

        [Tooltip("Allows you to click and drag the content directly (enabled by default). The property ForwardDragToParents is not affected by this")]
        [SerializeField]
        private bool _DragEnabled = true;

        [Tooltip("Allows you to scroll by mouse wheel or other similar input devices (enabled by default). The property ForwardDragToParents is not affected by this")]
        [SerializeField]
        private bool _ScrollEnabled = true;

        [Tooltip("If enabled, will use Time.unscaledTime instead of Time.time, which means the animations, inertia etc. won't be affected by the Time.timeScale")]
        [SerializeField]
        private bool _UseUnscaledTime = true;

        [Tooltip("The item size in the direction perpendicular to scrolling direction. Width for vertical ScrollViews, and vice-versa.\n-1 = items won't have their widths (heights for horizontal ScrollViews) changed at all - you'll be responsible for them\n0 = fill to available space, taking ContentPadding into account\n>0 = fixed size; in this case, it's better to also set transversal padding to -1 so the item will be centered\n")]
        [SerializeField]
        private float _ItemTransversalSize;

        [SerializeField]
        [FormerlySerializedAs("effects")]
        private Effects _Effects = new Effects();

        [SerializeField]
        private NavigationParams _Navigation = new NavigationParams();

        [SerializeField]
        private AnimationParams _Animation = new AnimationParams();

        [SerializeField]
        [FormerlySerializedAs("optimization")]
        private Optimization _Optimization = new Optimization();

        private RectTransform _ScrollViewRT;
        private Snapper8 _Snapper;

        public RectTransform Content
        {
            // PORTED_RVA: 0x902b734
            get { return _Content; }
            // PORTED_RVA: 0x902b73c
            set { _Content = value; }
        }

        public RectTransform Viewport
        {
            // PORTED_RVA: 0x902b744
            get { return _Viewport; }
            // PORTED_RVA: 0x902b74c
            set { _Viewport = value; }
        }

        public OrientationEnum Orientation
        {
            // PORTED_RVA: 0x902b754
            get { return _Orientation; }
            // PORTED_RVA: 0x902b75c
            set { _Orientation = value; }
        }

        public Scrollbar Scrollbar
        {
            // PORTED_RVA: 0x902b764
            get { return _Scrollbar; }
            // PORTED_RVA: 0x902b76c
            set { _Scrollbar = value; }
        }

        public float ScrollSensivity
        {
            // PORTED_RVA: 0x902b774
            get { return _ScrollSensivity; }
            // PORTED_RVA: 0x902b77c
            set { _ScrollSensivity = value; }
        }

        public float ScrollSensivityOnXAxis
        {
            // PORTED_RVA: 0x902b784
            get { return _ScrollSensivityOnXAxis; }
            // PORTED_RVA: 0x902b78c
            set { _ScrollSensivityOnXAxis = value; }
        }

        public RectOffset ContentPadding
        {
            // PORTED_RVA: 0x902b794
            get { return _ContentPadding; }
            // PORTED_RVA: 0x902b79c
            set { _ContentPadding = value; }
        }

        public ContentGravity Gravity
        {
            // PORTED_RVA: 0x902b7a4
            get { return _Gravity; }
            // PORTED_RVA: 0x902b7ac
            set { _Gravity = value; }
        }

        public float ContentSpacing
        {
            // PORTED_RVA: 0x902b7b4
            get { return _ContentSpacing; }
            // PORTED_RVA: 0x902b7bc
            set { _ContentSpacing = value; }
        }

        public float DefaultItemSize
        {
            // PORTED_RVA: 0x902b7c4
            get { return _DefaultItemSize; }
            // PORTED_RVA: 0x902b7cc
            protected set { _DefaultItemSize = value; }
        }

        public bool ForwardDragToParents
        {
            // PORTED_RVA: 0x902b7d4
            get { return _ForwardDragToParents; }
            // PORTED_RVA: 0x902b7dc
            protected set { _ForwardDragToParents = value; }
        }

        public bool ForwardDragSameDirectionAtBoundary
        {
            // PORTED_RVA: 0x902b7e4
            get { return _ForwardDragSameDirectionAtBoundary; }
            // PORTED_RVA: 0x902b7ec
            protected set { _ForwardDragSameDirectionAtBoundary = value; }
        }

        public bool DragEnabled
        {
            // PORTED_RVA: 0x902b7f4
            get { return _DragEnabled; }
            // PORTED_RVA: 0x902b7fc
            set { _DragEnabled = value; }
        }

        public bool ScrollEnabled
        {
            // PORTED_RVA: 0x902b804
            get { return _ScrollEnabled; }
            // PORTED_RVA: 0x902b80c
            set { _ScrollEnabled = value; }
        }

        public bool UseUnscaledTime
        {
            // PORTED_RVA: 0x902b814
            get { return _UseUnscaledTime; }
            // PORTED_RVA: 0x902b81c
            set { _UseUnscaledTime = value; }
        }

        public float ItemTransversalSize
        {
            // PORTED_RVA: 0x902b824
            get { return _ItemTransversalSize; }
            // PORTED_RVA: 0x902b82c
            set { _ItemTransversalSize = value; }
        }

        public Effects effects
        {
            // PORTED_RVA: 0x902b834
            get { return _Effects; }
        }

        public NavigationParams Navigation
        {
            // PORTED_RVA: 0x902b83c
            get { return _Navigation; }
        }

        public AnimationParams Animation
        {
            // PORTED_RVA: 0x902b844
            get { return _Animation; }
        }

        public Optimization optimization
        {
            // PORTED_RVA: 0x902b84c
            get { return _Optimization; }
        }

        public bool IsHorizontal
        {
            // PORTED_RVA: 0x902858c
            get { return _Orientation == OrientationEnum.HORIZONTAL; }
        }

        public RectTransform ScrollViewRT
        {
            // PORTED_RVA: 0x902b854
            get { return _ScrollViewRT; }
        }

        public Snapper8 Snapper
        {
            // PORTED_RVA: 0x902b85c
            get { return _Snapper; }
        }

        // PORTED_RVA: 0x9029084
        public BaseParams()
        {
        }

        // PORTED_RVA: 0x902b9b0
        public void PrepareForInit(bool firstTime)
        {
            if (!Content)
                throw new OSAException("Content cannot be null");

            Content.MatchParentSize(true);
            if (firstTime)
                Canvas.ForceUpdateCanvases();
        }

        // PORTED_RVA: 0x90285b4
        public virtual void InitIfNeeded(IOSA iAdapter)
        {
            _ScrollViewRT = iAdapter.AsMonoBehaviour.transform as RectTransform;
            LayoutRebuilder.ForceRebuildLayoutImmediate(_ScrollViewRT);
            AssertValidWidthHeight(_ScrollViewRT);

            ScrollRect sr = _ScrollViewRT.GetComponent<ScrollRect>();
            if (sr && sr.enabled)
                throw new OSAException("The ScrollRect is not needed anymore starting with v4.0. Remove or disable it!");

            if (!Content)
                throw new OSAException("Content not set!");

            if (!Viewport)
            {
                Viewport = _ScrollViewRT;
                if (Content.parent != _ScrollViewRT)
                    throw new OSAException("Content's parent should be the ScrollView itself if there's no viewport specified!");
            }

            if (!_Snapper)
                _Snapper = _ScrollViewRT.GetComponent<Snapper8>();

            if (ForwardDragSameDirectionAtBoundary && !ForwardDragToParents)
                Debug.Log("OSA: ForwardDragSameDirectionAtBoundary is true, but ForwardDragToParents is false. This will have no effect");

            if ((ContentPadding.left == -1) != (ContentPadding.right == -1))
            {
                Debug.Log("OSA: ContentPadding.right and .left should either be both zero or positive or both -1. Setting both to 0...");
                ContentPadding.right = 0;
                ContentPadding.left = 0;
            }

            if ((ContentPadding.top == -1) != (ContentPadding.bottom == -1))
            {
                Debug.Log("OSA: ContentPadding.top and .bottom should either be both zero or positive or both -1. Setting both to 0...");
                ContentPadding.bottom = 0;
                ContentPadding.top = 0;
            }

            effects.InitIfNeeded();

            if (effects.LoopItems)
            {
                int spacingInt = (int)ContentSpacing;
                bool changed = false;
                if (IsHorizontal)
                {
                    if (ContentPadding.left != spacingInt)
                    {
                        ContentPadding.left = spacingInt;
                        changed = true;
                    }
                    if (ContentPadding.right != spacingInt)
                    {
                        ContentPadding.right = spacingInt;
                        changed = true;
                    }
                }
                else
                {
                    if (ContentPadding.top != spacingInt)
                    {
                        ContentPadding.top = spacingInt;
                        changed = true;
                    }
                    if (ContentPadding.bottom != spacingInt)
                    {
                        ContentPadding.bottom = spacingInt;
                        changed = true;
                    }
                }

                if (changed)
                    Debug.Log("OSA: setting conteng padding to be the same as content spacing (" + ContentSpacing.ToString("#############.##") + "), because looping is enabled");
            }

            Navigation.InitIfNeeded();
            UpdateContentPivotFromGravityType();
        }

        // PORTED_RVA: 0x902be90
        public void UpdateContentPivotFromGravityType()
        {
            if (Gravity == ContentGravity.FROM_PIVOT)
                return;

            Vector2 pivot = Content.pivot;
            float v = Gravity <= ContentGravity.CENTER ? 1f / (int)Gravity : 0f;
            if (IsHorizontal)
            {
                pivot.x = 1f - v;
                pivot.y = 0.5f;
            }
            else
            {
                pivot.x = 0.5f;
                pivot.y = v;
            }
            Content.pivot = pivot;
        }

        // PORTED_RVA: 0x902bf14
        public void ApplyScrollSensitivityTo(ref Vector2 vec)
        {
            vec.x *= ScrollSensivityOnXAxis;
            vec.y *= ScrollSensivity;
        }

        // PORTED_RVA: 0x9028e40
        public void AssertValidWidthHeight(RectTransform rt)
        {
            Rect rect = rt.rect;
            string invalidSizeName = null;
            float invalidSize = 0f;
            if (rect.width < 1f)
            {
                invalidSizeName = "width";
                invalidSize = rect.width;
            }
            else if (rect.height < 1f)
            {
                invalidSizeName = "height";
                invalidSize = rect.height;
            }

            if (invalidSizeName != null)
            {
                throw new OSAException(
                    "OSA: '" + rt.name + "' reports a zero or negative " + invalidSizeName + "(" + invalidSize +
                    "). \nThis can happen if you don't have a Canvas component in the OSA's parents or if you accidentally set an invalid size in editor. \nIf '" +
                    rt.name + "' is instantiated at runtime, make sure you use the version of Object.Instantiate(..) that also takes the parent so it can be directly instantiated in it. The parent should be a Canvas or a descendant of a Canvas");
            }
        }
    }
}
