// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.DeathScreen.DeathScreenItemsScrollController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.Shop.RewardInfo.ShopInboxRewardInfoBuilders;
using Assets.Core.Models.Cats;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.InventoryModels.InventoryStack.View;

namespace Assets.Core.Game.Battle.Gui.MainUI.DeathScreen
{
    public class DeathScreenItemsScrollController : global::Assets.Core.Any.ShowHideBaseCoreController
    {
        private readonly global::Assets.Core.Manager.GameManager _manager;
        private readonly global::Assets.Core.Game.Battle.Gui.MainUI.DeathScreen.DeathScreenItemsScrollAdapter _adapter;
        private readonly global::Assets.Core.Models.Characters.CharacterModel _playerCharacter;
        private readonly global::Assets.Core.Game.Battle.Gui.MainUI.DeathScreen.DeathScreenContainer _container;

        // PORTED_RVA: 0x4cecbb0
        public DeathScreenItemsScrollController(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.Gui.MainUI.DeathScreen.DeathScreenItemsScrollAdapter adapter, global::Assets.Core.Models.Characters.CharacterModel playerCharacter, global::Assets.Core.Game.Battle.Gui.MainUI.DeathScreen.DeathScreenContainer container)
        {
            _manager = manager;
            _adapter = adapter;
            _playerCharacter = playerCharacter;
            _container = container;
        }

        // PORTED_RVA: 0x4cf08b4
        protected override void OnActivate()
        {
        }

        // PORTED_RVA: 0x4cf08b8
        protected override void OnShow()
        {
            List<SingleRewardInfo> items = CollectItems();
            _adapter.SetItems(_manager, items);
            _container.SetScrollState(items.Count > 9);
        }

        // PORTED_RVA: 0x4cf09d8
        protected override void OnHide()
        {
            _adapter.Clear();
        }

        // PORTED_RVA: 0x4cf09ec
        protected override void OnDeactivate()
        {
            _adapter.Clear();
        }

        // PORTED_RVA: 0x4cf0930
        private global::System.Collections.Generic.List<global::Assets.Core.Game.Shop.RewardInfo.SingleRewardInfo> CollectItems()
        {
            List<SingleRewardInfo> items = new List<SingleRewardInfo>();
            CollectFromInventories(items, _playerCharacter.Equip);
            CollectFromInventories(items, _playerCharacter.Inventories);
            return items;
        }

        // PORTED_RVA: 0x4cf0a00
        private void CollectFromInventories(global::System.Collections.Generic.List<global::Assets.Core.Game.Shop.RewardInfo.SingleRewardInfo> items, global::Assets.Core.Models.InventoryModels.IInventories inventories)
        {
            foreach (IInventoryCell cell in inventories.Cells)
            {
                if (!cell.IsEmpty())
                {
                    items.Add(BuildRewardInfo(cell.Stack));
                }
            }
        }

        // PORTED_RVA: 0x4cf0e8c
        private global::Assets.Core.Game.Shop.RewardInfo.SingleRewardInfo BuildRewardInfo(global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack)
        {
            InventoryStackView view = _manager.References.InventoryStackViews[stack.Id];
            SingleRewardInfo info = new SingleRewardInfo(stack.Id, view.Sprite, stack.GetAmount(), view.Name, view.Description);
            info.SetInventoryStack(stack);
            info.SetRank(SingleRewardBuilderHelper.CalculateRank(_manager, stack.Id));
            if (stack is WeaponInventoryStack weaponStack)
            {
                info.SetWeaponDots(false, WeaponStackSlotsHelper.GetSlotsInfo(_manager.References, weaponStack));
            }
            if (stack is KittenBoxInventoryStack kittenStack)
            {
                info.SetCatRank(CatsHelper.FormatRankRange(_manager.References.CatsDescription, kittenStack.GenerationDataKey, _manager.Player));
            }
            return info;
        }
    }
}
