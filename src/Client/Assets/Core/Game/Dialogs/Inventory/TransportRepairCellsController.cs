// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.TransportRepairCellsController
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Any.Addressable;
using Assets.Core.Game.Dialogs.Inventory.Exchange;
using Assets.Core.Manager;
using Assets.Core.Models.Resources;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class TransportRepairCellsController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly LimitedResource _healthResource;
        private readonly TransportRepairItemsViewDescription _description;
        private readonly TransportRepairContainer _container;
        private readonly List<GameObject> _rowInstances = new List<GameObject>();
        private readonly Dictionary<string, TransportInventoryRepairCellController> _cellControllers = new Dictionary<string, TransportInventoryRepairCellController>();
        private const string RepairStacksRowPrefab = "prefab_TransportRepairStacksRow";
        private const string RepairStacksGroupPrefab = "prefab_GeneralInventoryReputationGroup";
        private const string RepairCellPrefab = "prefab_TransportInventoryRepairCell";

        // PORTED_RVA: 0x5085124
        public TransportRepairCellsController(GameManager manager, LimitedResource healthResource, TransportRepairItemsViewDescription description, TransportRepairContainer container)
        {
            _manager = manager;
            _healthResource = healthResource;
            _description = description;
            _container = container;
        }

        // PORTED_RVA: 0x5085260
        protected override void OnActivate()
        {
            BundleLoader otherLoader = _manager.LoadManager.GetLoader(LoaderType.Other);
            GameObject rowPrefab = otherLoader.Get<GameObject>(RepairStacksRowPrefab);
            ExchangeItemsGroup groupPrefab = _manager.LoadManager.GetLoader(LoaderType.Other).GetComponent<ExchangeItemsGroup>(RepairStacksGroupPrefab);
            GameObject cellPrefab = _manager.LoadManager.GetLoader(LoaderType.Other).Get<GameObject>(RepairCellPrefab);
            foreach (TransportRepairItemsRowViewDescription row in _description.RepairStacks)
            {
                GameObject rowGo = Object.Instantiate(rowPrefab, _container.CellsRootTransform);
                foreach (KeyValuePair<int, List<string>> pair in row.Stacks)
                {
                    ExchangeItemsGroup group = Object.Instantiate(groupPrefab, rowGo.transform);
                    group.SetText(string.Format("+{0}", pair.Key));
                    group.SetTextState(ExchangeItemColorState.Repair);
                    foreach (string stackId in pair.Value)
                    {
                        GameObject cellGo = Object.Instantiate(cellPrefab, group.RootForCells);
                        TransportInventoryRepairCellController cellController = cellGo.GetComponent<TransportInventoryRepairCellController>();
                        cellController.Init(_manager, _healthResource, stackId, _container.DropController);
                        _cellControllers.Add(stackId, cellController);
                    }
                }
                _rowInstances.Add(rowGo);
            }
        }

        // PORTED_RVA: 0x508598c
        protected override void OnDeactivate()
        {
            foreach (TransportInventoryRepairCellController controller in _cellControllers.Values)
            {
                controller.Dispose();
            }
            _cellControllers.Clear();
            foreach (GameObject rowGo in _rowInstances)
            {
                Object.Destroy(rowGo);
            }
            _rowInstances.Clear();
        }

        // PORTED_RVA: 0x5085c6c
        public void CallOnTransportRepaired(string stackId, int healAmount)
        {
            if (_cellControllers.TryGetValue(stackId, out TransportInventoryRepairCellController controller))
            {
                controller.CallOnRepaired(healAmount);
            }
        }
    }
}
