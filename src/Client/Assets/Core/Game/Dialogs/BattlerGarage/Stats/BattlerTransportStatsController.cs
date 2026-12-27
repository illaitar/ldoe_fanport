// PORTED_CLASS: Assets.Core.Game.Dialogs.BattlerGarage.Stats.BattlerTransportStatsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.Barracks;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Dialogs.Mercenaries.Descriptions;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.BattlerGarage.Stats
{
    public class BattlerTransportStatsController : ControllerBase
    {
        [SerializeField]
        private BattlerTransportStatsContainer _container;
        private GameManager _manager;
        private BattlerTransportViewModel _battlerGarageViewModel;

        // PORTED_RVA: 0x52abb4c
        public void Init(GameManager manager, BattlerTransportViewModel barracksMercenaryViewModel)
        {
            if (InitedController)
            {
                return;
            }

            CallInited();
            _manager = manager;
            _battlerGarageViewModel = barracksMercenaryViewModel;
            _battlerGarageViewModel.TransportSelection.Selected += OnTransportSelected;
            _manager.Player.NewMercenaries.TransportUpdated += OnTransportCollectionUpdated;
        }

        // PORTED_RVA: 0x52b00e8
        private void OnTransportCollectionUpdated()
        {
            UpdateView(_battlerGarageViewModel.TransportSelection.Item);
        }

        // PORTED_RVA: 0x52b0544
        private void OnTransportSelected(Selection<NewMercenaryTransportDescription> self, NewMercenaryTransportDescription olditem, NewMercenaryTransportDescription newitem)
        {
            UpdateView(newitem);
        }

        // PORTED_RVA: 0x52b013c
        private void UpdateView(NewMercenaryTransportDescription transportDescription)
        {
            foreach (MercenaryStatItemView cell in _container.Stats)
            {
                cell.SetActive(false);
            }

            if (transportDescription == null)
            {
                return;
            }

            for (int i = 0; i < _container.Stats.Count; i++)
            {
                if (i >= transportDescription.Stats.Count)
                {
                    break;
                }

                BattlerTransportStatDescription stat = transportDescription.Stats[i];
                MercenaryStatItemView cell = _container.Stats[i];
                cell.UpdateMercenaryData(
                    _manager,
                    stat.Caption,
                    stat.AmountAdditionalString,
                    stat.Icon,
                    stat.Amount.Generate(_manager.Player, _manager.EntityContext.Arguments),
                    stat.AmountAdditionalMultiplier);
                cell.SetActive(true);
            }
        }

        // PORTED_RVA: 0x52b054c
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            CallDisposed();
            _battlerGarageViewModel.TransportSelection.Selected -= OnTransportSelected;
            _manager.Player.NewMercenaries.TransportUpdated -= OnTransportCollectionUpdated;
        }
    }
}
