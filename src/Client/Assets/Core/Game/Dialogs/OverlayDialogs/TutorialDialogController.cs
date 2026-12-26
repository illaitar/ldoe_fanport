// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.TutorialDialogController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Dialogs.OverlayDialogs.TutorialDialog;
using Client.Game.Dialogs.OverlayDialogs.TutorialDialog;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using UnityEngine;
using Utils;

namespace Assets.Core.Game.Dialogs.OverlayDialogs
{
    [RequireComponent(typeof(TutorialDialogContainer))]
    public sealed class TutorialDialogController : ModalDialogController
    {
        private const string THREE_IMAGE = "three_image";
        private const string EQUIPMENT_SET = "equipment_set";
        private const string POSSIBLE_ITEMS = "possible_items";

        [SerializeField]
        private TutorialDialogContainer _container;

        private readonly Selection<ITutorialSubDialogPageDescription> _pageSelection = new Selection<ITutorialSubDialogPageDescription>();
        private SimpleCancellationToken _animationCancellationToken = new SimpleCancellationToken();
        private TutorialSubDialogDescription _description;
        private TutorialDialogPageController _pageController;
        private ThreePictureTutorialSubDialogController _threeImageSubDialogController;
        private RewardsSetTutorialSubDialogController _rewardsSetSubDialogController;
        private PossibleItemsTutorialSubDialogPageController _possibleItemsSubDialogPageController;
        private readonly Dictionary<string, ITutorialSubDialogController> _typeControllerDescription = new Dictionary<string, ITutorialSubDialogController>();
        private string _contentView;
        private string _analyticsCategory;
        private string _analyticsAction;

        // PORTED_RVA: 0x4f1c874
        protected override void OnShow()
        {
            var delay = GetParam<int>("close_button_interactable_delay");
            _container.CloseButtonsInteractableState.State = delay <= 1 ? 1 : 0;
            if (delay > 1)
            {
                UpdateTimerAmount(delay);
                _animationCancellationToken = new SimpleCancellationToken();
                SetCloseButtonsInteractableWithDelay(delay, _animationCancellationToken);
            }

            _contentView = GetParam<string>("content_view");
            var contentView = _manager.References.ContentViews["tutorial_dialog"];
            _description = new TutorialSubDialogDescription(contentView.ParamsNode.GetNode(_contentView));
            _container.HeaderCaption.SetText(LocalizationManager.GetTermTranslation(_description.DialogHeader));
            _analyticsCategory = GetParam("analytics_category", "window_none_source");
            _analyticsAction = GetParam("analytics_action", "window_open");
            _pageController = new TutorialDialogPageController(_manager, _container, _pageSelection, _description, BackgroundButton, _contentView);
            _pageController.Activate();

            var firstPage = _description.Pages.First();
            _pageSelection.Item = firstPage;
            GetOrCreateController(firstPage.Type).Show(firstPage, _analyticsCategory, _analyticsAction, _contentView);
            _pageSelection.Selected += OnPageSelected;
        }

        // PORTED_RVA: 0x4f1d3fc
        protected override void OnHide()
        {
            _pageSelection.Selected -= OnPageSelected;
            base.OnHide();
            _animationCancellationToken.Cancel();
            DisposeControllers();
            LdoePlayerPrefs.SetInt("tutorial_dialog_" + _contentView + "_showed", 1);
        }

        // PORTED_RVA: 0x4f1d614
        protected override void OnDispose()
        {
            base.OnDispose();
            _animationCancellationToken.Cancel();
            DisposeControllers();
        }

        // PORTED_RVA: 0x4f1d53c
        private void DisposeControllers()
        {
            _pageController?.Deactivate();
            _pageController = null;
            _threeImageSubDialogController?.Deactivate();
            _threeImageSubDialogController = null;
            _rewardsSetSubDialogController?.Deactivate();
            _rewardsSetSubDialogController = null;
            _possibleItemsSubDialogPageController?.Deactivate();
            _possibleItemsSubDialogPageController = null;
            _typeControllerDescription.Clear();
        }

        // PORTED_RVA: 0x4f1d644
        private void OnPageSelected(Selection<ITutorialSubDialogPageDescription> self, ITutorialSubDialogPageDescription olditem, ITutorialSubDialogPageDescription newitem)
        {
            if (olditem != null)
            {
                GetOrCreateController(olditem.Type).Hide();
            }

            if (newitem != null)
            {
                GetOrCreateController(newitem.Type).Show(newitem, _analyticsCategory, _analyticsAction, _contentView);
            }
        }

        // PORTED_RVA: 0x4f1d2bc
        private ITutorialSubDialogController GetOrCreateController(string type)
        {
            if (_typeControllerDescription.TryGetValue(type, out var controller))
            {
                return controller;
            }

            controller = type switch
            {
                THREE_IMAGE => CreateThreeImageController(),
                EQUIPMENT_SET => CreateRewardsSetController(),
                POSSIBLE_ITEMS => CreatePossibleItemsController(),
                _ => null
            };
            _typeControllerDescription[type] = controller;
            return controller;
        }

        // PORTED_RVA: 0x4f1d870
        private ITutorialSubDialogController CreateThreeImageController()
        {
            _threeImageSubDialogController = new ThreePictureTutorialSubDialogController(_manager, _container.ThreePictureTutorialSubDialogView);
            _threeImageSubDialogController.Activate();
            return _threeImageSubDialogController;
        }

        // PORTED_RVA: 0x4f1d90c
        private ITutorialSubDialogController CreateRewardsSetController()
        {
            _rewardsSetSubDialogController = new RewardsSetTutorialSubDialogController(_manager, _container.RewardsSetTutorialSubDialogView);
            _rewardsSetSubDialogController.Activate();
            return _rewardsSetSubDialogController;
        }

        // PORTED_RVA: 0x4f1d9a8
        private ITutorialSubDialogController CreatePossibleItemsController()
        {
            _possibleItemsSubDialogPageController = new PossibleItemsTutorialSubDialogPageController(
                _manager,
                _container.PossibleItemsTutorialSubDialogView,
                GetParam<ICollection<object>>("additional_params"));
            _possibleItemsSubDialogPageController.Activate();
            return _possibleItemsSubDialogPageController;
        }

        // PORTED_RVA: 0x4f1d040
        private async void SetCloseButtonsInteractableWithDelay(int delayMilliseconds, SimpleCancellationToken cancellationToken)
        {
            var leftMilliseconds = delayMilliseconds;
            UpdateTimerAmount(leftMilliseconds);
            while (leftMilliseconds > 0)
            {
                await Task.Delay(250);
                if (cancellationToken.IsCancelled)
                {
                    return;
                }

                leftMilliseconds -= 250;
                UpdateTimerAmount(leftMilliseconds);
            }

            if (!cancellationToken.IsCancelled)
            {
                _container.CloseButtonsInteractableState.State = 1;
            }
        }

        // PORTED_RVA: 0x4f1cdd4
        private void UpdateTimerAmount(int timeLeftMilliseconds)
        {
            _container.InteractableDelayTimerAmount.text = string.Format(
                $"{(int)(timeLeftMilliseconds * 0.001f)}{LocalizationManager.GetTermTranslation("time_seconds")}",
                string.Empty,
                string.Empty,
                string.Empty,
                string.Empty);
        }

        // PORTED_RVA: 0x4f1da8c
        protected override void OnNativeReturn()
        {
            if (IsShow)
            {
                Hide();
            }
        }

        // PORTED_RVA: 0x4f1da94
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x4f1db28
        public TutorialDialogController()
        {
        }
    }
}
