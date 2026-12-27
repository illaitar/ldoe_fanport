// PORTED_CLASS: Assets.Core.Game.Dialogs.Cats.Feeding.KittenFeedingDialog
using System.Collections.Generic;
using System.Threading;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Game.Dialogs.OverlayDialogs.WarningWithCheckbox;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Cats;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.UI.Common.TimerView;
using Assets.Core.UI.Common.TimerView.Formatters;
using Assets.Core.UI.Common.TimerView.Timers;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using Models.Unit;
using UnityEngine;
using Utils;

namespace Assets.Core.Game.Dialogs.Cats.Feeding
{
    public class KittenFeedingDialog : DialogController
    {
        public InventoryUiController InventoryUiController;
        private KittenFeedingDialogContainer _container;
        private InventoryButtonsHandler _buttonsHandler;
        private KittenInventoryStack _kittenStack;
        private TimerViewController _timer;
        private CatsModel _catsModel;
        private readonly List<IInventories> _attachedInventories = new List<IInventories>();

        // PORTED_RVA: 0x528b68c
        public override string DialogId => "kitten_feeding_dialog";

        // PORTED_RVA: 0x528b6cc
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x528b6d0
        protected override void OnDispose()
        {
            InnerDispose();
        }

        // PORTED_RVA: 0x528b6d4
        private void InnerDispose()
        {
            Detach();
            DisposeTimer();
            _kittenStack = null;
            if (_container != null)
            {
                _container.StackDropController.Dispose();
                _container.StackDropController.OnDropStack -= OnDropStack;
            }

            _buttonsHandler?.Dispose();
            _buttonsHandler = null;
            _container = null;
        }

        // PORTED_RVA: 0x528bcc4
        protected override void OnShow()
        {
            _container = InventoryUiController.Container.Get<KittenFeedingDialogContainer>("kitten_feeding_dialog");
            _container.Root.SetSafeActive(true);
            InventoryDialogOnShow(InventoryUiController);
            _buttonsHandler = new InventoryButtonsHandler(Manager, DialogsController.SceneController, InventoryUiController);
            _kittenStack = GetParam<KittenInventoryStack>("kitten_stack");
            _catsModel = Manager.Player.CatsModel;
            _container.StackDropController.Init(Manager, InventoryUiController, new List<string>(_catsModel.GetKittenFeedStacks().Keys));
            _container.StackDropController.OnDropStack += OnDropStack;
            UpdateKittenView();
            UpdateFeedImages();
            UpdateAutofillButtons();
            Attach();
        }

        // PORTED_RVA: 0x528caf4
        protected override void OnHide()
        {
            Detach();
            _container.Root.SetSafeActive(false);
            InventoryDialogOnHide(InventoryUiController);
            InnerDispose();
        }

        // PORTED_RVA: 0x528c4dc
        private void Attach()
        {
            _container.InfoButton.onClick.AddListener(ShowInfoDialog);
            InventoryUiController.Container.CloseButton.onClick.AddListener(OnNativeReturn);
            _container.AutoFillButton.onClick.AddListener(AutoFillButtonClicked);
            _kittenStack.Changed += OnStackChanged;
            foreach (CommonInventoriesContext context in _catsModel.GetAutofillInventoriesGetter().GetInventories(Manager.Player))
            {
                IInventories inventories = context.Inventories;
                inventories.InventoryChanged += OnInventoryChanged;
                _attachedInventories.Add(inventories);
            }
        }

        // PORTED_RVA: 0x528b820
        private void Detach()
        {
            InventoryUiController.Container.CloseButton.onClick.RemoveListener(OnNativeReturn);
            if (_container != null)
            {
                _container.AutoFillButton.onClick.RemoveListener(AutoFillButtonClicked);
                _container.InfoButton.onClick.RemoveListener(ShowInfoDialog);
            }

            if (_kittenStack != null)
            {
                _kittenStack.Changed -= OnStackChanged;
            }

            foreach (IInventories inventories in _attachedInventories)
            {
                inventories.InventoryChanged -= OnInventoryChanged;
            }

            _attachedInventories.Clear();
        }

        // PORTED_RVA: 0x528cb38
        private void ShowInfoDialog()
        {
            Manager.ModelView.DialogsModel.ShowOverlayDialog(new DialogParams("kitten_food_info_dialog"));
        }

        // PORTED_RVA: 0x528cc00
        private void OnInventoryChanged(IInventories inventories)
        {
            UpdateAutofillButtons();
        }

        // PORTED_RVA: 0x528c49c
        private void UpdateAutofillButtons()
        {
            _container.AutoFillButton.interactable = _catsModel.HasNeededFeedKittenStacks();
        }

