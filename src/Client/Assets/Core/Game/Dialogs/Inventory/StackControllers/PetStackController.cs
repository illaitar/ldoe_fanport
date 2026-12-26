// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.StackControllers.PetStackController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.Inventory.Containers;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using UnityEngine;
using Utils;

namespace Assets.Core.Game.Dialogs.Inventory.StackControllers
{
    public class PetStackController : StackControllerBase<PetInventoryStack>
    {
        private Sprite _backpackSprite;
        private readonly Color _backpackColor = Color.white;

        // PORTED_RVA: 0x509c15c
        public PetStackController(GameManager manager, InventoryViewModel inventoryViewModel, InventoryCellContainer container, PetInventoryStack stack)
            : base(manager, inventoryViewModel, container, stack)
        {
        }

        // PORTED_RVA: 0x509c1dc
        public override void Activate()
        {
            base.Activate();
            Container.Grown.sprite = _backpackSprite;
            Container.Grown.color = _backpackColor;
            UpdateView();
            Stack.Changed += OnStackChanged;
            Stack.OnColorChanged += OnColorChanged;
            InventoryViewModel.CurrentDragEnd.Selected += OnCurrentDragEndChanged;
        }

        // PORTED_RVA: 0x509c618
        protected override void LoadIcon()
        {
            if (string.IsNullOrEmpty(Stack.Color))
            {
                return;
            }

            Icon = Manager.LoadManager.GetSprite(Manager.References.PetColorsView[Stack.Color].AdultIconId);
            _backpackSprite = Manager.LoadManager.GetSprite("UI/Icon_Tactical_Vest_Small");
        }

        // PORTED_RVA: 0x509c734
        private void OnColorChanged(IPetInventoryStack stack, string oldColor, string newColor)
        {
            if (oldColor == newColor)
            {
                return;
            }

            Icon = Manager.LoadManager.GetSprite(Manager.References.PetColorsView[newColor].AdultIconId);
            Container.Icon.sprite = Icon;
            Container.Icon.SetNativeSize();
        }

        // PORTED_RVA: 0x509c83c
        private void OnStackChanged(IInventoryStack stack)
        {
            UpdateView();
        }

        // PORTED_RVA: 0x509c840
        private void OnCurrentDragEndChanged(Selection<IInventoryCell> _, IInventoryCell __, IInventoryCell newItem)
        {
            if (newItem != null && newItem.Stack == Stack)
            {
                UpdateView();
            }
        }

        // PORTED_RVA: 0x509c3e0
        private void UpdateView()
        {
            Container.NameLabel.text = Stack.Name;
            Container.RankLabel.text = TextHelper.ArabicToRoman(Stack.Rank + 1);
            ClearGrowthTimer();
            Container.Gender.sprite = Manager.LoadManager.GetSprite(InventoryStackView.GenderSprite[Stack.Gender]);
            Container.Gender.SetNativeSize();
            Container.GenderTransform.localPosition = InventoryStackView.GenderOffset;
            Container.Grown.enabled = Manager.Player.DogsModel.HasDogInventory(Stack.Uid.ToString());
        }

        // PORTED_RVA: 0x509c90c
        private void ClearGrowthTimer()
        {
            if (Container.GrowthTimerLabel != null)
            {
                Container.GrowthTimerLabel.text = string.Empty;
            }
        }

        // PORTED_RVA: 0x509c9b4
        public override void SetEnabled(bool state)
        {
            base.SetEnabled(state);
            if (!state)
            {
                Container.NameLabel.text = string.Empty;
                Container.RankLabel.text = string.Empty;
                if (Container.GrowthTimerLabel != null)
                {
                    Container.GrowthTimerLabel.text = string.Empty;
                }
                Container.Grown.enabled = false;
            }
            Container.Gender.enabled = state;
        }

        // PORTED_RVA: 0x509cb04
        public override void Deactivate()
        {
            SetEnabled(false);
            Stack.Changed -= OnStackChanged;
            Stack.OnColorChanged -= OnColorChanged;
            InventoryViewModel.CurrentDragEnd.Selected -= OnCurrentDragEndChanged;
            base.Deactivate();
        }
    }
}
