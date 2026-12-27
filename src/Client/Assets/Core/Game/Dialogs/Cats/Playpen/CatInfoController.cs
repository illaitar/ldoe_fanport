// PORTED_CLASS: Assets.Core.Game.Dialogs.Cats.Playpen.CatInfoController
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Game.Battle.Cats;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Cats;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.UI.Common.TimerView;
using Assets.Core.UI.Common.TimerView.Formatters;
using Assets.Core.UI.Common.TimerView.Timers;
using I2.Loc;

namespace Assets.Core.Game.Dialogs.Cats.Playpen
{
    public class CatInfoController : BaseCoreController
    {
        private enum CatInfoButtonState
        {
            CatNotInHouse = 0,
            KittenGrowNotAvailable = 1,
            KittenGrowAvailable = 2,
            CatInHouse = 3
        }

        private readonly GameManager _manager;
        private readonly Selection<int> _selection;
        private readonly CatInfoContainer _container;
        private readonly CatsModel _catsModel;
        private readonly CatsListDialogDescription _dialogDescription;
        private CatButtonsController _buttonsController;
        private CatRewardsController _rewardsController;
        private TimerViewController _timer;
        private CatUiControllerBase _catUiPreview;

        // PORTED_RVA: 0x527f878
        public CatInfoController(
            GameManager manager,
            Selection<int> selection,
            CatPanelContainer container,
            CatsModel catsModel,
            CatsListDialogDescription dialogDescription)
        {
            _manager = manager;
            _selection = selection;
            _container = container.CatInfoContainer;
            _catsModel = catsModel;
            _dialogDescription = dialogDescription;
        }

        // PORTED_RVA: 0x527f910
        protected override void OnActivate()
        {
            _buttonsController = new CatButtonsController(_manager, _selection, _container, _catsModel, _dialogDescription);
            _buttonsController.Activate();
            Attach();
            _container.ModelRenderer.StartRender(false);
        }

        // PORTED_RVA: 0x527fb60
        public void Refresh()
        {
            DisposeRewardsController();
            DisposePreview();
            UpdateView();
            TryToInitRewardsController();
            InitPreview();
            UpdateCatStatusInfoPanelState();
        }

        // PORTED_RVA: 0x5280068
        protected override void OnDeactivate()
        {
            Detach();
            _buttonsController.Deactivate();
            DisposeTimer();
            DisposeRewardsController();
            DisposePreview();
            _container.ModelRenderer.InterruptRender();
        }

        // PORTED_RVA: 0x527f9dc
        private void Attach()
        {
            _container.RewardsInfoButton.onClick.AddListener(ShowRewardsInfoDialog);
            _catsModel.CatChanged += OnCatChanged;
            _buttonsController.KittenGrewUp += OnKittenStackChanged;
            _buttonsController.KittenTimerSkipped += OnKittenStackChanged;
        }

        // PORTED_RVA: 0x52800d0
        private void Detach()
        {
            _container.RewardsInfoButton.onClick.RemoveListener(ShowRewardsInfoDialog);
            _catsModel.CatChanged -= OnCatChanged;
            _buttonsController.KittenGrewUp -= OnKittenStackChanged;
            _buttonsController.KittenTimerSkipped -= OnKittenStackChanged;
        }

        // PORTED_RVA: 0x52802f8
        private void ShowRewardsInfoDialog()
        {
            _manager.ModelView.DialogsModel.ShowOverlayDialog(new DialogParams(_dialogDescription.RewardsInfoDialogView));
            _manager.AnalyticsManager.CustomTrack(true, true, "cat_workbench", "window_open", "cats_list_dialog", 1, _dialogDescription.RewardsInfoDialogView);
        }

        // PORTED_RVA: 0x528042c
        private void OnCatChanged(CatInventoryStackBase stack)
        {
            if (_catsModel.TryGetCatByIndex(_selection.Item, out CatInventoryStackBase selectedStack) && selectedStack == stack)
            {
                UpdateView();
            }
        }

        // PORTED_RVA: 0x52804b0
        private void OnKittenStackChanged()
        {
            UpdateView();
            UpdateCatStatusInfoPanelState();
        }

        // PORTED_RVA: 0x527fea0
        private void UpdateCatStatusInfoPanelState()
        {
            if (!_catsModel.TryGetCatByIndex(_selection.Item, out CatInventoryStackBase stack))
            {
                return;
            }

            CatInfoButtonState state;
            if (stack is CatInventoryStack catStack)
            {
                state = catStack.InHouse ? CatInfoButtonState.CatInHouse : CatInfoButtonState.CatNotInHouse;
            }
            else if (stack is KittenInventoryStack kittenStack)
            {
                state = kittenStack.EndTs <= _manager.TsNow.Now
                    ? CatInfoButtonState.KittenGrowAvailable
                    : CatInfoButtonState.KittenGrowNotAvailable;
            }
            else
            {
                state = CatInfoButtonState.CatNotInHouse;
            }

            _container.CatStatusInfoPanelState.State = (int)state;
        }

