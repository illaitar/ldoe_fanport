// PORTED_CLASS: Assets.Core.Game.Dialogs.EndGameShopCategoryController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Shop.Views;
using Assets.Core.Manager;
using Common.ReactCore;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class EndGameShopCategoryController : IController
    {
        private const int LockedState = 0;
        private const int UnlockedState = 1;
        private const int LockStateCount = 2;
        private readonly GameManager _manager;
        private readonly EndGameShopDialogModel _model;
        private readonly NewEndGameShopDialogContainer _view;

        // PORTED_RVA: 0x4d61f80
        public EndGameShopCategoryController(GameManager manager, EndGameShopDialogModel model, NewEndGameShopDialogContainer view)
        {
            _manager = manager;
            _model = model;
            _view = view;
        }

        // PORTED_RVA: 0x4d61fe0
        public void Activate()
        {
            _model.CategorySelection.Selected += OnCategorySelected;
        }

        // PORTED_RVA: 0x4d62084
        public void Deactivate()
        {
            _model.CategorySelection.Selected -= OnCategorySelected;
        }

        // PORTED_RVA: 0x4d62128
        private void OnCategorySelected(Selection<EndGameShopCategoryDescription> self, EndGameShopCategoryDescription oldItem, EndGameShopCategoryDescription newItem)
        {
            if (newItem == null)
            {
                return;
            }
            _model.NewItems.MarkCategoryVisited(newItem.Id);
            bool unlocked = newItem.UnlockRequirement.Check(_manager.Player, _manager.EntityContext.Arguments);
            UiToolkitViewUtils.SetStateClass(_view.BottomPanel, EndGameShopViewNames.LockClassPrefix, unlocked ? UnlockedState : LockedState, LockStateCount);
            if (!unlocked && _view.LockLabel != null)
            {
                _view.LockLabel.Term = newItem.LockTerm;
            }
            _manager.AnalyticsManager.CustomTrack(true, true, "endgame_shop", "shop_open", "shop_open", 1, newItem.Id);
        }
    }
}
