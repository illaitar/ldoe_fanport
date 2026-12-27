// PORTED_CLASS: Assets.Core.Game.Dialogs.BattlerGarage.Stats.BattlerTransportFullStatsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Barracks;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Dialogs.Mercenaries.Descriptions;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.BattlerGarage.Stats
{
    public class BattlerTransportFullStatsController : ControllerBase
    {
        [SerializeField]
        private BattlerTransportFullStatsContainer _container;
        private GameManager _manager;
        private BattlerTransportViewModel _battlerGarageViewModel;
        private readonly List<MercenaryStatItemView> _statCells = new List<MercenaryStatItemView>();
        private MercenaryStatItemView _statPrefab;

        // PORTED_RVA: 0x52abcbc
        public void Init(GameManager manager, BattlerTransportViewModel barracksMercenaryViewModel)
        {
            if (InitedController)
            {
                return;
            }

            CallInited();
            _manager = manager;
            _battlerGarageViewModel = barracksMercenaryViewModel;
            _statPrefab = _manager.LoadManager.GetLoader(LoaderType.Other).GetComponent<MercenaryStatItemView>("prefab_StatsItem");
            _battlerGarageViewModel.TransportSelection.Selected += OnTransportSelected;
            _manager.Player.NewMercenaries.TransportUpdated += OnTransportCollectionUpdated;
        }

        // PORTED_RVA: 0x52af6bc
        private void OnTransportCollectionUpdated()
        {
            UpdateView(_battlerGarageViewModel.TransportSelection.Item);
        }

        // PORTED_RVA: 0x52afbf4
        private void OnTransportSelected(Selection<NewMercenaryTransportDescription> self, NewMercenaryTransportDescription olditem, NewMercenaryTransportDescription newitem)
        {
            UpdateView(newitem);
        }

        // PORTED_RVA: 0x52af710
        private void UpdateView(NewMercenaryTransportDescription transportDescription)
        {
            Clear();
            foreach (BattlerTransportStatDescription stat in transportDescription.Stats)
            {
                MercenaryStatItemView cell = Instantiate(_statPrefab, _container.Root);
                cell.UpdateMercenaryData(
                    _manager,
                    stat.Caption,
                    stat.AmountAdditionalString,
                    stat.Icon,
                    stat.Amount.Generate(_manager.Player, _manager.EntityContext.Arguments),
                    stat.AmountAdditionalMultiplier);
                cell.SetActive(true);
                _statCells.Add(cell);
            }
        }

        // PORTED_RVA: 0x52afbfc
        private void Clear()
        {
            foreach (MercenaryStatItemView cell in _statCells)
            {
                Destroy(cell.gameObject);
            }

            _statCells.Clear();
        }

        // PORTED_RVA: 0x52aff1c
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            CallDisposed();
            _battlerGarageViewModel.TransportSelection.Selected -= OnTransportSelected;
            _manager.Player.NewMercenaries.TransportUpdated -= OnTransportCollectionUpdated;
            Clear();
        }
    }
}
