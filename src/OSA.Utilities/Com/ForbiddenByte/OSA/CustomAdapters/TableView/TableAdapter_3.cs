// PORTED_CLASS: Com.ForbiddenByte.OSA.CustomAdapters.TableView.TableAdapter`3
using System;
using System.Collections.Generic;
using Com.ForbiddenByte.OSA.Core;
using Com.ForbiddenByte.OSA.CustomAdapters.TableView.Input;
using Com.ForbiddenByte.OSA.CustomAdapters.TableView.Tuple;
using frame8.Logic.Misc.Other.Extensions;
using frame8.Logic.Misc.Visual.UI;
using frame8.Logic.Misc.Visual.UI.MonoBehaviours;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Com.ForbiddenByte.OSA.CustomAdapters.TableView
{
    public abstract class TableAdapter<TParams, TTupleViewsHolder, THeaderTupleViewsHolder>
        : OSA<TParams, TTupleViewsHolder>,
          ITupleAdapterSizeHandler,
          ITableAdapter,
          IOSA,
          IScrollRectProxy,
          IInitializePotentialDragHandler,
          IEventSystemHandler,
          IBeginDragHandler,
          IDragHandler,
          IEndDragHandler,
          IScrollHandler
        where TParams : TableParams
        where TTupleViewsHolder : TupleViewsHolder, new()
        where THeaderTupleViewsHolder : TupleViewsHolder, new()
    {
        protected bool _ShowDebugLogs;
        protected THeaderTupleViewsHolder _Header;
        private ITuple _ColumnsAsTuple;
        private TupleViewsHolder _TupleVHActivelyMoving;
        private ScrollbarFixer8 _ScrollbarFixerColumns;
        private ScrollbarFixer8 _ScrollbarFixerTuples;
        private TableViewFloatingDropdownController _SharedFloatingDropdownControllerInstance;
        private TableViewTextInputController _SharedTextInputControllerInstance;
        private float _LastTimeCheckedForResizingAvailabilityViaDraggers;
        private int _ManualSyncPositionsActionsPending;
        private HashSet<RectTransform> _TupleValuePrefabsResizedToFitHeader = new HashSet<RectTransform>();

        public ITableColumns Columns { get; protected set; }
        public ITupleProvider Tuples { get; protected set; }
        public ITableViewOptionsPanel Options { get; protected set; }

        TableParams ITableAdapter.TableParameters
        {
            // PORTED_RVA: 0x7ba5870
            get => _Params;
        }

        // PORTED_RVA: 0x7ba5878
        public sealed override void InsertItems(int index, int itemsCount, bool contentPanelEndEdgeStationary = false, bool keepVelocity = false)
        {
            throw new OSAException("Not available for TableAdapter. Use ResetTable(ITableColumns, ITupleProvider) instead.");
        }

        // PORTED_RVA: 0x7ba58c0
        public sealed override void RemoveItems(int index, int itemsCount, bool contentPanelEndEdgeStationary = false, bool keepVelocity = false)
        {
            throw new OSAException("Not available for TableAdapter. Use ResetTable(ITableColumns, ITupleProvider) instead.");
        }

        // PORTED_RVA: 0x7ba5908
        public void ResetTable(ITableColumns columns, ITupleProvider tuples)
        {
            Columns = columns;
            Tuples = tuples;
            if (!IsInitialized)
                Init();

            ResetTableWithCurrentData();
        }

        // PORTED_RVA: 0x7ba5970
        public void ResetTableWithCurrentData()
        {
            if (!IsInitialized)
                Init();

            Options = FindOptionsPanel();
            _ColumnsAsTuple = Columns.GetColumnsAsTuple();
            _Header.Adapter.ResetWithTuple(_ColumnsAsTuple, Columns);

            ResetItems(Tuples.Count, false, false);
            _Header.Adapter.SetNormalizedPosition(0d);
        }

        // PORTED_RVA: 0x7ba5c10
        public virtual void RefreshRange(int firstIndex, int count)
        {
            int endExcl = firstIndex + count;
            string firstAffected = "(none)";
            string firstNotAffected = "(none)";
            int affectedCount = 0;

            for (int i = 0; i < VisibleItemsCount; i++)
            {
                var vh = GetItemViewsHolder(i);
                if (vh.ItemIndex >= firstIndex && vh.ItemIndex < endExcl)
                {
                    if (_ShowDebugLogs)
                    {
                        if (affectedCount == 0)
                            firstAffected = vh.ItemIndex + "(vh #" + i + ")";
                        affectedCount++;
                    }
                    UpdateViewsHolder(vh);
                }
                else if (_ShowDebugLogs)
                {
                    firstNotAffected = vh.ItemIndex + "(vh #" + i + ")";
                }
            }

            if (_ShowDebugLogs)
            {
                Debug.Log("Refreshing range [" + firstIndex + ", " + endExcl + "), totalling " + (endExcl - firstIndex) + " items:\nVisible VHs found: firstAffected " + firstAffected + ", firstNotAffected " + firstNotAffected + ", totaling " + affectedCount + " VHs");
            }

            if (Tuples.ColumnSortingSupported)
                InvalidateAnyColumnSorting();
        }

        // PORTED_RVA: 0x7ba617c
        public virtual void SetColumnSorting(int columnIndex, TableValueSortType type)
        {
            Columns.GetColumnState(columnIndex).CurrentSortingType = type;
            OnSortingTypeChangedForColumn(columnIndex, type);
        }

        // PORTED_RVA: 0x7ba62cc
        public virtual void SetColumnIsReadonly(int columnIndex, bool isReadonly)
        {
            Columns.GetColumnState(columnIndex).CurrentlyReadOnly = isReadonly;
            for (int i = 0; i < VisibleItemsCount; i++)
                GetItemViewsHolder(i).Adapter.ForceUpdateValueViewsHolderIfVisible(columnIndex);

            OnIsReadonlyChangedForColumn(columnIndex, isReadonly);
        }

        // PORTED_RVA: 0x7ba64e4
        public override void StopMovement()
        {
            base.StopMovement();
            StopMovementOfAllVisibleTupleVHs();
        }

        // PORTED_RVA: 0x7ba6528
        protected override void Awake()
        {
            int headerTotalSize = (int)(_Params.Table.ColumnsTupleSize + _Params.Table.ColumnsTupleSpacing + 0.5f);
            if (IsHorizontal)
                _Params.ContentPadding.left = headerTotalSize;
            else
                _Params.ContentPadding.top = headerTotalSize;

            _Header = CreateHeaderViewsHolder();

            if (_Params.Table.ColumnsScrollbar)
            {
                _Header.Adapter.TupleParameters.Scrollbar = _Params.Table.ColumnsScrollbar;
                _ScrollbarFixerColumns = OSAUtil.ConfigureDinamicallyCreatedScrollbar(_Params.Table.ColumnsScrollbar, _Header.Adapter, _Header.Adapter.TupleParameters.Viewport, false);
            }

            if (_Params.Scrollbar)
                _ScrollbarFixerTuples = _Params.Scrollbar.GetComponent<ScrollbarFixer8>();

            base.Awake();
        }

        // PORTED_RVA: 0x7ba681c
        protected override void Update()
        {
            base.Update();
            if (!IsInitialized)
                return;

            if (Time - _LastTimeCheckedForResizingAvailabilityViaDraggers > 0.5f)
                CheckResizingAvailableViaDragger();

            if (_ManualSyncPositionsActionsPending > 0)
                SyncPositionsIfNeeded(true);
        }

        // PORTED_RVA: 0x7ba68c0
        public override void ChangeItemsCount(ItemCountChangeMode changeMode, int itemsCount, int indexIfInsertingOrRemoving = -1, bool contentPanelEndEdgeStationary = false, bool keepVelocity = false)
        {
            if (changeMode != ItemCountChangeMode.REMOVE)
                InvalidateAnyColumnSorting();

            InvalidateOptionsPanelState();
            base.ChangeItemsCount(changeMode, itemsCount, indexIfInsertingOrRemoving, contentPanelEndEdgeStationary, keepVelocity);
        }

        // PORTED_RVA: 0x7ba6944
        protected override TTupleViewsHolder CreateViewsHolder(int itemIndex)
        {
            var vh = new TTupleViewsHolder();
            InitTupleViewsHolder(vh, _Params.Table.TuplePrefab, _Params.Content, itemIndex);
            InitValueTupleViewsHolder(vh);
            return vh;
        }

        // PORTED_RVA: 0x7ba69d8
        protected virtual THeaderTupleViewsHolder CreateHeaderViewsHolder()
        {
            var vh = new THeaderTupleViewsHolder();
            InitTupleViewsHolder(vh, _Params.Table.ColumnsTuplePrefab, _Params.Viewport, -1);
            InitHeaderTupleViewsHolder(vh);
            return vh;
        }

        // PORTED_RVA: 0x7ba6a60
        protected override void UpdateViewsHolder(TTupleViewsHolder newOrRecycled)
        {
            var tuple = Tuples.GetTuple(newOrRecycled.ItemIndex);
            newOrRecycled.UpdateViews(tuple, Columns);
        }

        // PORTED_RVA: 0x7ba6b48
        protected virtual void InitTupleViewsHolder(TupleViewsHolder vh, RectTransform prefab, RectTransform parent, int itemIndex)
        {
            vh.Init(prefab, parent, itemIndex, true, true);
            vh.Adapter.TupleParameters.UseUnscaledTime = _Params.UseUnscaledTime;

            if (_Header != null)
            {
                var valuePrefab = vh.Adapter.TupleParameters.ItemPrefab;
                if (!_TupleValuePrefabsResizedToFitHeader.Contains(valuePrefab))
                {
                    int axis = 1 - _InternalState.hor0_vert1;
                    float headerValSize = _Header.Adapter.TupleParameters.ItemPrefab.rect.size[axis];
                    valuePrefab.SetSizeWithCurrentAnchors((RectTransform.Axis)axis, headerValSize);
                    _TupleValuePrefabsResizedToFitHeader.Add(valuePrefab);
                }
            }

            vh.Adapter.Init();
        }

        // PORTED_RVA: 0x7ba6ecc
        protected override void OnBeforeRecycleOrDisableViewsHolder(TTupleViewsHolder inRecycleBinOrVisible, int newItemIndex)
        {
            if (_TupleVHActivelyMoving == inRecycleBinOrVisible)
                TransferVelocityOfActivelyMovingTupleToHeader();

            inRecycleBinOrVisible.Adapter.OnWillBeRecycled(_Params.DefaultItemSize);
            inRecycleBinOrVisible.root.SetSizeWithCurrentAnchors((RectTransform.Axis)_InternalState.hor0_vert1, _Params.DefaultItemSize);

            base.OnBeforeRecycleOrDisableViewsHolder(inRecycleBinOrVisible, newItemIndex);
        }

        // PORTED_RVA: 0x7ba700c
        protected override void OnScrollPositionChanged(double normPos)
        {
            SyncPositionsIfNeeded(true);
            CheckResizingAvailableViaDragger();
            CloseInputControllers();
            base.OnScrollPositionChanged(normPos);
        }

        // PORTED_RVA: 0x7ba7084
        protected override void PostRebuildLayoutDueToScrollViewSizeChange()
        {
            base.PostRebuildLayoutDueToScrollViewSizeChange();
            CloseInputControllers();
            SyncPositionsIfNeeded(true);
            _ManualSyncPositionsActionsPending = 10;
        }

        // PORTED_RVA: 0x7ba70ec
        protected virtual void OnTupleValueClicked(TTupleViewsHolder tupleVH, TupleValueViewsHolder tupleValueVH)
        {
            int colIndex = tupleValueVH.ItemIndex;
            var colState = Columns.GetColumnState(colIndex);
            if (colState.CurrentlyReadOnly)
            {
                tupleValueVH.ProcessUnhandledClick();
                return;
            }

            if (Options != null && Options.IsClearing)
            {
                ClearValue(tupleVH.ItemIndex, colIndex);
                return;
            }

            string defaultEmpty = "";
            bool multiLine;
            switch (colState.Info.ValueType)
            {
                case TableValueType.STRING:
                    multiLine = true;
                    break;
                case TableValueType.INT:
                case TableValueType.LONG_INT:
                case TableValueType.FLOAT:
                case TableValueType.DOUBLE:
                    multiLine = false;
                    defaultEmpty = "0";
                    break;
                case TableValueType.ENUMERATION:
                {
                    var dropdown = GetOrInstantiateFloatingDropdown();
                    if (!dropdown)
                        return;

                    StopMovementOfAllVisibleTupleVHs();
                    StopMovement();
                    int invalidVal = int.MinValue;
                    dropdown.InitWithEnum(colState.Info.EnumValueType, false, null);
                    dropdown.ShowFloating(tupleValueVH.root, selectedValue =>
                    {
                        if ((int)selectedValue == invalidVal)
                            return;
                        OnTupleValueChangedFromInput(tupleVH, tupleValueVH, selectedValue);
                    }, invalidVal);
                    return;
                }
                case TableValueType.BOOL:
                {
                    if (Tuples.GetTuple(tupleVH.ItemIndex).GetValue(colIndex) == null)
                        OnTupleValueChangedFromInput(tupleVH, tupleValueVH, false);
                    return;
                }
                default:
                    tupleValueVH.ProcessUnhandledClick();
                    return;
            }

            var textInput = GetOrInstantiateTextInputController();
            if (!textInput)
                return;

            StopMovementOfAllVisibleTupleVHs();
            StopMovement();

            object curVal = Tuples.GetTuple(tupleVH.ItemIndex).GetValue(colIndex);
            var textComponent = tupleValueVH.TextComponent;
            string initialText = curVal == null ? defaultEmpty : textComponent.text;
            float prevAlpha = textComponent.SetAlpha(0f);
            bool prevRich = textComponent.supportRichText;
            textComponent.supportRichText = false;
            textInput.fontSize = textComponent.fontSize;
            textInput.ShowFloating(
                textComponent.RT,
                initialText,
                multiLine,
                text =>
                {
                    textComponent.SetAlpha(prevAlpha);
                    OnTupleValueChangedFromInput(tupleVH, tupleValueVH, text);
                },
                () =>
                {
                    textComponent.SetAlpha(prevAlpha);
                });
        }

        // PORTED_RVA: 0x7ba7b88
        protected virtual void OnTupleValueChangedFromInput(TTupleViewsHolder tupleVH, TupleValueViewsHolder tupleValueVH, object newValue)
        {
            int colIndex = tupleValueVH.ItemIndex;
            var colState = Columns.GetColumnState(colIndex);
            var tuple = Tuples.GetTuple(tupleVH.ItemIndex);

            switch (colState.Info.ValueType)
            {
                case TableValueType.RAW:
                    SetTupleValueAndResetColumnSortingIfNeeded(tuple, colIndex, newValue);
                    return;
                case TableValueType.STRING:
                    if (!(newValue is string))
                        return;
                    SetTupleValueAndResetColumnSortingIfNeeded(tuple, colIndex, newValue);
                    break;
                case TableValueType.INT:
                {
                    if (!(newValue is string s))
                        return;
                    int parsed;
                    if (int.TryParse(s, out parsed))
                        SetTupleValueAndResetColumnSortingIfNeeded(tuple, colIndex, parsed);
                    break;
                }
                case TableValueType.LONG_INT:
                {
                    if (!(newValue is string s))
                        return;
                    long parsed;
                    if (long.TryParse(s, out parsed))
                        SetTupleValueAndResetColumnSortingIfNeeded(tuple, colIndex, parsed);
                    break;
                }
                case TableValueType.FLOAT:
                {
                    if (!(newValue is string s))
                        return;
                    float parsed;
                    if (float.TryParse(s, out parsed))
                        SetTupleValueAndResetColumnSortingIfNeeded(tuple, colIndex, parsed);
                    break;
                }
                case TableValueType.DOUBLE:
                {
                    if (!(newValue is string s))
                        return;
                    double parsed;
                    if (double.TryParse(s, out parsed))
                        SetTupleValueAndResetColumnSortingIfNeeded(tuple, colIndex, parsed);
                    break;
                }
                case TableValueType.ENUMERATION:
                    SetTupleValueAndResetColumnSortingIfNeeded(tuple, colIndex, newValue);
                    break;
                case TableValueType.BOOL:
                    if (!(newValue is bool))
                        return;
                    SetTupleValueAndResetColumnSortingIfNeeded(tuple, colIndex, newValue);
                    break;
                default:
                    return;
            }

            tupleVH.Adapter.ForceUpdateValueViewsHolder(tupleValueVH);
        }

        // PORTED_RVA: 0x7ba8050
        protected virtual void OnHeaderColumnClicked(THeaderTupleViewsHolder headerTupleVH, TupleValueViewsHolder columnValueVH)
        {
            int colIndex = columnValueVH.ItemIndex;
            if (Options != null && Options.IsClearing)
            {
                if (!Tuples.ColumnClearingSupported)
                    return;

                Tuples.SetAllValuesOnColumn(colIndex, null);
                for (int i = 0; i < VisibleItemsCount; i++)
                    GetItemViewsHolder(i).Adapter.ForceUpdateValueViewsHolderIfVisible(colIndex);

                SetColumnSorting(colIndex, TableValueSortType.NONE);
                return;
            }

            if (!Tuples.ColumnSortingSupported)
                return;

            var colState = Columns.GetColumnState(colIndex);
            var nextSort = colState.CurrentSortingType == TableValueSortType.ASCENDING
                ? TableValueSortType.DESCENDING
                : TableValueSortType.ASCENDING;

            if (!Tuples.ChangeColumnSortType(colIndex, colState.Info.ValueType, colState.CurrentSortingType, nextSort))
                return;

            Refresh(false, false);
            SetColumnSorting(colIndex, nextSort);
        }

        // PORTED_RVA: 0x7ba8640
        protected virtual void OnSortingTypeChangedForColumn(int columnIndex, TableValueSortType type)
        {
            _Header.Adapter.ForceUpdateValueViewsHolderIfVisible(columnIndex);
        }

        // PORTED_RVA: 0x7ba86f4
        protected virtual void OnIsReadonlyChangedForColumn(int columnIndex, bool isReadonly)
        {
            _Header.Adapter.ForceUpdateValueViewsHolderIfVisible(columnIndex);
        }

        // PORTED_RVA: 0x7ba87a8
        protected virtual void CloseInputControllers()
        {
            if (_SharedFloatingDropdownControllerInstance)
                _SharedFloatingDropdownControllerInstance.Hide();
            if (_SharedTextInputControllerInstance)
                _SharedTextInputControllerInstance.Hide();
        }

        // PORTED_RVA: 0x7ba885c
        void ITupleAdapterSizeHandler.RequestChangeTransversalSize(ITupleAdapter adapter, double size)
        {
            var vh = GetItemViewsHolderIfVisible(adapter.TupleParameters.ScrollViewRT);
            if (vh == null)
                throw new OSAException("Tuple adapter requests size change, but it can't be found among visible children?");

            bool keepEndStationary = false;
            bool keepVelocity = true;
            var mode = adapter.TupleParameters.ResizingMode;
            if (mode == TableResizingMode.MANUAL_TUPLES || mode == TableResizingMode.MANUAL_COLUMNS || mode == TableResizingMode.MANUAL_COLUMNS_AND_TUPLES)
            {
                double curItemSize = _ItemsDesc[vh.itemIndexInView];
                keepVelocity = Math.Abs(curItemSize - size) <= 1d;
            }
            else if (mode == TableResizingMode.AUTO_FIT_TUPLE_CONTENT)
            {
                float signedVel = Velocity[_InternalState.hor0_vert1] * _InternalState.hor1_vertMinus1;
                if (signedVel != 0f)
                {
                    keepEndStationary = Math.Sign(signedVel) == 1;
                }
            }

            RequestChangeItemSizeAndUpdateLayout(vh, (float)size, keepEndStationary, false, true, keepVelocity);
        }

        // PORTED_RVA: 0x7ba8b34
        private void InitValueTupleViewsHolder(TTupleViewsHolder vh)
        {
            vh.Adapter.ValueClicked += valueVH => OnTupleValueClicked(vh, valueVH);
            vh.Adapter.ValueChangedFromInput += (valueVH, newValue) => OnTupleValueChangedFromInput(vh, valueVH, newValue);
            vh.Adapter.ScrollPositionChanged += pos => OnTupleAdapterScrollPositionChanged(vh, pos);
            vh.Adapter.SizeHandler = this;
        }

        // PORTED_RVA: 0x7ba8e5c
        private void InitHeaderTupleViewsHolder(THeaderTupleViewsHolder vh)
        {
            var rt = vh.root;
            rt.name = "Header";
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = Vector2.one;
            rt.SetInsetAndSizeFromParentEdgeWithCurrentAnchors(RectTransform.Edge.Top, 0f, _Params.Table.ColumnsTupleSize);
            rt.SetInsetAndSizeFromParentEdgeWithCurrentAnchors(RectTransform.Edge.Left, 0f, (rt.parent as RectTransform).rect.width);
            rt.pivot = new Vector2(0.5f, 1f);

            vh.Adapter.ValueClicked += valueVH => OnHeaderColumnClicked(vh, valueVH);
            vh.Adapter.ScrollPositionChanged += OnHeaderTupleAdapterScrollPositionChanged;
        }

        // PORTED_RVA: 0x7ba91e8
        private void SetTupleValueAndResetColumnSortingIfNeeded(ITuple tuple, int columnIndex, object newValue)
        {
            object prev = tuple.GetValue(columnIndex);
            tuple.SetValue(columnIndex, newValue);
            if (!object.Equals(prev, newValue))
                SetColumnSorting(columnIndex, TableValueSortType.NONE);
        }

        // PORTED_RVA: 0x7ba9348
        private void ClearValue(int tupleIndex, int columnIndex)
        {
            var tuple = Tuples.GetTuple(tupleIndex);
            SetTupleValueAndResetColumnSortingIfNeeded(tuple, columnIndex, null);

            var vh = GetItemViewsHolderIfVisible(tupleIndex);
            if (vh != null)
                vh.Adapter.ForceUpdateValueViewsHolderIfVisible(columnIndex);
        }

        // PORTED_RVA: 0x7ba94c4
        private bool AssureActivelyMovingVHIsStillActive()
        {
            if (_TupleVHActivelyMoving != null)
            {
                if (!_TupleVHActivelyMoving.Adapter.IsDragging && _TupleVHActivelyMoving.Adapter.Velocity.magnitude == 0f)
                    _TupleVHActivelyMoving = null;
            }

            return _TupleVHActivelyMoving != null;
        }

        // PORTED_RVA: 0x7ba966c
        private void OnTupleAdapterScrollPositionChanged(TupleViewsHolder vh, double scrollPosition)
        {
            if (IsColumnsScrolbarDragging())
            {
                vh.Adapter.StopMovement();
                if (_TupleVHActivelyMoving != null)
                {
                    if (_TupleVHActivelyMoving != vh)
                        _TupleVHActivelyMoving.Adapter.StopMovement();
                    _TupleVHActivelyMoving = null;
                }
                return;
            }

            if (!vh.Adapter.IsDragging)
            {
                if (!AssureActivelyMovingVHIsStillActive() || _TupleVHActivelyMoving != vh)
                    return;
            }

            for (int i = 0; i < VisibleItemsCount; i++)
            {
                var other = GetItemViewsHolder(i);
                if (other != vh && other.Adapter.IsDragging)
                    return;
            }

            _TupleVHActivelyMoving = vh;
            SetScrollPositionFor(_Header, scrollPosition, false);
        }

        // PORTED_RVA: 0x7ba995c
        private void OnHeaderTupleAdapterScrollPositionChanged(double scrollPosition)
        {
            if (_Header.Adapter.IsDragging && _TupleVHActivelyMoving != null)
                _TupleVHActivelyMoving = null;

            if (_TupleVHActivelyMoving != null)
                AssureActivelyMovingVHIsStillActive();

            SetScrollPositionForAllChildrenExceptDraggedAndHeader(scrollPosition);
        }

        // PORTED_RVA: 0x7ba9a5c
        private void SyncPositionsIfNeeded(bool force)
        {
            if (VisibleItemsCount == 0)
                return;

            if (_TupleVHActivelyMoving == null)
            {
                if (!force)
                    return;
                _TupleVHActivelyMoving = _Header;
            }
            else if (!force)
            {
                AssureActivelyMovingVHIsStillActive();
                if (_TupleVHActivelyMoving == null)
                    return;
                if (IsColumnsScrolbarDragging())
                    return;
                if (_TupleVHActivelyMoving.Adapter.IsDragging)
                    return;
            }

            _ManualSyncPositionsActionsPending--;
            double normPos = _TupleVHActivelyMoving.Adapter.GetNormalizedPosition();
            SetScrollPositionForAllChildrenExceptDraggedAndHeader(normPos);
        }

        // PORTED_RVA: 0x7ba9c28
        private void SetScrollPositionForAllChildrenExceptDraggedAndHeader(double scrollPosition)
        {
            for (int i = 0; i < VisibleItemsCount; i++)
            {
                var vh = GetItemViewsHolder(i);
                if (vh != _Header && vh != _TupleVHActivelyMoving)
                    SetScrollPositionFor(vh, scrollPosition, true);
            }
        }

        // PORTED_RVA: 0x7ba9cc4
        private void SetScrollPositionFor(TupleViewsHolder vh, double scrollPosition, bool force)
        {
            vh.Adapter.StopMovement();
            if (!force && vh.Adapter.GetNormalizedPosition() == scrollPosition)
                return;

            vh.Adapter.SetNormalizedPosition(scrollPosition);
        }

        // PORTED_RVA: 0x7ba9e70
        private bool IsColumnsScrolbarDragging()
        {
            return _ScrollbarFixerColumns && _ScrollbarFixerColumns.IsDraggingOrPreDragging;
        }

        // PORTED_RVA: 0x7ba9ef4
        private bool IsTuplesScrolbarDragging()
        {
            return _ScrollbarFixerTuples && _ScrollbarFixerTuples.IsDraggingOrPreDragging;
        }

        // PORTED_RVA: 0x7ba9f78
        private void TransferVelocityOfActivelyMovingTupleToHeader()
        {
            _Header.Adapter.Velocity = _TupleVHActivelyMoving.Adapter.Velocity;
            _TupleVHActivelyMoving.Adapter.StopMovement();
            _TupleVHActivelyMoving = _Header;
        }

        // PORTED_RVA: 0x7baa12c
        private void StopMovementOfAllVisibleTupleVHs()
        {
            _Header.Adapter.StopMovement();
            for (int i = 0; i < VisibleItemsCount; i++)
                GetItemViewsHolder(i).Adapter.StopMovement();
        }

        // PORTED_RVA: 0x7baa28c
        private void CheckResizingAvailableViaDragger()
        {
            bool allow = false;
            if (Velocity.magnitude < 5f && !IsTuplesScrolbarDragging() && !IsDragging)
            {
                double insetEnd = ContentVirtualInsetFromViewportEnd;
                if (insetEnd < 0d)
                    allow = Math.Abs(insetEnd) > _InternalState.layoutInfo.paddingContentEnd * 0.5d;
            }

            for (int i = 0; i < VisibleItemsCount; i++)
            {
                var tupleParams = GetItemViewsHolder(i).Adapter.TupleParameters;
                bool active = allow && (tupleParams.ResizingMode == TableResizingMode.MANUAL_COLUMNS || tupleParams.ResizingMode == TableResizingMode.MANUAL_COLUMNS_AND_TUPLES);
                var dragger = tupleParams.EdgeDragger;
                if (dragger)
                {
                    if (_Params.optimization.ScaleToZeroInsteadOfDisable)
                    {
                        var ls = dragger.localScale;
                        ls.x = active ? 1f : 0f;
                        dragger.localScale = ls;
                    }
                    else
                    {
                        dragger.gameObject.SetActive(active);
                    }
                }
            }

            _LastTimeCheckedForResizingAvailabilityViaDraggers = Time;
        }

        // PORTED_RVA: 0x7baa54c
        private void InvalidateAnyColumnSorting()
        {
            if (Columns == null)
                return;

            for (int i = 0; i < Columns.ColumnsCount; i++)
            {
                if (Columns.GetColumnState(i).CurrentSortingType != TableValueSortType.NONE)
                {
                    SetColumnSorting(i, TableValueSortType.NONE);
                    return;
                }
            }
        }

        // PORTED_RVA: 0x7baa71c
        private void InvalidateOptionsPanelState()
        {
            if (Options == null)
                return;

            if (Options.IsClearing)
                Options.IsClearing = false;
            if (Options.IsLoading)
                Options.IsLoading = false;
        }

        // PORTED_RVA: 0x7baa904
        private TableViewFloatingDropdownController GetOrInstantiateFloatingDropdown()
        {
            if (_SharedFloatingDropdownControllerInstance)
                return _SharedFloatingDropdownControllerInstance;

            if (!_Params.Table.FloatingDropdownPrefab)
                return null;

            var inst = Instantiate(_Params.Table.FloatingDropdownPrefab.gameObject, transform, false);
            _SharedFloatingDropdownControllerInstance = inst.GetComponent<TableViewFloatingDropdownController>();
            _SharedFloatingDropdownControllerInstance.gameObject.SetActive(false);

            var rt = _SharedFloatingDropdownControllerInstance.transform as RectTransform;
            rt.anchorMax = Vector2.zero;
            rt.anchorMin = Vector2.zero;
            if (Math.Abs(rt.rect.width) < 1f)
                rt.SetInsetAndSizeFromParentLeftEdgeWithCurrentAnchors(0f, 250f);
            if (Math.Abs(rt.rect.height) < 1f)
                rt.SetInsetAndSizeFromParentBottomEdgeWithCurrentAnchors(0f, 30f);

            return _SharedFloatingDropdownControllerInstance;
        }

        // PORTED_RVA: 0x7baabf8
        private TableViewTextInputController GetOrInstantiateTextInputController()
        {
            if (_SharedTextInputControllerInstance)
                return _SharedTextInputControllerInstance;

            if (!_Params.Table.TextInputControllerPrefab)
                return null;

            var inst = Instantiate(_Params.Table.TextInputControllerPrefab.gameObject, transform, false);
            _SharedTextInputControllerInstance = inst.GetComponent<TableViewTextInputController>();
            _SharedTextInputControllerInstance.gameObject.SetActive(false);

            var rt = _SharedTextInputControllerInstance.transform as RectTransform;
            rt.anchorMax = Vector2.zero;
            rt.anchorMin = Vector2.zero;
            if (Math.Abs(rt.rect.width) < 1f)
                rt.SetInsetAndSizeFromParentLeftEdgeWithCurrentAnchors(0f, 250f);
            if (Math.Abs(rt.rect.height) < 1f)
                rt.SetInsetAndSizeFromParentBottomEdgeWithCurrentAnchors(0f, 30f);

            return _SharedTextInputControllerInstance;
        }

        // PORTED_RVA: 0x7baaeec
        private ITableViewOptionsPanel FindOptionsPanel()
        {
            if (!_Params.Table.OptionsPanel)
                return null;

            return _Params.Table.OptionsPanel.GetComponent(typeof(ITableViewOptionsPanel)) as ITableViewOptionsPanel;
        }

        // PORTED_RVA: 0x7baaff0
        protected TableAdapter()
        {
        }
    }
}
