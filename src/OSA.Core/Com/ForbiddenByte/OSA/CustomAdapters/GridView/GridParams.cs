// PORTED_CLASS: Com.ForbiddenByte.OSA.CustomAdapters.GridView.GridParams
using System;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Com.ForbiddenByte.OSA.Core;

namespace Com.ForbiddenByte.OSA.CustomAdapters.GridView
{
    [Serializable]
    public class GridParams : BaseParams
    {
        [Serializable]
        public class GridConfig
        {
            [SerializeField]
            [FormerlySerializedAs("numCellsPerGroup")]
            [Tooltip("The max. number of cells in a row group (for vertical ScrollView) or column group (for horizontal ScrollView).\nSet to -1 to fill with cells when there's space - note that it only works when cell's flexibleWidth is not used (flexibleHeight for horizontal scroll views).\n\nSet further to negative values to force more items than the space allows. For example, -2 sets 2x more items than the space allows. This may be useful for advanced scenarios where you use a custom LayoutGroup for the cell group")]
            private int _MaxCellsPerGroup = -1;

            [SerializeField]
            [FormerlySerializedAs("_UseDefaulfItemSizeForCellGroupSize")]
            [Tooltip("If true, the DefaultItemSize property will be used for the height of a row, if using a vertical scroll view (the width of a column, otherwise). Leave to false to automatically infer based on the cellPrefab's LayoutElement's values")]
            private bool _UseDefaultItemSizeForCellGroupSize;

            [SerializeField]
            [FormerlySerializedAs("cellPrefab")]
            private RectTransform _CellPrefab;

            [Tooltip("The alignment of cells inside their parent LayoutGroup (Vertical or Horizontal, depending on ScrollView's orientation)")]
            [SerializeField]
            [FormerlySerializedAs("alignmentOfCellsInGroup")]
            private TextAnchor _AlignmentOfCellsInGroup;

            [Tooltip("The spacing between the cells of a group. Leave it to -1 to use the same value as contentSpacing (i.e. the spacing between the groups), so vertical and horizontal spacing will be the same")]
            [SerializeField]
            [FormerlySerializedAs("spacingInGroup")]
            private float _SpacingInGroup = -1f;

            [SerializeField]
            [FormerlySerializedAs("groupPadding")]
            private RectOffset _GroupPadding = new RectOffset();

            [SerializeField]
            [FormerlySerializedAs("cellWidthForceExpandInGroup")]
            private bool _CellWidthForceExpandInGroup;

            [SerializeField]
            [FormerlySerializedAs("cellHeightForceExpandInGroup")]
            private bool _CellHeightForceExpandInGroup;

            [SerializeField]
            [Tooltip("By default, cells' LayoutElement has the same values as the prefab's LayoutElement, but with this property set to true,cells' LayoutElement will have its values automatically adjusted so that the cells will have the same aspect ratio as the prefab's RectTransform. \nThe affected values are preferredWidth and flexibleHeight (or preferredHeight and flexibleWidth=true for horizontal ScrollViews), and others are set to default.\nIt only makes sense when using a fixed MaxCellsPerGroup, because otherwise the cells' LayoutElement will have the same values as the prefab's LayoutElement, thus having a constant size, and so, an already-known aspect ratio")]
            private bool _PreserveCellAspectRatio;

            public int MaxCellsPerGroup
            {
                // PORTED_RVA: 0x902b040
                get { return _MaxCellsPerGroup; }
                // PORTED_RVA: 0x902b048
                set { _MaxCellsPerGroup = value; }
            }

            public bool UseDefaultItemSizeForCellGroupSize
            {
                // PORTED_RVA: 0x902b050
                get { return _UseDefaultItemSizeForCellGroupSize; }
                // PORTED_RVA: 0x902b058
                protected set { _UseDefaultItemSizeForCellGroupSize = value; }
            }

