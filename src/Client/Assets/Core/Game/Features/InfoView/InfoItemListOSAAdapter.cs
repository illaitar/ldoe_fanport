// PORTED_CLASS: Assets.Core.Game.Features.InfoView.InfoItemListOSAAdapter
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Com.ForbiddenByte.OSA.Core;
using Com.ForbiddenByte.OSA.DataHelpers;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Features.InfoView
{
    public sealed class InfoItemListOSAAdapter : OSA<InfoItemListOSAAdapter.Params, InfoItemListOSAAdapter.RowVH>
    {
        [Serializable]
        public class Params : BaseParams
        {
            public ScrollRect ScrollRect;

            [Header("Row/Cell")]
            public InfoItemListRowView RowPrefab;

            public RewardCell CellPrefab;
            public int ItemsPerRow;
            public bool DisableCellDrawForTests;

            // PORTED_RVA: 0x4868ad8
            public Params()
            {
                ItemsPerRow = 6;
            }
        }

        public class RowVH : BaseItemViewsHolder
        {
            public InfoItemListRowView RowView;
            public RewardCell[] Cells;

            // PORTED_RVA: 0x4868800
            public RowVH()
            {
            }
        }

        private GameManager _manager;
        private SimpleDataHelper<SingleRewardInfo> _data;

        // PORTED_RVA: 0x4868398
        protected override void Start()
        {
        }

        // PORTED_RVA: 0x486793c
        public void SetItems(GameManager manager, List<SingleRewardInfo> items, RewardCell cellPrefab, InfoItemListRowView rowPrefab, int itemsPerRow)
        {
            _manager = manager;
            if (_data == null)
            {
                _data = new SimpleDataHelper<SingleRewardInfo>(this, true);
            }

            _Params.CellPrefab = cellPrefab;
            _Params.RowPrefab = rowPrefab;
            _Params.ItemsPerRow = Mathf.Max(1, itemsPerRow);

            if (!IsInitialized)
            {
                Init();
            }

            _data.InsertItemsAtEnd(items ?? new List<SingleRewardInfo>(0), false);
            ResetItems(Mathf.CeilToInt((float)_data.Count / (float)_Params.ItemsPerRow), false, false);
        }

        // PORTED_RVA: 0x486839c
        public void ResetData(List<SingleRewardInfo> items)
        {
            if (items == null)
            {
                items = new List<SingleRewardInfo>(0);
            }

            _data.List.Clear();
            _data.List.AddRange(items);
            ResetItems(Mathf.CeilToInt((float)items.Count / (float)_Params.ItemsPerRow), false, false);
        }

        // PORTED_RVA: 0x486853c
        protected override RowVH CreateViewsHolder(int itemIndex)
        {
            RowVH vh = new RowVH();
            vh.Init(_Params.RowPrefab.gameObject, Content, itemIndex, false, false);
            vh.RowView = vh.root.GetComponent<InfoItemListRowView>();
            if (vh.RowView == null)
            {
                vh.RowView = vh.root.gameObject.AddComponent<InfoItemListRowView>();
            }

            vh.Cells = new RewardCell[_Params.ItemsPerRow];
            for (int i = 0; i < _Params.ItemsPerRow; i++)
            {
                RewardCell cell = UnityEngine.Object.Instantiate(_Params.CellPrefab, vh.RowView.CellsRoot);
                cell.gameObject.SetActive(true);
                vh.Cells[i] = cell;
            }

            return vh;
        }

        // PORTED_RVA: 0x48688b0
        protected override void UpdateViewsHolder(RowVH vh)
        {
            int rowIndex = vh.ItemIndex;
            for (int i = 0; i < _Params.ItemsPerRow; i++)
            {
                RewardCell cell = vh.Cells[i];
                int idx = _Params.ItemsPerRow * rowIndex + i;
                if (idx < 0 || idx >= _data.Count)
                {
                    if (cell.gameObject.activeSelf)
                    {
                        cell.gameObject.SetActive(false);
                    }
                }
                else
                {
                    SingleRewardInfo info = _data[idx];
                    if (!cell.gameObject.activeSelf)
                    {
                        cell.gameObject.SetActive(true);
                    }

                    if (!cell.InitedController)
                    {
                        cell.Init(_manager, info);
                    }
                    else
                    {
                        cell.SetRewardInfo(info);
                    }

                    if (!_Params.DisableCellDrawForTests)
                    {
                        cell.Draw();
                    }
                }
            }
        }

        // PORTED_RVA: 0x4868a90
        public InfoItemListOSAAdapter()
        {
        }
    }
}