        // PORTED_RVA: 0x527fc6c
        private void TryToInitRewardsController()
        {
            if (!_catsModel.TryGetCatByIndex(_selection.Item, out CatInventoryStackBase stack))
            {
                return;
            }

            _rewardsController = new CatRewardsController(
                _manager,
                _container.RewardsList,
                stack.Data,
                (_dialogDescription.RandomRewardTooltipHeader, _dialogDescription.RandomRewardTooltipBody));
            _rewardsController.Activate();
        }

        // PORTED_RVA: 0x527fbb0
        private void DisposeRewardsController()
        {
            if (_rewardsController != null)
            {
                _rewardsController.Deactivate();
            }
        }

        // PORTED_RVA: 0x527fd88
        private void InitPreview()
        {
            if (!_catsModel.TryGetCatByIndex(_selection.Item, out CatInventoryStackBase stack))
            {
                return;
            }

            _catUiPreview = stack is KittenInventoryStack
                ? (CatUiControllerBase)CatViewHelper.CreateCatUiController<KittenUiController>(_manager, stack, _container.CatPreviewRoot)
                : CatViewHelper.CreateCatUiController<CatUiController>(_manager, stack, _container.CatPreviewRoot);
            _catUiPreview.SetSitAnimation();
        }

        // PORTED_RVA: 0x527fbc4
        private void DisposePreview()
        {
            if (_catUiPreview != null)
            {
                _catUiPreview.Dispose();
            }
        }

        // PORTED_RVA: 0x527fbdc
        private void UpdateView()
        {
            DisposeTimer();
            if (_catsModel.TryGetCatByIndex(_selection.Item, out CatInventoryStackBase stack))
            {
                InitTimer(stack);
                UpdateStaticData(stack);
                UpdateCatStatus(stack);
            }
        }

        // PORTED_RVA: 0x52807b0, 0x5280d2c
        private void UpdateStaticData(CatInventoryStackBase stack)
        {
            _container.Name.text = stack.Name;
            _container.RankState.State = _catsModel.CalculateRank(stack.Experience);
            _container.GenderState.State = stack.Gender;
            _container.ExperienceString.text = string.Format(
                LocalizationManager.GetTermTranslation(_dialogDescription.ExperienceTerm),
                stack.Experience);

            if (stack is KittenInventoryStack)
            {
                int rank = _catsModel.CalculateRank(stack.Experience);
                bool showRewardsInfo = stack.Rewards.Count < rank || stack.Rewards.Any(rewardId => string.IsNullOrEmpty(rewardId));
                _container.RewardsInfoButtonState.State = showRewardsInfo ? 1 : 0;
                _container.KittenState.State = 1;
            }
            else
            {
                _container.RewardsInfoButtonState.State = 0;
                _container.KittenState.State = 0;
            }
        }

        // PORTED_RVA: 0x528059c
        private void InitTimer(CatInventoryStackBase stack)
        {
            if (!(stack is KittenInventoryStack kittenStack))
            {
                return;
            }

            _timer = new TimerViewController(
                _manager,
                new AmountTimer(_manager.Player, new SimpleAmount(kittenStack.EndTs)),
                _container.TimerView,
                new SimpleTimerViewFormatter());
            _timer.Activate();
            _timer.Finished += OnTimerFinished;
        }

        // PORTED_RVA: 0x5280254
        private void DisposeTimer()
        {
            if (_timer == null)
            {
                return;
            }

            _timer.Finished -= OnTimerFinished;
            _timer.Deactivate();
        }

        // PORTED_RVA: 0x5280c48
        private void OnTimerFinished()
        {
            _catsModel.TryGetCatByIndex(_selection.Item, out CatInventoryStackBase stack);
            UpdateCatStatusInfoPanelState();
            UpdateCatStatus(stack);
        }

        // PORTED_RVA: 0x5280b44
        private void UpdateCatStatus(CatInventoryStackBase stack)
        {
            int state;
            if (stack is KittenInventoryStack kittenStack)
            {
                state = _catsModel.GetKittenTimeToGrow(_manager, kittenStack) <= 0.0 ? 0 : 2;
            }
            else if (stack is CatInventoryStack catStack && catStack.InHouse)
            {
                state = 1;
            }
            else
            {
                state = 2;
            }

            _container.CatState.State = state;
        }
    }
}