            [Obsolete("Use CellPrefab instead", true)]
            public RectTransform cellPrefab
            {
                // PORTED_RVA: 0x902b060
                get { return CellPrefab; }
                // PORTED_RVA: 0x902b068
                set { CellPrefab = value; }
            }

            public RectTransform CellPrefab
            {
                // PORTED_RVA: 0x902b070
                get { return _CellPrefab; }
                // PORTED_RVA: 0x902b078
                set { _CellPrefab = value; }
            }

            [Obsolete("Use AlignmentOfCellsInGroup instead", true)]
            public TextAnchor alignmentOfCellsInGroup
            {
                // PORTED_RVA: 0x902b080
                get { return AlignmentOfCellsInGroup; }
                // PORTED_RVA: 0x902b088
                set { AlignmentOfCellsInGroup = value; }
            }

            public TextAnchor AlignmentOfCellsInGroup
            {
                // PORTED_RVA: 0x902b090
                get { return _AlignmentOfCellsInGroup; }
                // PORTED_RVA: 0x902b098
                set { _AlignmentOfCellsInGroup = value; }
            }

            [Obsolete("Use SpacingInGroup instead", true)]
            public float spacingInGroup
            {
                // PORTED_RVA: 0x902b0a0
                get { return SpacingInGroup; }
                // PORTED_RVA: 0x902b0a8
                set { SpacingInGroup = value; }
            }

            public float SpacingInGroup
            {
                // PORTED_RVA: 0x902b0b0
                get { return _SpacingInGroup; }
                // PORTED_RVA: 0x902b0b8
                set { _SpacingInGroup = value; }
            }

            [Obsolete("Use GroupPadding instead", true)]
            public RectOffset groupPadding
            {
                // PORTED_RVA: 0x902b0c0
                get { return GroupPadding; }
                // PORTED_RVA: 0x902b0c8
                set { GroupPadding = value; }
            }

            public RectOffset GroupPadding
            {
                // PORTED_RVA: 0x902b0d0
                get { return _GroupPadding; }
                // PORTED_RVA: 0x902b0d8
                set { _GroupPadding = value; }
            }

            [Obsolete("Use CellWidthForceExpandInGroup instead", true)]
            public bool cellWidthForceExpandInGroup
            {
                // PORTED_RVA: 0x902b0e0
                get { return CellWidthForceExpandInGroup; }
                // PORTED_RVA: 0x902b0e8
                set { CellWidthForceExpandInGroup = value; }
            }

            public bool CellWidthForceExpandInGroup
            {
                // PORTED_RVA: 0x902b0f0
                get { return _CellWidthForceExpandInGroup; }
                // PORTED_RVA: 0x902b0f8
                set { _CellWidthForceExpandInGroup = value; }
            }

            [Obsolete("Use CellHeightForceExpandInGroup instead", true)]
            public bool cellHeightForceExpandInGroup
            {
                // PORTED_RVA: 0x902b100
                get { return CellHeightForceExpandInGroup; }
                // PORTED_RVA: 0x902b108
                set { CellHeightForceExpandInGroup = value; }
            }

            public bool CellHeightForceExpandInGroup
            {
                // PORTED_RVA: 0x902b110
                get { return _CellHeightForceExpandInGroup; }
                // PORTED_RVA: 0x902b118
                set { _CellHeightForceExpandInGroup = value; }
            }

            public bool PreserveCellAspectRatio
            {
                // PORTED_RVA: 0x902b120
                get { return _PreserveCellAspectRatio; }
                // PORTED_RVA: 0x902b128
                set { _PreserveCellAspectRatio = value; }
            }

            // PORTED_RVA: 0x902afc4
            public GridConfig()
            {
            }
        }

