// PORTED_CLASS: Assets.Core.Game.Dialogs.Rates.RatesDialogItemController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Dialogs.Rates.Descriptions;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;
using I2.Loc;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.Rates
{
    public class RatesDialogItemController : ControllerBase, IPointerClickHandler, IEventSystemHandler
    {
        [Space]
        [SerializeField]
        private RatesDialogItemContainer _container;

        private IReward _reward;
        private Arguments _arguments;
        private GameManager _manager;
        private RatesItemViewDescription _viewDescription;
        private Selection<RatesItemViewDescription> _selection;

        // PORTED_RVA: 0x4ea4144
        public void Init(
            GameManager manager,
            Selection<RatesItemViewDescription> selection,
            RatesItemViewDescription viewDescription)
        {
            if (InitedController)
            {
                return;
            }

            _viewDescription = viewDescription;
            _manager = manager;
            _selection = selection;
            _container.Name.text = LocalizationManager.GetTermTranslation(_viewDescription.Name, true);
            _container.Description.text = LocalizationManager.GetTermTranslation(_viewDescription.Description, true);
            _container.Perk.text = LocalizationManager.GetTermTranslation(_viewDescription.Perk, true);
            _container.Rate.text = _viewDescription.BetRate;
            _container.Perk.enabled = !string.IsNullOrEmpty(_viewDescription.Perk);
            _container.Image.sprite = _manager.LoadManager.GetSprite(_viewDescription.Image);
            _arguments = new Arguments();
            _arguments.AddEntity("location", _manager.LocationsManager.Current);
            _reward = _manager.References.Rewards[_viewDescription.RewardId].Reward;
            _selection.Selected += OnSelected;
            CallInited();
        }

        // PORTED_RVA: 0x4ea5920
        private void OnSelected(
            Selection<RatesItemViewDescription> self,
            RatesItemViewDescription oldItem,
            RatesItemViewDescription newItem)
        {
            _container.Selection.SetSafeActive(_viewDescription == newItem);
            if (_viewDescription == newItem)
            {
                _reward.Award(_manager.Player, _arguments);
            }
        }

        // PORTED_RVA: 0x4ea5a1c
        void IPointerClickHandler.OnPointerClick(PointerEventData eventData)
        {
            _selection.Item = _viewDescription;
        }

        // PORTED_RVA: 0x4ea5a70
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            _selection.Selected -= OnSelected;
            CallDisposed();
        }

        // PORTED_RVA: 0x4ea5b2c
        public RatesDialogItemController()
        {
        }
    }
}