        // PORTED_RVA: 0x528cc04
        private void AutoFillButtonClicked()
        {
            AutoFillFeedStacks();
        }

        // PORTED_RVA: 0x528cc08, 0x528d000, 0x528d008, 0x528d020, 0x528da10
        private async IAwaiter<Unit> AutoFillFeedStacks()
        {
            if (!LdoePlayerPrefs.HasKey("autofilling_feed_cats_notify"))
            {
                CancellationToken token = _container.destroyCancellationToken;
                WarningWithCheckboxDialog notifyDialog = Manager.ModelView.DialogsModel.OverlayDialogs.Get<WarningWithCheckboxDialog>("event_reputation_autofill_notify");
                await AsyncExtensions.WaitForConditionAsync(() => !notifyDialog.IsShow && !notifyDialog.IsAnimate);
                if (token.IsCancellationRequested)
                {
                    return Unit.unit;
                }

                notifyDialog.SetupParams(new Dictionary<string, object>
                {
                    { "description", DialogDescription.Params.GetString("warning_description_id", "") }
                });
                notifyDialog.Show();
                (bool confirmed, bool doNotShowAgain) = await notifyDialog.WaitAnswerWithAdditionalResult();
                if (token.IsCancellationRequested || !confirmed)
                {
                    return Unit.unit;
                }

                if (doNotShowAgain)
                {
                    LdoePlayerPrefs.SetInt("autofilling_feed_cats_notify", 1);
                }
            }

            _catsModel.AutoFillFeedStacks(_kittenStack);
            return Unit.unit;
        }

        // PORTED_RVA: 0x528ccd4
        private void OnStackChanged(IInventoryStack stack)
        {
            UpdateKittenView();
        }

        // PORTED_RVA: 0x528c268
        private void UpdateFeedImages()
        {
            var stackViews = Manager.References.InventoryStackViews;
            List<string> feedIds = new List<string>(_catsModel.GetKittenFeedStacks().Keys);
            int i = 0;
            for (; i < _container.FeedImageList.Count && i < feedIds.Count; i++)
            {
                _container.FeedImageList[i].sprite = Manager.LoadManager.GetSprite(stackViews[feedIds[i]].Sprite);
                _container.FeedImageList[i].gameObject.SetSafeActive(true);
            }

            for (; i < _container.FeedImageList.Count; i++)
            {
                _container.FeedImageList[i].gameObject.SetSafeActive(false);
            }
        }

        // PORTED_RVA: 0x528bf88
        private void UpdateKittenView()
        {
            DisposeTimer();
            InitTimer();
            bool canFeed = _catsModel.CanFeedKitten(_kittenStack);
            _container.Name.text = _kittenStack.Name;
            CatIconInfo icon = _catsModel.GetIcon(Manager, _kittenStack.Data, true);
            _container.KittenImage.sprite = icon.Icon;
            _container.KittenColor.sprite = icon.ColorIcon;
            _container.RankState.State = _catsModel.CalculateRank(_kittenStack.Experience);
            _container.GenderState.State = (int)_kittenStack.Gender;
            string experienceTerm = LocalizationManager.GetTermTranslation(DialogDescription.Params.GetString("experience_term", ""), true);
            _container.ExperienceText.text = string.Format(experienceTerm, _kittenStack.Experience);
            _container.GrowState.State = canFeed ? 0 : 1;
            _container.AutoFillButton.gameObject.SetSafeActive(canFeed);
            _container.TimerState.State = canFeed ? 0 : 1;
        }

        // PORTED_RVA: 0x528ce90
        private void OnDropStack(IInventoryCell cell)
        {
            _catsModel.FeedKitten(_kittenStack, cell.Stack);
        }

        // PORTED_RVA: 0x528ccd8
        private void InitTimer()
        {
            _timer = new TimerViewController(
                Manager,
                new AmountTimer(Manager.Player, new SimpleAmount(_kittenStack.EndTs)),
                _container.TimerView,
                new SimpleTimerViewFormatter());
            _timer.Activate();
            _timer.Finished += OnTimerFinished;
        }

        // PORTED_RVA: 0x528bc20
        private void DisposeTimer()
        {
            if (_timer == null)
            {
                return;
            }

            _timer.Finished -= OnTimerFinished;
            _timer.Deactivate();
        }

        // PORTED_RVA: 0x528cf54
        private void OnTimerFinished()
        {
            UpdateKittenView();
        }

        // PORTED_RVA: 0x528cf58
        protected override GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x528cf70
        protected override void OnNativeReturn()
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            DialogsController.HideDialog();
        }

        // PORTED_RVA: 0x528cf78
        public KittenFeedingDialog()
        {
        }
    }
}