        [SerializeField]
        [FormerlySerializedAs("grid")]
        private GridConfig _Grid = new GridConfig();
        private LayoutGroup _TheOnlyGroupPrefab;
        private HorizontalOrVerticalLayoutGroup _TheOnlyGroupPrefabAsHorizontalOrVertical;
        private int _CurrentUsedNumCellsPerGroup;
        private LayoutElement _CellPrefabLayoutElement;
        private float _CellTransversalSizeIfConstant;

        [Obsolete("Use Grid instead", true)]
        public GridConfig grid
        {
            // PORTED_RVA: 0x9029648
            get { return Grid; }
            // PORTED_RVA: 0x9029650
            set { Grid = value; }
        }

        public GridConfig Grid
        {
            // PORTED_RVA: 0x9029658
            get { return _Grid; }
            // PORTED_RVA: 0x9029660
            set { _Grid = value; }
        }

        public int CurrentUsedNumCellsPerGroup
        {
            // PORTED_RVA: 0x9029668
            get { return _CurrentUsedNumCellsPerGroup; }
        }

        public LayoutElement CellPrefabLayoutElement
        {
            // PORTED_RVA: 0x9029670
            get { return _CellPrefabLayoutElement; }
        }

        // PORTED_RVA: 0x9029678
        public override void InitIfNeeded(IOSA iAdapter)
        {
            base.InitIfNeeded(iAdapter);

            if (!Grid.CellPrefab)
                throw new OSAException(typeof(GridParams).Name + ": the prefab was not set. Please set it through inspector or in code");

            _CellPrefabLayoutElement = Grid.CellPrefab.GetComponent<LayoutElement>();
            if (!_CellPrefabLayoutElement)
                throw new OSAException(typeof(GridParams).Name + ": no LayoutElement found on the cellPrefab: you should add one to configure how the cell's parent LayoutGroup should position/size it");

            AssertValidWidthHeight(Grid.CellPrefab);

            if (Grid.SpacingInGroup == -1f)
                Grid.SpacingInGroup = ContentSpacing;

            if (Grid.MaxCellsPerGroup == 0)
                Grid.MaxCellsPerGroup = -1;

            _CellTransversalSizeIfConstant = -1f;
            if (Grid.PreserveCellAspectRatio)
            {
                if (Grid.UseDefaultItemSizeForCellGroupSize)
                    throw new OSAException(typeof(GridParams).Name + ".PreserveCellAspectRatio only works if UseDefaultItemSizeForCellGroupSize is false");

                if (Grid.MaxCellsPerGroup <= 0)
                    throw new OSAException(typeof(GridParams).Name + ".PreserveCellAspectRatio only works if MaxCellsPerGroup is set to a strictly positive value (otherwise the aspect ratio is already constant)");

                if (AnyWidthPropertiesEnabledFor(_CellPrefabLayoutElement) || AnyHeightPropertiesEnabledFor(_CellPrefabLayoutElement))
                    Debug.Log("OSA: " + typeof(GridParams).Name + ".cellPrefab.LayoutElement: found non-default values. They'll be ignored/overridden because Grid.PreserveCellAspectRatio is true. To remove this warning, disable all values in the prefab's LayoutElement");

                if (Grid.CellHeightForceExpandInGroup || Grid.CellWidthForceExpandInGroup)
                    Debug.Log("OSA: " + typeof(GridParams).Name + ": CellHeightForceExpandInGroup and CellWidthForceExpandInGroup aren't needed when PreserveCellAspectRatio is true. To remove this warning, set them to false");

                _CurrentUsedNumCellsPerGroup = CalculateCurrentNumCellsPerGroup();
                var cellSize = Grid.CellPrefab.rect.size;
                float aspectRatio = cellSize.x / cellSize.y;
                float totalSpacing = (_CurrentUsedNumCellsPerGroup - 1) * Grid.SpacingInGroup;
                float availableSize;
                int groupPaddingLongitudinal;
                if (IsHorizontal)
                {
                    aspectRatio = 1f / aspectRatio;
                    availableSize = Viewport.rect.height - ContentPadding.vertical - totalSpacing - Grid.GroupPadding.vertical;
                    groupPaddingLongitudinal = Grid.GroupPadding.horizontal;
                }
                else
                {
                    availableSize = Viewport.rect.width - ContentPadding.horizontal - totalSpacing - Grid.GroupPadding.horizontal;
                    groupPaddingLongitudinal = Grid.GroupPadding.vertical;
                }

                _CellTransversalSizeIfConstant = availableSize / _CurrentUsedNumCellsPerGroup;
                DefaultItemSize = _CellTransversalSizeIfConstant / aspectRatio + groupPaddingLongitudinal;
            }
            else
            {
                if (!Grid.UseDefaultItemSizeForCellGroupSize)
                {
                    if (IsHorizontal)
                    {
                        DefaultItemSize = _CellPrefabLayoutElement.preferredWidth;
                        if (DefaultItemSize < 0f)
                        {
                            DefaultItemSize = _CellPrefabLayoutElement.minWidth;
                            if (DefaultItemSize < 0f)
                            {
                                if (_CellPrefabLayoutElement.flexibleWidth == -1f)
                                    throw new OSAException(typeof(GridParams).Name + ".cellPrefab.LayoutElement: Could not determine the cell group's width(UseDefaulfItemSizeForCellGroupSize=false). Please specify at least preferredWidth, minWidth or flexibleWidth(case in which the current width of the cell will be used as the group's width)");

                                DefaultItemSize = Grid.CellPrefab.rect.width;
                            }
                        }

                        DefaultItemSize += Grid.GroupPadding.horizontal;
                    }
                    else
                    {
                        DefaultItemSize = _CellPrefabLayoutElement.preferredHeight;
                        if (DefaultItemSize < 0f)
                        {
                            DefaultItemSize = _CellPrefabLayoutElement.minHeight;
                            if (DefaultItemSize < 0f)
                            {
                                if (_CellPrefabLayoutElement.flexibleHeight == -1f)
                                    throw new OSAException(typeof(GridParams).Name + ".cellPrefab.LayoutElement: Could not determine the cell group's height(UseDefaulfItemSizeForCellGroupSize=false). Please specify at least preferredHeight, minHeight or flexibleHeight(case in which the current height of the cell will be used as the group's height)");

                                DefaultItemSize = Grid.CellPrefab.rect.height;
                            }
                        }

                        DefaultItemSize += Grid.GroupPadding.vertical;
                    }
                }

                _CurrentUsedNumCellsPerGroup = CalculateCurrentNumCellsPerGroup();
            }

            CreateOrReinitCellGroupPrefab();

            if (Navigation.MaxSearchDepthForViewsHolder < 2)
                Navigation.MaxSearchDepthForViewsHolder = 2;
        }

