// PORTED_CLASS: Assets.Core.Game.Dialogs.Cats.Playpen.CatButtonsController
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.Cats.Playpen.Options;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Cats;
using Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Game.Dialogs.Cats.Playpen
{
    public class CatButtonsController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly Selection<int> _selection;
        private readonly CatInfoContainer _container;
        private readonly CatsModel _catsModel;
        private readonly CatsListDialogDescription _dialogDescription;
        private readonly IServerCommandModel _commandModel;
        private readonly CatOptionsController _optionsController;
        private SkipCatGrowUpCommand _skipCatUpgradeCommand;
        private AdsButtonController _adsButtonController;
        private SimpleCancellationToken _skipByAdsCancellationToken;

        // PORTED_RVA: 0x527d07c, 0x527d118
        public event Action KittenGrewUp;

        // PORTED_RVA: 0x527d1b4, 0x527d250
        public event Action KittenTimerSkipped;

        // PORTED_RVA: 0x527d2ec
        public CatButtonsController(
            GameManager manager,
            Selection<int> selection,
            CatInfoContainer container,
            CatsModel catsModel,
            CatsListDialogDescription dialogDescription)
        {
            _manager = manager;
            _selection = selection;
            _container = container;
            _catsModel = catsModel;
            _dialogDescription = dialogDescription;
            _commandModel = _manager.Player.ServerCommandModel;
            _optionsController = new CatOptionsController(_manager, _container.OptionsContainer, _dialogDescription);
        }

        // PORTED_RVA: 0x527d5f0
        protected override void OnActivate()
        {
            _skipByAdsCancellationToken = new SimpleCancellationToken();
            _adsButtonController = new AdsButtonController(_manager, _container.AdsButtonContainer, "skip_cat_upgrade");
            _adsButtonController.Activate();
            _optionsController.Activate();
            UpdateSkipPriceAmount();
            UpdateSkipByAdsInteractable();
            Attach();
        }

        // PORTED_RVA: 0x527de7c
        protected override void OnDeactivate()
        {
            Detach();
            _skipByAdsCancellationToken.Cancel();
            _adsButtonController.Deactivate();
            _optionsController.Deactivate();
            _manager.ModelView.DialogsModel.RemoveActionOnHiddenCurrentDialog(OnFeedDialogClosed);
            if (_skipCatUpgradeCommand != null)
            {
                _skipCatUpgradeCommand.OnCatUpgraded -= CatUpgraded;
                _skipCatUpgradeCommand = null;
            }
        }

        // PORTED_RVA: 0x527dbb0
        private void Attach()
        {
            _container.OptionsButton.onClick.AddListener(OnOptionsButtonClicked);
            _container.GrowButton.onClick.AddListener(OnGrowButtonClicked);
            _container.SkipButton.onClick.AddListener(OnSkipButtonClicked);
            _container.FeedButton.onClick.AddListener(OnFeedButtonClicked);
            _adsButtonController.Clicked += OnPressAds;
            _selection.Selected += OnCatSelected;
            _manager.ModelView.SecondsRate.OnTick += SecondsRateOnTick;
        }

        // PORTED_RVA: 0x527dfd4
        private void Detach()
        {
            _container.OptionsButton.onClick.RemoveListener(OnOptionsButtonClicked);
            _container.GrowButton.onClick.RemoveListener(OnGrowButtonClicked);
            _container.SkipButton.onClick.RemoveListener(OnSkipButtonClicked);
            _container.FeedButton.onClick.RemoveListener(OnFeedButtonClicked);
            _adsButtonController.Clicked -= OnPressAds;
            _selection.Selected -= OnCatSelected;
            _manager.ModelView.SecondsRate.OnTick -= SecondsRateOnTick;
        }

        // PORTED_RVA: 0x527e2a0
        private void OnCatSelected(Selection<int> self, int oldItem, int newItem)
        {
            UpdateSkipPriceAmount();
            UpdateSkipByAdsInteractable();
        }

        // PORTED_RVA: 0x527e2b8
        private void SecondsRateOnTick()
        {
            UpdateSkipPriceAmount();
            UpdateSkipByAdsInteractable();
        }

        // PORTED_RVA: 0x527da74
        private void UpdateSkipByAdsInteractable()
        {
            bool interactable = _manager.References.Actions.TryGetValue(_dialogDescription.CatSkipByAdsActionId, out IActionDescription action)
                && action.Check(_manager.Player);
            _adsButtonController.SetInteractable(interactable);
        }

        // PORTED_RVA: 0x527e2d0
        private void OnPressAds()
        {
            if (!_catsModel.TryGetCatByIndex(_selection.Item, out CatInventoryStackBase stack) || !(stack is KittenInventoryStack))
            {
                return;
            }

            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            SkipKittenTimerByAds(_skipByAdsCancellationToken);
        }

        // PORTED_RVA: 0x527e3b8, 0x527f36c, 0x527f724
        private async void SkipKittenTimerByAds(SimpleCancellationToken cancellationToken)
        {
            bool skipped = await _catsModel.SkipKittenGrowByAds(_dialogDescription.CatSkipByAdsActionId, _selection.Item);
            if (skipped && !cancellationToken.IsCancelled)
            {
                KittenTimerSkipped?.Invoke();
            }
        }

        // PORTED_RVA: 0x527d704
        private void UpdateSkipPriceAmount()
        {
            if (!_catsModel.TryGetCatByIndex(_selection.Item, out CatInventoryStackBase stack) || !(stack is KittenInventoryStack kittenStack))
            {
                return;
            }

            if (kittenStack.EndTs <= _manager.TsNow.Now)
            {
                return;
            }

            Arguments arguments = Arguments.GetFromPoolAndPrepare(null);
            arguments.AddDouble("value", kittenStack.EndTs - _manager.TsNow.Now);
            ISyncPrice skipPrice = _manager.Player.References.SyncPrices[_dialogDescription.CatSkipPriceId];
            int amount = (int)skipPrice.GetAmount(_manager.Player, arguments);
            arguments.Release();
            _container.SkipButtonPrice.text = amount.ToString();
        }

        // PORTED_RVA: 0x527e478
        private void OnOptionsButtonClicked()
        {
            if (_catsModel.TryGetCatByIndex(_selection.Item, out CatInventoryStackBase stack))
            {
                _optionsController.Show(stack);
            }
        }

        // PORTED_RVA: 0x527e510
        private void OnSkipButtonClicked()
        {
            if (!_catsModel.TryGetCatByIndex(_selection.Item, out CatInventoryStackBase stack) || !(stack is KittenInventoryStack kittenStack))
            {
                return;
            }

            if (kittenStack.EndTs <= _manager.TsNow.Now)
            {
                return;
            }

            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            Arguments arguments = Arguments.GetFromPoolAndPrepare(null);
            ISyncPrice skipPrice = _manager.Player.References.SyncPrices[_dialogDescription.CatSkipPriceId];
            arguments.AddDouble("value", kittenStack.EndTs - _manager.TsNow.Now);
            if (!skipPrice.Check(_manager.Player, arguments))
            {
                Dictionary<string, object> shopParams = new Dictionary<string, object>
                {
                    { "category", "money" }
                };
                _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog("shop", shopParams);
                return;
            }

            if (!_commandModel.IsEmpty)
            {
                return;
            }

            int amount = (int)skipPrice.GetAmount(_manager.Player, arguments);
            arguments.Release();
            if (amount <= 0)
            {
                _catsModel.ChangeKittenTimer(kittenStack, _manager.TsNow.Now);
                KittenTimerSkipped?.Invoke();
                return;
            }

            _skipCatUpgradeCommand = new SkipCatGrowUpCommand("skip_cat_upgrade", _manager.Player, amount, skipPrice.ResourceId, _selection.Item);
            _skipCatUpgradeCommand.OnCatUpgraded += CatUpgraded;
            _commandModel.AddAction(_skipCatUpgradeCommand);
        }

        // PORTED_RVA: 0x527eb80
        private void CatUpgraded(KittenInventoryStack stack)
        {
            if (_skipCatUpgradeCommand != null)
            {
                _skipCatUpgradeCommand.OnCatUpgraded -= CatUpgraded;
                _skipCatUpgradeCommand = null;
            }

            KittenTimerSkipped?.Invoke();
        }

        // PORTED_RVA: 0x527ec48
        private void OnGrowButtonClicked()
        {
            if (!_catsModel.TryGetCatByIndex(_selection.Item, out CatInventoryStackBase stack) || !(stack is KittenInventoryStack kittenStack))
            {
                return;
            }

            if (_manager.TsNow.Now < kittenStack.EndTs)
            {
                return;
            }

            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            _catsModel.GrowKitten(kittenStack);
            KittenGrewUp?.Invoke();
        }

        // PORTED_RVA: 0x527edec
        private void OnFeedButtonClicked()
        {
            if (!_catsModel.TryGetCatByIndex(_selection.Item, out CatInventoryStackBase stack) || !(stack is KittenInventoryStack kittenStack))
            {
                return;
            }

            if (kittenStack.EndTs <= _manager.TsNow.Now)
            {
                return;
            }

            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            Dictionary<string, object> dialogParams = new Dictionary<string, object>
            {
                { "kitten_stack", kittenStack }
            };
            _manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams("kitten_feeding_dialog", dialogParams));
            _manager.ModelView.DialogsModel.AddActionOnHiddenCurrentDialog(OnFeedDialogClosed);
            _manager.AnalyticsManager.CustomTrack(true, true, "cat_workbench", "window_open", "cats_list_dialog", 1, "kitten_feeding_dialog");
        }

        // PORTED_RVA: 0x527f160
        private void OnFeedDialogClosed(string dialogId)
        {
            _manager.ModelView.DialogsModel.RemoveActionOnHiddenCurrentDialog(OnFeedDialogClosed);
            if (_manager.ModelView.DialogsModel.PreinitializedDialogsModelView.HaveDialogQueue)
            {
                return;
            }

            Dictionary<string, object> dialogParams = new Dictionary<string, object>
            {
                { "selected_cat_index", _selection.Item }
            };
            _manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams("cats_list_dialog", dialogParams));
        }
    }
}
