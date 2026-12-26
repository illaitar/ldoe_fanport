// PORTED_CLASS: Assets.Core.Game.Dialogs.SyncGradeChestItemController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Extensions;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Sync.Views.Ui;
using Extensions;
using Models.Model.InventoryItem;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs
{
    public class SyncGradeChestItemController : UiPointerObject
    {
        private const string EnoughStr = "<color=#FFFFFF>{0}</color>/{1}";
        private const string NotEnoughStr = "<color=#c83223>{0}</color>/{1}";
        [Space]
        [SerializeField]
        private GameObject _root;
        [SerializeField]
        private RectTransform _rootTransform;
        [Space]
        [SerializeField]
        private Image _image;
        [SerializeField]
        private CustomText _progressText;
        private TooltipModelView _tooltipModelView;
        private IInventoryItemDescription _itemDescription;
        private bool _initedController;

        // PORTED_RVA: 0x4d3aa7c
        public void Init(LoadManager loadManager, TooltipModelView tooltip, IInventoryItemDescription item, string icon, int amount, int price)
        {
            if (_initedController)
            {
                return;
            }

            _tooltipModelView = tooltip;
            _itemDescription = item;
            _image.sprite = loadManager.GetSprite(icon);
            _image.SetNativeSize();
            _progressText.text = string.Format(amount >= price ? EnoughStr : NotEnoughStr, amount, price);
            _root.SetSafeActive(true);
            _initedController = true;
        }

        // PORTED_RVA: 0x4d3ad90
        public override void OnPointerDown(PointerEventData eventData)
        {
            if (!_initedController)
            {
                return;
            }

            base.OnPointerDown(eventData);
            _tooltipModelView.ShowItemTooltip(
                _itemDescription,
                _rootTransform.position,
                Vector3.up * (_rootTransform.rect.height * 0.5f));
        }

        // PORTED_RVA: 0x4d3aec0
        public override void OnPointerUp(PointerEventData eventData)
        {
            if (!_initedController)
            {
                return;
            }

            base.OnPointerUp(eventData);
            _tooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x4d3abf0
        public void Dispose()
        {
            _root.SetSafeActive(false);
            _initedController = false;
        }

        // PORTED_RVA: 0x4d3aef8
        public SyncGradeChestItemController()
        {
        }
    }
}