        // PORTED_RVA: 0x902a264
        public virtual int CalculateCurrentNumCellsPerGroup()
        {
            if (Grid.MaxCellsPerGroup > 0)
            {
                if (!Grid.PreserveCellAspectRatio)
                {
                    if (IsHorizontal)
                    {
                        if (!AnyHeightPropertiesEnabledFor(_CellPrefabLayoutElement) && !Grid.CellHeightForceExpandInGroup)
                            Debug.Log("OSA: " + typeof(GridParams).Name + ".cellPrefab.LayoutElement: Using a fixed number of rows (Grid.MaxCellsPerGroup is " + Grid.MaxCellsPerGroup + "), but none of the prefab's minHeight/preferredHeight/flexibleHeight is set, nor cellHeightForceExpandInGroup is true. The cells will have 0 height initially. This is rarely the intended behavior");
                    }
                    else
                    {
                        if (!AnyWidthPropertiesEnabledFor(_CellPrefabLayoutElement) && !Grid.CellWidthForceExpandInGroup)
                            Debug.Log("OSA: " + typeof(GridParams).Name + ".cellPrefab.LayoutElement: Using a fixed number of columns (Grid.MaxCellsPerGroup is " + Grid.MaxCellsPerGroup + "), but none of the prefab's minWidth/preferredWidth/flexibleWidth is set, nor cellWidthForceExpandInGroup is true. The cells will have 0 width initially. This is rarely the intended behavior");
                    }
                }

                return Grid.MaxCellsPerGroup;
            }

            int minMaxCellsPerGroup = -OSAConst.MAX_CELLS_PER_GROUP_FACTOR_WHEN_INFERRING;
            if (Grid.MaxCellsPerGroup < minMaxCellsPerGroup)
            {
                Debug.Log("OSA: " + typeof(GridParams).Name + ".Grid.MaxCellsPerGroup: can't be less than " + minMaxCellsPerGroup + ". Clamping it! Because you're multiplying the already 'recommended' number of cells, velues beyond that could lead to significant framedrops. If you really know you need this, increase the value in OSAConst.MAX_CELLS_PER_GROUP_FACTOR_WHEN_INFERRING");
                Grid.MaxCellsPerGroup = minMaxCellsPerGroup;
            }

            var scrollViewSize = ScrollViewRT.rect.size;
            float cellTransvSize, availTransvSize;
            if (IsHorizontal)
            {
                cellTransvSize = _CellPrefabLayoutElement.preferredHeight;
                if (cellTransvSize <= 0f)
                {
                    cellTransvSize = _CellPrefabLayoutElement.minHeight;
                    if (cellTransvSize <= 0f)
                        throw new OSAException(typeof(GridParams).Name + ".cellPrefab.LayoutElement: Please specify at least preferredHeight or minHeight when using a variable number of cells per group (Grid.MaxCellsPerGroup is " + Grid.MaxCellsPerGroup + ")");
                }

                availTransvSize = scrollViewSize.y - Grid.GroupPadding.vertical - ContentPadding.vertical;
            }
            else
            {
                cellTransvSize = _CellPrefabLayoutElement.preferredWidth;
                if (cellTransvSize <= 0f)
                {
                    cellTransvSize = _CellPrefabLayoutElement.minWidth;
                    if (cellTransvSize <= 0f)
                        throw new OSAException(typeof(GridParams).Name + ".cellPrefab.LayoutElement: Please specify at least preferredWidth or minWidth when using a variable number of cells per group (Grid.MaxCellsPerGroup is " + Grid.MaxCellsPerGroup + ")");
                }

                availTransvSize = scrollViewSize.x - Grid.GroupPadding.horizontal - ContentPadding.horizontal;
            }

            int numCellsPerGroupToUse = Math.Max(1, Mathf.FloorToInt((availTransvSize + Grid.SpacingInGroup) / (cellTransvSize + Grid.SpacingInGroup)));
            return -numCellsPerGroupToUse * Grid.MaxCellsPerGroup;
        }

