// PORTED_CLASS: Assets.Core.Game.Dialogs.WeaponTable.WeaponMods.ModCollectionItemController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Linq;
using Assets.Core.Game.Battle.Gui.Tooltip;
using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Game.Dialogs.WeaponTable.WeaponMods.Containers;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Collections;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Extensions;
using I2.Loc;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.WeaponTable.WeaponMods
{
    public class ModCollectionItemController : ControllerBase
    {
        public ModCollectionItemContainer Container;
        private string _id;
        private GameManager _manager;
        private BuildingCollection _collection;
        private IntPrivate _maxValue;
        private TooltipParams _tooltipParams;

        // PORTED_RVA: 0x4dc22b4
        public void Init(GameManager manager, BuildingCollection collection, string id)
        {
            _id = id;
            _manager = manager;
            _collection = collection;
            _maxValue = _collection.Description.Collections[_id];
            InventoryStackView stackView = _manager.References.InventoryStackViews[_id];
            _tooltipParams = new TooltipParams
            {
                Caption = LocalizationManager.GetTermTranslation(stackView.Name),
                Text = LocalizationManager.GetTermTranslation(stackView.Description)
            };
            Container.Icon.sprite = _manager.LoadManager.GetSprite(stackView.Sprite);
            Container.Icon.SetNativeSize();
            Container.AddButton.onClick.AddListener(OnAddClick);
            Container.TooltipButton.AddOnTapAction(OnTooltip);
            UpdateView();
            Container.Root.SetSafeActive(true);
        }

        // PORTED_RVA: 0x4dc29b4
        private void OnTooltip(PointerEventData eventData, bool state)
        {
            if (state)
            {
                float halfHeight = Container.TipTransform.rect.height * 0.5f;
                Vector3 position = Container.TipTransform.position;
                _manager.ModelView.TooltipModelView.ShowSimpleStackTooltip(_id, position, Vector3.down * halfHeight);
                return;
            }

            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x4dc2b00
        private void OnAddClick()
        {
            _manager.SoundManager.PlaySound("sounds/interface/main_click");
            if (_collection.CheckItemIsBuilt(_id))
            {
                return;
            }

            BuilderCollectionFillerHelper.FillCollectionItemOnAmount(_manager.Player, _collection, _id, 1);
            UpdateView();
        }

        // PORTED_RVA: 0x4dc26b4
        private void UpdateView()
        {
            int currentValue = _collection.Amounts[_id].GetValue();
            int maxValue = _maxValue.GetValue();
            Container.SetCollectionCount(currentValue, maxValue);
            int availableCount = _collection.Description.InventoriesGetter
                .GetInventories(_manager.Player)
                .Sum(context => context.Inventories.GetStackAmount(_id));
            Container.AvailableCount.text = availableCount.ToString();
            Container.AddButton.interactable = availableCount > 0;
            Container.ButtonRoot.SetSafeActive(currentValue < maxValue);
        }

        // PORTED_RVA: 0x4dc2c88
        public override void Dispose()
        {
            Container.TooltipButton.Dispose();
            Container.AddButton.onClick.RemoveListener(OnAddClick);
            Container.Root.SetSafeActive(false);
        }

        // PORTED_RVA: 0x4dc2d54
        public ModCollectionItemController()
        {
        }
    }
}
