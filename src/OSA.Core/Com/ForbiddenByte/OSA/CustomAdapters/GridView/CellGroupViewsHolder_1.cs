// PORTED_CLASS: Com.ForbiddenByte.OSA.CustomAdapters.GridView.CellGroupViewsHolder`1
using UnityEngine;
using UnityEngine.UI;
using Com.ForbiddenByte.OSA.Core;

namespace Com.ForbiddenByte.OSA.CustomAdapters.GridView
{
    public class CellGroupViewsHolder<TCellVH> : BaseItemViewsHolder where TCellVH : CellViewsHolder, new()
    {
        protected int _Capacity = -1;
        protected int _NumActiveCells;
        private RectTransform[] _ContainingCellInstances;

        public override int ItemIndex
        {
            // PORTED_RVA: 0x81331b4
            get { return base.ItemIndex; }
            // PORTED_RVA: 0x81331c8
            set
            {
                base.ItemIndex = value;
                if (_Capacity > 0)
                    OnGroupIndexChanged();
            }
        }

        public int NumActiveCells
        {
            // PORTED_RVA: 0x81331f8
            get { return _NumActiveCells; }
            // PORTED_RVA: 0x8133200
            set
            {
                if (_NumActiveCells != value)
                {
                    _NumActiveCells = value;
                    for (int i = 0; i < _Capacity; ++i)
                    {
                        var cellVH = ContainingCellViewsHolders[i];
                        var cellViewsGO = cellVH.views.gameObject;
                        bool active = i < _NumActiveCells;
                        if (cellViewsGO.activeSelf != active)
                            cellViewsGO.SetActive(active);
                        if (cellVH.rootLayoutElement.ignoreLayout == active)
                            cellVH.rootLayoutElement.ignoreLayout = !active;
                    }
                }
            }
        }

        // PORTED_RVA: 0x8133314
        // PORTED_RVA: 0x813331c
        public TCellVH[] ContainingCellViewsHolders { get; private set; }

        // PORTED_RVA: 0x8133324
        public override void CollectViews()
        {
            base.CollectViews();

            ContainingCellViewsHolders = new TCellVH[_Capacity];
            for (int i = 0; i < _Capacity; ++i)
            {
                ContainingCellViewsHolders[i] = new TCellVH();
                ContainingCellViewsHolders[i].InitWithExistingRoot(_ContainingCellInstances[i], root, -1);
                ContainingCellViewsHolders[i].views.gameObject.SetActive(false);
            }

            if (ItemIndex != -1 && _Capacity > 0)
                UpdateIndicesOfContainingCells();
        }

        // PORTED_RVA: 0x81334cc
        public void Init(GameObject groupPrefab, RectTransform parent, int itemIndex, RectTransform cellPrefab, int numCellsPerGroup)
        {
            base.Init(groupPrefab, parent, itemIndex, true, false);

            _Capacity = numCellsPerGroup;
            _ContainingCellInstances = new RectTransform[_Capacity];
            for (int i = 0; i < _Capacity; ++i)
            {
                var cellInstance = (GameObject.Instantiate(cellPrefab.gameObject, root, false)).transform as RectTransform;
                cellInstance.gameObject.SetActive(true);
                _ContainingCellInstances[i] = cellInstance;
            }

            CollectViews();
            LayoutRebuilder.ForceRebuildLayoutImmediate(root);
        }

        // PORTED_RVA: 0x81336dc
        public override void OnBeforeDestroy()
        {
            if (ContainingCellViewsHolders != null)
            {
                for (int i = 0; i < ContainingCellViewsHolders.Length; ++i)
                {
                    var c = ContainingCellViewsHolders[i];
                    if (c != null)
                        c.OnBeforeDestroy();
                }
            }

            base.OnBeforeDestroy();
        }

        // PORTED_RVA: 0x8133748
        protected virtual void OnGroupIndexChanged()
        {
            if (_Capacity > 0)
                UpdateIndicesOfContainingCells();
        }

        // PORTED_RVA: 0x8133768
        protected virtual void UpdateIndicesOfContainingCells()
        {
            for (int i = 0; i < _Capacity; ++i)
                ContainingCellViewsHolders[i].ItemIndex = ItemIndex * _Capacity + i;
        }

        // PORTED_RVA: 0x81337f0
        public CellGroupViewsHolder()
        {
        }
    }
}