        // PORTED_RVA: 0x902aaa4
        public virtual LayoutGroup GetGroupPrefab(int forGroupAtThisIndex)
        {
            if (_TheOnlyGroupPrefab == null)
                throw new OSAException("GridParams.InitIfNeeded() was not called by OSA. Did you forget to call base.Start() in <YourAdapter>.Start()?");

            return _TheOnlyGroupPrefab;
        }

        // PORTED_RVA: 0x902ab54
        public virtual int GetGroupIndex(int cellIndex)
        {
            return cellIndex / _CurrentUsedNumCellsPerGroup;
        }

        // PORTED_RVA: 0x902ab60
        public virtual int GetNumberOfRequiredGroups(int numberOfCells)
        {
            return numberOfCells == 0 ? 0 : GetGroupIndex(numberOfCells - 1) + 1;
        }

        // PORTED_RVA: 0x902ab8c
        public float GetCellTransversalSizeIfKnown()
        {
            return _CellTransversalSizeIfConstant;
        }

        // PORTED_RVA: 0x902ab94
        public bool ConfigureCellViewsHolderAspectRatio(CellViewsHolder cellVH)
        {
            if (Grid.PreserveCellAspectRatio)
            {
                if (IsHorizontal)
                {
                    cellVH.rootLayoutElement.preferredWidth = -1f;
                    cellVH.rootLayoutElement.preferredHeight = _CellTransversalSizeIfConstant;
                    cellVH.rootLayoutElement.flexibleWidth = 1f;
                    cellVH.rootLayoutElement.flexibleHeight = -1f;
                }
                else
                {
                    cellVH.rootLayoutElement.flexibleHeight = -1f;
                    cellVH.rootLayoutElement.preferredWidth = _CellTransversalSizeIfConstant;
                    cellVH.rootLayoutElement.flexibleHeight = 1f;
                    cellVH.rootLayoutElement.flexibleWidth = -1f;
                }

                return true;
            }

            return false;
        }

