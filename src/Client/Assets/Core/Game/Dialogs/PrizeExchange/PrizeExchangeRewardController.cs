// PORTED_CLASS: Assets.Core.Game.Dialogs.PrizeExchange.PrizeExchangeRewardController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Dialogs.PrizeExchange.Description;
using Assets.Core.Manager;
using Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.PrizeExchange
{
    public class PrizeExchangeRewardController : ControllerBase, IPointerClickHandler, IEventSystemHandler, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField]
        private Image _icon;
        [SerializeField]
        private Image _costBackground;
        [SerializeField]
        private CustomText _cost;
        [SerializeField]
        private GameObject _selectionAnimation;
        [SerializeField]
        private GameObject _inactiveIcon;
        [SerializeField]
        private RectTransform ImageRect;

        private GameManager _manager;
        private Selection<PrizeExchangeItemViewDescription> _selection;
        private PrizeExchangeItemViewDescription _viewDescription;
        private bool _isActive;

        // PORTED_RVA: 0x4ed8698
        public void Init(
            GameManager manager,
            Selection<PrizeExchangeItemViewDescription> selection,
            PrizeExchangeItemViewDescription viewDescription)
        {
            _isActive = viewDescription != null;
            _inactiveIcon.SetSafeActive(!_isActive);
            _icon.gameObject.SetSafeActive(_isActive);
            _costBackground.gameObject.SetSafeActive(_isActive);
            if (!_isActive)
            {
                return;
            }

            _manager = manager;
            _selection = selection;
            _viewDescription = viewDescription;
            _cost.text = _viewDescription.Price;
            _costBackground.color = _viewDescription.LabelColor;
            _icon.sprite = _manager.LoadManager.GetSprite(_manager.References.InventoryStackViews[viewDescription.StackId].Sprite);
            _icon.SetNativeSize();
            _selection.Selected += OnSelected;
        }

        // PORTED_RVA: 0x4ed8d54
        private void OnSelected(
            Selection<PrizeExchangeItemViewDescription> self,
            PrizeExchangeItemViewDescription olditem,
            PrizeExchangeItemViewDescription newitem)
        {
            bool selected = _selection.Item == _viewDescription;
            if (!selected && !_selectionAnimation.activeInHierarchy)
            {
                return;
            }

            _selectionAnimation.SetSafeActive(selected);
        }

        // PORTED_RVA: 0x4ed8ddc
        public void OnPointerDown(PointerEventData eventData)
        {
            if (!_isActive || string.IsNullOrEmpty(_viewDescription.StackId))
            {
                return;
            }

            _manager.ModelView.TooltipModelView.ShowStackTooltipByTag(
                _viewDescription.StackId,
                ImageRect.position,
                Vector3.up * ImageRect.rect.height * 0.5f);
        }

        // PORTED_RVA: 0x4ed8f5c
        public void OnPointerClick(PointerEventData eventData)
        {
            if (_isActive && _selection.Item != _viewDescription)
            {
                _selection.Item = _viewDescription;
            }
        }

        // PORTED_RVA: 0x4ed8fdc
        public void OnPointerUp(PointerEventData eventData)
        {
            if (_isActive)
            {
                HideTooltip();
            }
        }

        // PORTED_RVA: 0x4ed8fec
        private void HideTooltip()
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x4ed9018
        public override void Dispose()
        {
            if (!_isActive)
            {
                return;
            }

            HideTooltip();
            _selection.Selected -= OnSelected;
        }

        // PORTED_RVA: 0x4ed90dc
        public PrizeExchangeRewardController()
        {
        }
    }
}
