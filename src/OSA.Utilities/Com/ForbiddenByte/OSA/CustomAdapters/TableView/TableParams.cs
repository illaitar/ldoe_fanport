// PORTED_CLASS: Com.ForbiddenByte.OSA.CustomAdapters.TableView.TableParams
using System;
using Com.ForbiddenByte.OSA.Core;
using Com.ForbiddenByte.OSA.CustomAdapters.TableView.Input;
using UnityEngine;
using UnityEngine.UI;

namespace Com.ForbiddenByte.OSA.CustomAdapters.TableView
{
    [Serializable]
    public class TableParams : BaseParams
    {
        [Serializable]
        public class TableConfig
        {
            [SerializeField]
            private RectTransform _TuplePrefab;
            [SerializeField]
            [Tooltip("The prefab to use for the columns header. Can be the same as TuplePrefab")]
            private RectTransform _ColumnsTuplePrefab;
            [SerializeField]
            [Tooltip("Size (height for vertical ScrollViews, width otherwise) of the header containing the columns. Leave to -1 to use the prefab's one")]
            private float _ColumnsTupleSize = -1f;
            [SerializeField]
            [Tooltip("Additional space between the header and the actual content")]
            private float _ColumnsTupleSpacing;
            [SerializeField]
            private Scrollbar _ColumnsScrollbar;
            [Tooltip("A GameObject having a component that implements ITableViewFloatingDropdown")]
            [SerializeField]
            private RectTransform _FloatingDropdownPrefab;
            [Tooltip("Used for text input")]
            [SerializeField]
            private TableViewTextInputController _TextInputControllerPrefab;
            [Tooltip("A GameObject having a component that implements ITableViewOptionsPanel")]
            [SerializeField]
            private RectTransform _OptionsPanel;
            private float _TuplePrefabSize = -1f;
            private bool _IsHorizontal;

            public RectTransform TuplePrefab
            {
                // PORTED_RVA: 0x904533c
                get => _TuplePrefab;
                // PORTED_RVA: 0x9045344
                set => _TuplePrefab = value;
            }

            public RectTransform ColumnsTuplePrefab
            {
                // PORTED_RVA: 0x904534c
                get => _ColumnsTuplePrefab;
                // PORTED_RVA: 0x9045354
                set => _ColumnsTuplePrefab = value;
            }

            public float ColumnsTupleSize
            {
                // PORTED_RVA: 0x904535c
                get => _ColumnsTupleSize;
                // PORTED_RVA: 0x9045364
                set => _ColumnsTupleSize = value;
            }

            public float ColumnsTupleSpacing
            {
                // PORTED_RVA: 0x904536c
                get => _ColumnsTupleSpacing;
                // PORTED_RVA: 0x9045374
                set => _ColumnsTupleSpacing = value;
            }

            public Scrollbar ColumnsScrollbar
            {
                // PORTED_RVA: 0x904537c
                get => _ColumnsScrollbar;
                // PORTED_RVA: 0x9045384
                set => _ColumnsScrollbar = value;
            }

            public RectTransform FloatingDropdownPrefab
            {
                // PORTED_RVA: 0x904538c
                get => _FloatingDropdownPrefab;
                // PORTED_RVA: 0x9045394
                set => _FloatingDropdownPrefab = value;
            }

            public TableViewTextInputController TextInputControllerPrefab
            {
                // PORTED_RVA: 0x904539c
                get => _TextInputControllerPrefab;
                // PORTED_RVA: 0x90453a4
                set => _TextInputControllerPrefab = value;
            }

            public RectTransform OptionsPanel
            {
                // PORTED_RVA: 0x90453ac
                get => _OptionsPanel;
                // PORTED_RVA: 0x90453b4
                set => _OptionsPanel = value;
            }

            public float TuplePrefabSize
            {
                // PORTED_RVA: 0x904512c
                get
                {
                    if (!_TuplePrefab)
                        throw new OSAException(typeof(TableParams).Name + ": the TuplePrefab was not set. Please set it through inspector or in code");

                    if (_TuplePrefabSize == -1f)
                        _TuplePrefabSize = _IsHorizontal ? _TuplePrefab.rect.width : _TuplePrefab.rect.height;

                    return _TuplePrefabSize;
                }
            }

            // PORTED_RVA: 0x9044d94
            public void InitIfNeeded(IOSA iAdapter)
            {
                string err = " should be non-null, and a scene object that's active in hierarchy (i.e. not directly assigned from project view)";
                if (_TuplePrefab == null || !_TuplePrefab.gameObject.activeInHierarchy)
                    throw new OSAException("TuplePrefab" + err);
                if (_ColumnsTuplePrefab == null || !_ColumnsTuplePrefab.gameObject.activeInHierarchy)
                    throw new OSAException("ColumnsTuplePrefab" + err);

                _IsHorizontal = iAdapter.IsHorizontal;
                if (_ColumnsTupleSize == -1f)
                    _ColumnsTupleSize = _IsHorizontal ? _TuplePrefab.rect.width : _TuplePrefab.rect.height;

                var bp = iAdapter.BaseParameters;
                if (_TuplePrefab.parent != bp.ScrollViewRT)
                    LayoutRebuilder.ForceRebuildLayoutImmediate(_TuplePrefab.parent as RectTransform);
                else
                    LayoutRebuilder.ForceRebuildLayoutImmediate(_TuplePrefab);

                bp.AssertValidWidthHeight(_TuplePrefab);
                _TuplePrefabSize = -1f;
            }

            // PORTED_RVA: 0x9045328
            public TableConfig()
            {
            }
        }

        [SerializeField]
        private TableConfig _Table = new TableConfig();

        public TableConfig Table
        {
            // PORTED_RVA: 0x9044bc0
            get => _Table;
            // PORTED_RVA: 0x9044bc8
            set => _Table = value;
        }

        // PORTED_RVA: 0x9044bd0
        public override void InitIfNeeded(IOSA iAdapter)
        {
            base.InitIfNeeded(iAdapter);

            if (optimization.ScaleToZeroInsteadOfDisable)
            {
                Debug.Log(typeof(TableParams).Name + ": optimization.ScaleToZeroInsteadOfDisable is true, but this is not supported with a TableView. Setting back to false...");
                optimization.ScaleToZeroInsteadOfDisable = false;
            }

            if (Navigation.Enabled)
            {
                Debug.Log(typeof(TableParams).Name + ": Navigation.Enabled is true, but this is not yet supported with a TableView. Setting back to false...");
                Navigation.Enabled = false;
            }

            _Table.InitIfNeeded(iAdapter);
            DefaultItemSize = _Table.TuplePrefabSize;
        }

        // PORTED_RVA: 0x90452b0
        public TableParams()
        {
        }
    }
}