        // PORTED_RVA: 0x902a03c
        protected void CreateOrReinitCellGroupPrefab()
        {
            if (!_TheOnlyGroupPrefab)
            {
                var go = CreateCellGroupPrefabGameObject();
                if (!(go.transform is RectTransform))
                    Debug.LogException(new OSAException("Don't call OSA.Init() outside MonoBehaviour.Start()!"));

                go.SetActive(false);
                go.transform.SetParent(ScrollViewRT, false);

                _TheOnlyGroupPrefab = AddLayoutGroupToCellGroupPrefab(go);
                _TheOnlyGroupPrefabAsHorizontalOrVertical = _TheOnlyGroupPrefab as HorizontalOrVerticalLayoutGroup;
            }

            InitOrReinitCellGroupPrefabLayoutGroup(_TheOnlyGroupPrefab);
        }

        // PORTED_RVA: 0x902aca4
        protected virtual GameObject CreateCellGroupPrefabGameObject()
        {
            return new GameObject(ScrollViewRT.name + "_CellGroupPrefab", typeof(RectTransform));
        }

        // PORTED_RVA: 0x902adf4
        protected virtual LayoutGroup AddLayoutGroupToCellGroupPrefab(GameObject cellGroupGameObject)
        {
            if (IsHorizontal)
                return cellGroupGameObject.AddComponent<VerticalLayoutGroup>();
            else
                return cellGroupGameObject.AddComponent<HorizontalLayoutGroup>();
        }

        // PORTED_RVA: 0x902ae70
        protected virtual void InitOrReinitCellGroupPrefabLayoutGroup(LayoutGroup cellGroupGameObject)
        {
            if (_TheOnlyGroupPrefabAsHorizontalOrVertical)
            {
                _TheOnlyGroupPrefabAsHorizontalOrVertical.spacing = Grid.SpacingInGroup;
                _TheOnlyGroupPrefabAsHorizontalOrVertical.childForceExpandWidth = Grid.CellWidthForceExpandInGroup;
                _TheOnlyGroupPrefabAsHorizontalOrVertical.childForceExpandHeight = Grid.CellHeightForceExpandInGroup;
            }

            _TheOnlyGroupPrefab.childAlignment = Grid.AlignmentOfCellsInGroup;
            _TheOnlyGroupPrefab.padding = Grid.GroupPadding;
        }

        // PORTED_RVA: 0x9029f34
        private bool AnyWidthPropertiesEnabledFor(LayoutElement el)
        {
            return el.preferredHeight != -1f || el.minHeight != -1f || el.flexibleHeight != -1f;
        }

        // PORTED_RVA: 0x9029fb8
        private bool AnyHeightPropertiesEnabledFor(LayoutElement el)
        {
            return el.preferredWidth != -1f || el.minWidth != -1f || el.flexibleWidth != -1f;
        }

        // PORTED_RVA: 0x902af60
        public GridParams()
        {
        }
    }
}
