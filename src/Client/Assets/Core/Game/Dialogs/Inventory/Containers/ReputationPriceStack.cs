// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Containers.ReputationPriceStack
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.Containers
{
    public class ReputationPriceStack : PriceStackBase
    {
        private string _currentStackId;

        protected override string CurrentStackId
        {
            // PORTED_RVA: 0x51449c8
            get => _currentStackId;
        }

        // PORTED_RVA: 0x51449d0
        public void Draw(string stackId, string overrideSpriteId = "")
        {
            _currentStackId = stackId;
            if (string.IsNullOrEmpty(overrideSpriteId))
            {
                overrideSpriteId = _manager.References.InventoryStackViews[stackId].Sprite;
            }
            Sprite sprite = _manager.LoadManager.GetSprite(overrideSpriteId);
            _container.Root.SetSafeActive(true);
            _container.Icon.sprite = sprite;
            _container.Icon.SetNativeSize();
        }

        // PORTED_RVA: 0x5144ae4
        public ReputationPriceStack()
        {
        }
    }
}
