// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.BuildButtons.ButtonsBehaviors.PriceItemController
using System.Linq;
using Assets.Core.Game.Dialogs.Inventory.Containers;
using Assets.Core.Models.DomainSpecificLanguage.Price;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.BuilderUI.BuildButtons.ButtonsBehaviors
{
    public class PriceItemController : PriceStackBase
    {
        private string _currentStackId;
        // PORTED_RVA: 0x4cc5908
        private static Color32 _availableColor = new Color32(255, 255, 255, 255);
        private static Color32 _inavailableColor = new Color32(228, 67, 51, 255);

        // PORTED_RVA: 0x4cc5518
        protected override string CurrentStackId => _currentStackId;

        // PORTED_RVA: 0x4cc5520
        // PORTED_RVA: 0x4cc5968
        public void Draw(IInventoryStacksPrice price, string stackId)
        {
            if (!InitedController)
            {
                return;
            }

            _currentStackId = stackId;
            _container.Root.SetSafeActive(true);
            InventoryStackView stackView = _manager.References.InventoryStackViews[_currentStackId];
            int count = price.Stacks.First(pair => pair.Key == _currentStackId).Value.GetValue();
            _container.Icon.sprite = _manager.LoadManager.GetSprite(stackView.Sprite);
            _container.Icon.SetNativeSize();
            bool hasEnough = price.InventoriesHasEnoughStack(price.GetInventories(_manager.Player), stackId, count);
            _container.CountLabel.text = count.ToString();
            _container.CountLabel.color = hasEnough ? _availableColor : _inavailableColor;
        }

        // PORTED_RVA: 0x4cc5900
        public PriceItemController()
        {
        }
    }
}
