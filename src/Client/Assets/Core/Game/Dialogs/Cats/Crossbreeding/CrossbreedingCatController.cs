// PORTED_CLASS: Assets.Core.Game.Dialogs.Cats.Crossbreeding.CrossbreedingCatController
using System;
using System.Threading;
using Assets.Core.Any;
using Assets.Core.Game.Battle.Cats;
using Assets.Core.Game.Dialogs.Cats.Playpen;
using Assets.Core.Game.Dialogs.Inventory.CatHouse;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.Cats;
using Assets.Core.Models.InventoryModels.InventoryStack;
using I2.Loc;

namespace Assets.Core.Game.Dialogs.Cats.Crossbreeding
{
    public class CrossbreedingCatController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly Selection<int> _catSelection;
        private readonly CrossbreedingCatsDescription _dialogDescription;
        private readonly CrossbreedingCatContainer _container;
        private readonly int _genderIndex;
        private readonly CatsModel _catsModel;
        private CatRewardsController _rewardsController;
        private CatUiControllerBase _catUiPreview;
        private Action<CurtainPanelShowModel> _curtainPanelActivate;
        private CancellationTokenSource _previewCts;

        // PORTED_RVA: 0x528e46c
        public CrossbreedingCatController(
            GameManager manager,
            Selection<int> catSelection,
            Action<CurtainPanelShowModel> curtainPanelActivationAction,
            CrossbreedingCatsDescription dialogDescription,
            CrossbreedingCatContainer container,
            int genderIndex)
        {
            _manager = manager;
            _catSelection = catSelection;
            _curtainPanelActivate = curtainPanelActivationAction;
            _dialogDescription = dialogDescription;
            _container = container;
            _genderIndex = genderIndex;
            _catsModel = _manager.Player.CatsModel;
        }

        // PORTED_RVA: 0x528e53c
        protected override void OnActivate()
        {
            UpdatePanelState();
            UpdateCat(_catSelection.Item);
            Attach();
            _container.ModelRenderer.StartRender(false);
        }

        // PORTED_RVA: 0x528e948
        protected override void OnDeactivate()
        {
            Detach();
            DisposeRewardsController();
            DisposePreview();
            CancelPreviewLoading();
            _container.ModelRenderer.InterruptRender();
        }

        // PORTED_RVA: 0x528e73c
        private void Attach()
        {
            _catsModel.CatAdded += OnCatAdded;
            _catsModel.CatRemoved += OnCatRemoved;
            _container.SelectCatButton.onClick.AddListener(OnSelectCatButtonClicked);
            _container.ChangeCatButton.onClick.AddListener(OnSelectCatButtonClicked);
            _catSelection.Selected += OnCatSelected;
        }

        // PORTED_RVA: 0x528e998
        private void Detach()
        {
            _catsModel.CatAdded -= OnCatAdded;
            _catsModel.CatRemoved -= OnCatRemoved;
            _container.SelectCatButton.onClick.RemoveListener(OnSelectCatButtonClicked);
            _container.ChangeCatButton.onClick.RemoveListener(OnSelectCatButtonClicked);
            _catSelection.Selected -= OnCatSelected;
        }

        // PORTED_RVA: 0x528ed6c
        private void OnCatAdded((int, CatInventoryStackBase) catStackData)
        {
            UpdatePanelState();
        }

        // PORTED_RVA: 0x528ed70
        private void OnCatRemoved(CatInventoryStackBase stack)
        {
            UpdatePanelState();
        }

        // PORTED_RVA: 0x528ed24
        private void CancelPreviewLoading()
        {
            if (_previewCts == null)
            {
                return;
            }

            _previewCts.Cancel();
            _previewCts.Dispose();
            _previewCts = null;
        }

        // PORTED_RVA: 0x528ed74
        public void SetSelectionInteractable(bool interactable)
        {
            _container.SelectCatButton.interactable = interactable;
            _container.ChangeCatButton.interactable = interactable;
        }

        // PORTED_RVA: 0x528edc8
        private void OnSelectCatButtonClicked()
        {
            CatListFilter filter = new CatListFilter
            {
                GenderFilter = _genderIndex == 0 ? CatListFilter.CatGenderFilter.Male : CatListFilter.CatGenderFilter.Female,
                ShowKittens = false,
                ShowInHouse = true
            };

            IconState iconState;
            string labelTerm;
            if (_genderIndex == 0)
            {
                iconState = IconState.Man;
                labelTerm = _dialogDescription.CurtainPanelChooseMaleHeaderTerm;
            }
            else
            {
                iconState = IconState.Woman;
                labelTerm = _dialogDescription.CurtainPanelChooseFemaleHeaderTerm;
            }

            CurtainPanelShowModel model = new CurtainPanelShowModel(iconState, labelTerm, _catSelection.Item, filter, _genderIndex);
            _curtainPanelActivate?.Invoke(model);
        }

        // PORTED_RVA: 0x528ef50
        private void OnCatSelected(Selection<int> self, int oldItem, int newItem)
        {
            UpdatePanelState();
            UpdateCat(newItem);
        }

        // PORTED_RVA: 0x528e644
        private void UpdateCat(int catIndex)
        {
            DisposeRewardsController();
            DisposePreview();
            CancelPreviewLoading();
            if (_catsModel.TryGetCatByIndex(catIndex, out CatInventoryStackBase catStack))
            {
                InitRewardsController(catStack);
                UpdateStaticData(catStack);
                _previewCts = new CancellationTokenSource();
                InitPreview(catStack, _previewCts.Token);
            }
        }

        // PORTED_RVA: 0x528f210, 0x528f2e8, 0x528f590
        private async void InitPreview(CatInventoryStackBase catStack, CancellationToken cancellationToken)
        {
            _catUiPreview = await CatViewHelper.CreateCatUiControllerAsync<CatUiController>(_manager, catStack, _container.CatPreviewRoot);
            if (!cancellationToken.IsCancellationRequested)
            {
                _catUiPreview.SetSitAnimation();
            }
            else
            {
                _catUiPreview?.Dispose();
            }
        }

        // PORTED_RVA: 0x528ed0c
        private void DisposePreview()
        {
            if (_catUiPreview != null)
            {
                _catUiPreview.Dispose();
            }
        }

        // PORTED_RVA: 0x528ef78
        private void InitRewardsController(CatInventoryStackBase catStack)
        {
            _rewardsController = new CatRewardsController(
                _manager,
                _container.RewardsList,
                catStack.Data,
                (string.Empty, string.Empty),
                null,
                true);
            _rewardsController.Activate();
        }

        // PORTED_RVA: 0x528eba4
        private void DisposeRewardsController()
        {
            foreach (var rewardItem in _container.RewardsList)
            {
                rewardItem.RewardRankActiveState.State = 1;
            }

            if (_rewardsController != null)
            {
                _rewardsController.Deactivate();
            }
        }

        // PORTED_RVA: 0x528f070
        private void UpdateStaticData(CatInventoryStackBase catStack)
        {
            _container.Name.text = catStack.Name;
            _container.RankState.State = _catsModel.CalculateRank(catStack.Experience);
            _container.GenderState.State = catStack.Gender;
            _container.Experience.text = string.Format(
                LocalizationManager.GetTermTranslation(_dialogDescription.ExperienceTerm),
                catStack.Experience);
        }

        // PORTED_RVA: 0x528e5b8
        private void UpdatePanelState()
        {
            int state;
            if (!_catsModel.HaveCatsForBreeding())
            {
                state = 0;
            }
            else
            {
                state = _catSelection.Item == -1 ? 1 : 2;
            }

            _container.CatPanelState.State = state;
        }
    }
}
