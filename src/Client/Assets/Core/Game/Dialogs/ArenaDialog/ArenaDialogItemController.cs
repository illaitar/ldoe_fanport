// PORTED_CLASS: Assets.Core.Game.Dialogs.ArenaDialog.ArenaDialogItemController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.ArenaDialog.Descriptions;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Extensions;
using I2.Loc;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.ArenaDialog
{
    public class ArenaDialogItemController : ControllerBase, IPointerClickHandler, IEventSystemHandler
    {
        [Space]
        [SerializeField]
        private ArenaDialogItemContainer _container;

        private Arguments _arguments;
        private GameManager _manager;
        private ArenaItemViewDescription _viewDescription;
        private Selection<ArenaItemViewDescription> _selection;

        // PORTED_RVA: 0x52d3d50
        public void Init(
            GameManager manager,
            Selection<ArenaItemViewDescription> selection,
            ArenaItemViewDescription viewDescription)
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
            _container.RateLabel.text = LocalizationManager.GetTermTranslation(_viewDescription.RateLabel, true);
            _container.RateState.State = _viewDescription.RateAmount;
            _container.Perk.enabled = !string.IsNullOrEmpty(_viewDescription.Perk);
            _container.Image.sprite = _manager.LoadManager.GetSprite(_viewDescription.Image);
            _arguments = new Arguments();
            _arguments.AddEntity("location", _manager.LocationsManager.Current);
            _selection.Selected += OnSelected;
            CallInited();
        }

        // PORTED_RVA: 0x52d5380
        private void OnSelected(
            Selection<ArenaItemViewDescription> self,
            ArenaItemViewDescription oldItem,
            ArenaItemViewDescription newItem)
        {
            _container.Selection.SetSafeActive(_viewDescription == newItem);
        }

        // PORTED_RVA: 0x52d53a8
        void IPointerClickHandler.OnPointerClick(PointerEventData eventData)
        {
            _selection.Item = _viewDescription;
        }

        // PORTED_RVA: 0x52d53fc
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            _selection.Selected -= OnSelected;
            CallDisposed();
        }

        // PORTED_RVA: 0x52d54b8
        public ArenaDialogItemController()
        {
        }
    }
}
