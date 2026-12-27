// PORTED_CLASS: Assets.Core.Game.Dialogs.BattlerGarage.Modules.BattlerTransportModulesController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Dialogs.Mercenaries.Descriptions;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.BattlerGarage.Modules
{
    public class BattlerTransportModulesController : ControllerBase
    {
        [SerializeField]
        private BattlerTransportModulesContainer _container;
        private GameManager _manager;
        private BattlerTransportViewModel _battlerTransportViewModel;

        // PORTED_RVA: 0x52ab948
        public void Init(GameManager manager, BattlerTransportViewModel battlerTransportViewModel)
        {
            if (InitedController)
            {
                return;
            }

            CallInited();
            _manager = manager;
            _battlerTransportViewModel = battlerTransportViewModel;
            foreach (BattlerTransportModuleItemController module in _container.Modules)
            {
                module.Init(_manager);
            }

            _battlerTransportViewModel.TransportSelection.Selected += OnTransportSelected;
        }

        // PORTED_RVA: 0x52b0f64
        private void OnTransportSelected(Selection<NewMercenaryTransportDescription> self, NewMercenaryTransportDescription olditem, NewMercenaryTransportDescription newitem)
        {
            foreach (BattlerTransportModuleItemController module in _container.Modules)
            {
                module.ShowLockedState();
            }

            for (int i = 0; i < _container.Modules.Count; i++)
            {
                if (i >= newitem.Modules.Count)
                {
                    break;
                }

                _container.Modules[i].UpdateDescription(newitem.Modules[i]);
            }
        }

        // PORTED_RVA: 0x52b1238
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            CallDisposed();
            _battlerTransportViewModel.TransportSelection.Selected -= OnTransportSelected;
            foreach (BattlerTransportModuleItemController module in _container.Modules)
            {
                module.Dispose();
            }
        }
    }
}
