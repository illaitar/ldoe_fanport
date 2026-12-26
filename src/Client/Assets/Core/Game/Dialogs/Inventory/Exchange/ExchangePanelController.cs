// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Exchange.ExchangePanelController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Manager;
using Assets.Core.Models.Description;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Resources;
using Assets.Core.Models.StackToResourceConverters;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.Exchange
{
    public class ExchangePanelController : ControllerBase
    {
        [SerializeField]
        private ExchangePanelContainer _container;
        private GameManager _manager;
        private List<StackForExchange> _firstRowStacksForExchange;
        private List<StackForExchange> _secondRowStacksForExchange;
        private List<StackForExchange> _thirdRowStacksForExchange;
        private bool _isBigCells;
        private Descriptions<IStackToResourceExchange> _exchange;
        private Dictionary<string, ExchangeStackToResourceCellController> _cells;
        private readonly List<ExchangeItemsGroup> _groups = new List<ExchangeItemsGroup>();

        // PORTED_RVA: 0x50d2f10
        // PORTED_RVA: 0x50d2fc0
        public event Action<IInventoryCell, LimitedResource> CellExchanged;

        // PORTED_RVA: 0x50d3070
        public void Init(
            GameManager manager,
            InventoryUiController inventoryUiController,
            string stackToResourceExchangesId,
            List<StackForExchange> firstRowStacksForExchange,
            List<StackForExchange> secondRowStacksForExchange = null,
            List<StackForExchange> thirdRowStacksForExchange = null)
        {
            _manager = manager;
            _firstRowStacksForExchange = firstRowStacksForExchange;
            _secondRowStacksForExchange = secondRowStacksForExchange;
            _thirdRowStacksForExchange = thirdRowStacksForExchange;
            _isBigCells = _firstRowStacksForExchange.Count <= _container.MaxBigCellsCount
                && (_secondRowStacksForExchange == null || _secondRowStacksForExchange.Count == 0)
                && (_thirdRowStacksForExchange == null || _thirdRowStacksForExchange.Count == 0);
            _exchange = _manager.References.StackToResourceExchanges[stackToResourceExchangesId];
            UpdateRowsType();
            GenerateCells();
            _container.StackDropController.Init(_manager, inventoryUiController, _cells.Keys.ToList());
            Attach();
        }

        // PORTED_RVA: 0x50d34b4
        private void Attach()
        {
            _container.StackDropController.OnDropStack += OnDropStack;
        }

        // PORTED_RVA: 0x50d3544
        private void Detach()
        {
            _container.StackDropController.OnDropStack -= OnDropStack;
        }

        // PORTED_RVA: 0x50d35d4
        private void OnDropStack(IInventoryCell cell)
        {
            ExchangeStackToResourceCellController cellController = _cells[cell.Stack.Id];
            if (cellController.StackForExchange.IsUnlimited)
            {
                cellController.ShowEmptyFillAnimation();
            }
            CellExchanged?.Invoke(cell, cellController.StackForExchange.MaxAmountResource);
        }

        // PORTED_RVA: 0x50d3860
        public void PlayEmptyFillAnimation(IInventoryCell cell)
        {
            _cells[cell.Stack.Id].ShowEmptyFillAnimation();
        }

        // PORTED_RVA: 0x50d3254
        private void UpdateRowsType()
        {
            int state;
            if (_isBigCells)
            {
                state = 2;
            }
            else if (_thirdRowStacksForExchange != null && _thirdRowStacksForExchange.Count > 0)
            {
                state = 3;
            }
            else if (_secondRowStacksForExchange != null && _secondRowStacksForExchange.Count > 0)
            {
                state = 1;
            }
            else
            {
                state = 0;
            }
            _container.RowsType.State = state;
        }

        // PORTED_RVA: 0x50d3330
        private void GenerateCells()
        {
            int firstCount = _firstRowStacksForExchange.Count;
            int secondCount = _secondRowStacksForExchange != null ? _secondRowStacksForExchange.Count : 0;
            int thirdCount = _thirdRowStacksForExchange != null ? _thirdRowStacksForExchange.Count : 0;
            _cells = new Dictionary<string, ExchangeStackToResourceCellController>(firstCount + secondCount + thirdCount);
            GenerateRowCells(_firstRowStacksForExchange, _isBigCells ? _container.BigRowParent : _container.FirstRowParent);
            if (_secondRowStacksForExchange != null)
            {
                GenerateRowCells(_secondRowStacksForExchange, _container.SecondRowParent);
            }
            if (_thirdRowStacksForExchange != null && _container.ThirdRowParent != null)
            {
                GenerateRowCells(_thirdRowStacksForExchange, _container.ThirdRowParent);
            }
        }

        // PORTED_RVA: 0x50d39b0
        private void GenerateRowCells(List<StackForExchange> priceLimits, Transform parent)
        {
            ExchangeItemsGroup group = null;
            int currentCost = int.MinValue;
            foreach (StackForExchange stackForExchange in priceLimits)
            {
                int cost = Mathf.RoundToInt((float)_exchange[stackForExchange.StackId].StackCost.GetAmount(_manager.Player, 1));
                if (cost != currentCost)
                {
                    group = UnityEngine.Object.Instantiate(_container.GroupPrefab, parent);
                    group.SetText(string.Format("+{0}", cost));
                    _groups.Add(group);
                    currentCost = cost;
                }
                ExchangeStackToResourceCellController cell = UnityEngine.Object.Instantiate(_container.CellPrefab, group.RootForCells);
                cell.Init(_manager, stackForExchange, _isBigCells);
                _cells.Add(cell.StackForExchange.StackId, cell);
            }
        }

        // PORTED_RVA: 0x50d4120
        public void ReInitLimits()
        {
            DisposeLimits();
            InitLimits();
        }

        // PORTED_RVA: 0x50d428c
        private void InitLimits()
        {
            foreach (ExchangeStackToResourceCellController cell in _cells.Values)
            {
                cell.Init(_manager, cell.StackForExchange, _isBigCells);
            }
        }

        // PORTED_RVA: 0x50d4138
        private void DisposeLimits()
        {
            foreach (ExchangeStackToResourceCellController cell in _cells.Values)
            {
                cell.Dispose();
            }
        }

        // PORTED_RVA: 0x50d43ec
        public override void Dispose()
        {
            Detach();
            DisposeLimits();
            foreach (ExchangeStackToResourceCellController cell in _cells.Values)
            {
                UnityEngine.Object.Destroy(cell.gameObject);
            }
            _cells.Clear();
            foreach (ExchangeItemsGroup group in _groups)
            {
                UnityEngine.Object.Destroy(group.gameObject);
            }
            _groups.Clear();
            _container.StackDropController.Dispose();
        }

        // PORTED_RVA: 0x50d471c
        public ExchangePanelController()
        {
        }
    }
}
