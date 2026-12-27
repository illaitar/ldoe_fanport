// PORTED_CLASS: Assets.Core.Game.Dialogs.Cats.Crossbreeding.CrossbreedingCatsDialog
using System.Threading;
using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs.Cats.Playpen;
using Assets.Core.Game.Dialogs.Inventory.CatHouse;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Cats;
using Assets.Core.Models.Dialogs;
using Assets.Core.Models.InventoryModels.InventoryStack;
using UnityEngine;
using Utils;

namespace Assets.Core.Game.Dialogs.Cats.Crossbreeding
{
    public class CrossbreedingCatsDialog : DialogController
    {
        [SerializeField]
        public CrossbreedingCatsDialogContainer _container;

        private CatsModel _catsModel;
        private CrossbreedingCatsDescription _dialogDescription;
        private readonly Selection<int> _maleSelection = new Selection<int>();
        private readonly Selection<int> _femaleSelection = new Selection<int>();
        private CrossbreedingCatController _maleCatController;
        private CrossbreedingCatController _femaleCatController;
        private CatCurtainPanelController _catCurtainPanelController;
        private CrossbreedingTogglesController _crossbreedingTogglesController;
        private CancellationTokenSource _cancellationToken = new CancellationTokenSource();

        private const string CurtainPanelDialogId = "crossbreeding_cats_curtain_dialog";

        // PORTED_RVA: 0x528fa80
        public override string DialogId => "crossbreeding_cats_dialog";

        // PORTED_RVA: 0x5290ab4
        public CrossbreedingCatsDialog()
        {
        }

        // PORTED_RVA: 0x528fac0
        protected override void OnInit()
        {
            _dialogDescription = new CrossbreedingCatsDescription(DialogDescription.Params);
            _catsModel = Manager.Player.CatsModel;
            _maleSelection.Item = -1;
            _femaleSelection.Item = -1;
            InitControllers();
            UpdateRewardsButton();
            Attach();
        }

        // PORTED_RVA: 0x52900e0
        protected override void OnDispose()
        {
            InnerDispose();
        }

        // PORTED_RVA: 0x5290110
        protected override void OnShow()
        {
            TryToShowTutorialDialog();
            Manager.AnalyticsManager.CustomTrack(true, true, "cat_workbench", "window_open", DialogId, 1, string.Empty);
        }

        // PORTED_RVA: 0x52901d4, 0x52914e0, 0x5291768
        private async void TryToShowTutorialDialog()
        {
            if (LdoePlayerPrefs.GetInt("crossbreeding_cats_first_open_show_tutorial_dialog", 0) == 1)
            {
                return;
            }

            LdoePlayerPrefs.SetInt("crossbreeding_cats_first_open_show_tutorial_dialog", 1);
            await System.Threading.Tasks.Task.Yield();
            ShowTutorialDialog();
        }

        // PORTED_RVA: 0x529027c
        protected override void OnHide()
        {
            InnerDispose();
        }

        // PORTED_RVA: 0x52900f8
        private void InnerDispose()
        {
            Detach();
            DisposeControllers();
        }

        // PORTED_RVA: 0x528fbb0
        private void InitControllers()
        {
            CreateCatCurtainPanel();
            _maleCatController = new CrossbreedingCatController(
                Manager,
                _maleSelection,
                ShowCurtainPanel,
                _dialogDescription,
                _container.MaleCatContainer,
                0);
            _femaleCatController = new CrossbreedingCatController(
                Manager,
                _femaleSelection,
                ShowCurtainPanel,
                _dialogDescription,
                _container.FemaleCatContainer,
                1);
            _maleCatController.Activate();
            _femaleCatController.Activate();
            _maleCatController.SetSelectionInteractable(false);
            _femaleCatController.SetSelectionInteractable(false);
            _crossbreedingTogglesController = new CrossbreedingTogglesController(
                Manager,
                _maleSelection,
                _femaleSelection,
                _dialogDescription,
                _container.BreedingCatContainer);
            _crossbreedingTogglesController.Activate();
        }

        // PORTED_RVA: 0x529054c, 0x5290b98, 0x52914d4
        private async void CreateCatCurtainPanel()
        {
            CatsDisplaySettings displaySettings = new CatsDisplaySettings
            {
                CatsFilter = new CatListFilter
                {
                    GenderFilter = CatListFilter.CatGenderFilter.All,
                    ShowKittens = false,
                    ShowInHouse = false
                },
                HideIfNoStack = true,
                DontSelectInHouse = true,
                DontSelectCurrent = true,
                ExperienceTerm = _dialogDescription.ExperienceTerm,
                RandomRewardTooltipHeader = _dialogDescription.RandomRewardTooltipHeader,
                RandomRewardTooltipBody = _dialogDescription.RandomRewardTooltipBody,
                HideRankTexts = true
            };

            DialogDescription curtainDialogDesc = Manager.References.GetDialogDescription(CurtainPanelDialogId);
            var loader = Manager.LoadManager.GetLoader(LoaderType.Dialogs);
            GameObject prefab = await loader.GetAsync<GameObject>(curtainDialogDesc.PathBundle);
            if (_cancellationToken.IsCancellationRequested)
            {
                Manager.LoadManager.GetLoader(LoaderType.Dialogs).ReleaseAsset(curtainDialogDesc.PathBundle, true);
                return;
            }

            GameObject[] instances = await UnityEngine.Object.InstantiateAsync(
                prefab,
                new InstantiateParameters { parent = _container.CurtainPanelPlaceholder },
                _cancellationToken.Token);
            CatCurtainPanelContainer panelContainer = instances[0].GetComponent<CatCurtainPanelContainer>();
            _catCurtainPanelController = new CatCurtainPanelController(
                Manager,
                panelContainer,
                displaySettings,
                _dialogDescription.ChooseCatTerm,
                OnAddCat);
            _catCurtainPanelController.Activate();
            _catCurtainPanelController.SortCatsList(
                _dialogDescription.CatCurtainPanelSortRule.SortId,
                _dialogDescription.CatCurtainPanelSortRule.IsAscending,
                _dialogDescription.CatCurtainPanelSortRule.LabelTerm);
            _catCurtainPanelController.Hide();
            _maleCatController.SetSelectionInteractable(true);
            _femaleCatController.SetSelectionInteractable(true);
        }

        // PORTED_RVA: 0x52904fc
        private void DisposeControllers()
        {
            if (_catCurtainPanelController != null)
            {
                _catCurtainPanelController.Deactivate();
            }

            _maleCatController.Deactivate();
            _femaleCatController.Deactivate();
            _crossbreedingTogglesController.Deactivate();
        }

        // PORTED_RVA: 0x528fe78
        private void Attach()
        {
            _container.CloseButton.onClick.AddListener(CloseDialog);
            _container.RewardsInfoButton.onClick.AddListener(ShowRewardsInfoDialog);
            _container.ShopButton.onClick.AddListener(OnShopButtonClicked);
            _maleSelection.Selected += OnMaleCatChanged;
            _femaleSelection.Selected += OnFemaleCatChanged;
            _container.InfoButton.onClick.AddListener(ShowTutorialDialog);
        }

        // PORTED_RVA: 0x5290294
        private void Detach()
        {
            _container.CloseButton.onClick.RemoveListener(CloseDialog);
            _container.RewardsInfoButton.onClick.RemoveListener(ShowRewardsInfoDialog);
            _container.ShopButton.onClick.RemoveListener(OnShopButtonClicked);
            _maleSelection.Selected -= OnMaleCatChanged;
            _femaleSelection.Selected -= OnFemaleCatChanged;
            _container.InfoButton.onClick.RemoveListener(ShowTutorialDialog);
        }

        // PORTED_RVA: 0x5290720
        private void ShowCurtainPanel(CurtainPanelShowModel curtainPanelShowData)
        {
            _catCurtainPanelController.Show(curtainPanelShowData);
        }

        // PORTED_RVA: 0x5290738
        private void ShowTutorialDialog()
        {
            if (string.IsNullOrEmpty(_dialogDescription.TutorialId))
            {
                return;
            }

            InitInfoForDialog(_container.InfoButton, Manager.References.GetInfoDialogDescription(DialogDescription.InfoDialogId));
            TryOpenInfoForDialog();
        }

        // PORTED_RVA: 0x52907d8
        private void OnFemaleCatChanged(Selection<int> self, int oldItem, int newItem)
        {
            UpdateRewardsButton();
        }

        // PORTED_RVA: 0x52907dc
        private void OnMaleCatChanged(Selection<int> self, int oldItem, int newItem)
        {
            UpdateRewardsButton();
        }

        // PORTED_RVA: 0x528fdd0
        private void UpdateRewardsButton()
        {
            bool hasMale = _catsModel.TryGetCatByIndex(_maleSelection.Item, out _);
            bool hasFemale = _catsModel.TryGetCatByIndex(_femaleSelection.Item, out _);
            _container.RewardsInfoButton.interactable = hasMale || hasFemale;
        }

        // PORTED_RVA: 0x52907e0
        private void OnShopButtonClicked()
        {
            System.Collections.Generic.Dictionary<string, object> shopParams = new System.Collections.Generic.Dictionary<string, object>
            {
                { "category", _dialogDescription.ShopCategory }
            };
            Manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog("shop", shopParams);
        }

        // PORTED_RVA: 0x52908dc
        private void ShowRewardsInfoDialog()
        {
            Manager.ModelView.DialogsModel.ShowOverlayDialog(new DialogParams(_dialogDescription.RewardsInfoDialogView));
            Manager.AnalyticsManager.CustomTrack(true, true, "cat_workbench", "window_open", DialogId, 1, _dialogDescription.RewardsInfoDialogView);
        }

        // PORTED_RVA: 0x5290a10
        private void OnAddCat(int catIndex)
        {
            CatInventoryStackBase cat = _catsModel.GetCat(catIndex);
            if (cat.Gender == 0)
            {
                _maleSelection.Item = catIndex;
            }
            else
            {
                _femaleSelection.Item = catIndex;
            }
        }

        // PORTED_RVA: 0x5290a94
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x5290a9c
        protected override GameObject GetRoot()
        {
            return _container.Root;
        }
    }
}
