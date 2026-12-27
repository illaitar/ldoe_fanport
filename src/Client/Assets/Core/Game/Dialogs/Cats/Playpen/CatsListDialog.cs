// PORTED_CLASS: Assets.Core.Game.Dialogs.Cats.Playpen.CatsListDialog
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Shop.ResourceViewDescriptions;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Cats;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Users;
using Assets.Core.UI.Common.ResourceView;
using Assets.Core.UI.Common.ResourceView.Formatters;
using Client.Helpers;
using Cysharp.Threading.Tasks;
using Extensions;
using Framework.Legacy.Ecs.Resource;
using I2.Loc;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.Cats.Playpen
{
    public class CatsListDialog : DialogController
    {
        [SerializeField]
        public CatsListDialogContainer _container;

        private readonly Selection<int> _selection = new Selection<int>();
        private CatsListDialogDescription _dialogDescription;
        private CatsModel _catsModel;
        private CatsListController _catsListController;
        private CatPanelController _catInfoController;
        private IResource _syncResource;
        private ServerResourceViewDescription _currencyResourceView;
        private ResourceViewController _currencyViewController;
        private TooltipModelView _tooltipModelView;
        private LocationModel _locationModel;
        private IBuilding _building;
        private IBuildingButtonController _buildingButtonController;

        // PORTED_RVA: 0x5284f58
        public override string DialogId => "cats_list_dialog";

        // PORTED_RVA: 0x5284f98
        protected override void OnInit()
        {
            _dialogDescription = new CatsListDialogDescription(DialogDescription.Params);
            _catsModel = Manager.Player.CatsModel;
            _syncResource = Manager.SyncGameManager.Models.UserEntities.UserEntity.Resources[_dialogDescription.SyncResource];
            _currencyResourceView = Manager.References.ServerResourceViewDescriptions[_dialogDescription.SyncResource];
            _tooltipModelView = Manager.ModelView.TooltipModelView;
            InitControllers();
        }

        // PORTED_RVA: 0x528596c
        protected override void OnDispose()
        {
            Detach();
            DisposeControllers();
        }

        // PORTED_RVA: 0x5285cb0
        protected override void OnShow()
        {
            SetContentActive(true);
            UpdateCatsCountText();
            SetupGradeUpButtonController();
            int selectedCatIndex = GetParam("selected_cat_index", -1);
            if (selectedCatIndex == -1)
            {
                selectedCatIndex = _catsListController.GetFirstActiveCatIndexOrDefault();
            }

            _selection.Item = selectedCatIndex;
            Manager.AnalyticsManager.CustomTrack(true, true, "cat_workbench", "window_open", DialogId, 1, "");
            Attach();
            UpdateSortedText();
            if (_catsListController != null)
            {
                _catsListController.RefreshItems();
            }
        }

        // PORTED_RVA: 0x52867b8
        protected override void OnHide()
        {
            Detach();
            DisposeGradeUpButtonController();
            _tooltipModelView.HideTooltip();
            GetRoot().SetSafeActive(false);
        }

        // PORTED_RVA: 0x528567c
        private void InitControllers()
        {
            CatListFilter filter = new CatListFilter
            {
                GenderFilter = CatListFilter.CatGenderFilter.All,
                ShowKittens = true,
                ShowInHouse = true
            };

            CatsDisplaySettings settings = new CatsDisplaySettings
            {
                CatsFilter = filter,
                HideIfNoStack = false,
                ExperienceTerm = _dialogDescription.ExperienceTerm,
                RandomRewardTooltipHeader = _dialogDescription.RandomRewardTooltipHeader,
                RandomRewardTooltipBody = _dialogDescription.RandomRewardTooltipBody,
                HideRankTexts = true
            };

            _catsListController = new CatsListController(
                Manager,
                _catsModel,
                _selection,
                _container.CatsItemsRoot,
                _dialogDescription.CatsListItemPrefab,
                settings);
            _catsListController.Activate();

            _catInfoController = new CatPanelController(
                Manager,
                _selection,
                _container.CatPanelContainer,
                _catsModel,
                _dialogDescription);
            _catInfoController.Activate();

            _container.DropDownController.Init(Manager, _catsListController, _dialogDescription, _catsModel);

            _currencyViewController = new ResourceViewController(
                Manager,
                _container.CurrencyResourceView,
                new SimpleResourceViewFormatter(),
                _syncResource.AsResourceProvider());
            _currencyViewController.Activate();
        }

        // PORTED_RVA: 0x5285c54
        private void DisposeControllers()
        {
            _currencyViewController.Deactivate();
            _catsListController.Deactivate();
            _catInfoController.Deactivate();
            _container.DropDownController.Dispose();
        }

        // PORTED_RVA: 0x5285f68
        private void SetupGradeUpButtonController()
        {
            DisposeGradeUpButtonController();
            if (_container.UpgradeFurnitureButton != null)
            {
                _container.UpgradeFurnitureButton.Root.SetActive(false);
            }

            _locationModel = Manager.LocationsManager.Current;
            _building = GetParam<IBuilding>("building");
            if (_building == null && _locationModel != null)
            {
                if (UpgradeBuildingHelper.TryGetBuildingsOrNextGrade(Manager.References, _locationModel, "furniture_cat_playground", out IList<IFurnitureBuilding> buildings) &&
                    buildings.Count > 0)
                {
                    _building = buildings[0];
                }
            }

            if (!(_building is IFurnitureBuilding furnitureBuilding) ||
                _container.UpgradeFurnitureButton == null ||
                _locationModel == null ||
                _locationModel.BuilderModel == null)
            {
                return;
            }

            _buildingButtonController = new GradeUpBuildingButtonController(
                Manager,
                null,
                _locationModel.BuilderModel,
                furnitureBuilding,
                _container.UpgradeFurnitureButton);
            _buildingButtonController.Activate();
            _locationModel.BuilderModel.BuilderEventsDispatcher.BuildingUpgraded += OnBuildingUpgraded;
        }

        // PORTED_RVA: 0x52867f4
        private void DisposeGradeUpButtonController()
        {
            if (_locationModel != null && _locationModel.BuilderModel != null)
            {
                _locationModel.BuilderModel.BuilderEventsDispatcher.BuildingUpgraded -= OnBuildingUpgraded;
            }

            _buildingButtonController?.Deactivate();
            _buildingButtonController = null;
        }

        // PORTED_RVA: 0x5286ba8
        private void OnBuildingUpgraded(IBuilding oldBuilding, IBuilding newBuilding)
        {
            if (_building == null || _building != oldBuilding)
            {
                return;
            }

            DisposeGradeUpButtonController();
            Dictionary<string, object> dialogParams = new Dictionary<string, object>(_param);
            dialogParams["building"] = newBuilding;
            dialogParams["selected_cat_index"] = _selection.Item;
            Manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams(DialogId, dialogParams));
        }

        // PORTED_RVA: 0x528640c
        private void Attach()
        {
            Detach();
            _container.ShopButton.onClick.AddListener(OnShopButtonClicked);
            _container.CloseButton.onClick.AddListener(OnNativeReturn);
            _catsModel.CatAdded += OnCatAdded;
            _catsModel.CatRemoved += OnCatRemoved;
            _catsModel.CatGrownUp += OnCatGrownUp;
            _container.CurrencyResourceGuiClickController.AddOnTapAction(OnResourceTap);
            if (_catsListController != null)
            {
                _catsListController.Sorted += OnSorted;
            }
        }

        // PORTED_RVA: 0x5285984
        private void Detach()
        {
            _container.ShopButton.onClick.RemoveListener(OnShopButtonClicked);
            _container.CloseButton.onClick.RemoveListener(OnNativeReturn);
            _catsModel.CatAdded -= OnCatAdded;
            _catsModel.CatRemoved -= OnCatRemoved;
            _catsModel.CatGrownUp -= OnCatGrownUp;
            _container.CurrencyResourceGuiClickController.RemoveOnTapAction(OnResourceTap);
            if (_catsListController != null)
            {
                _catsListController.Sorted -= OnSorted;
            }
        }

        // PORTED_RVA: 0x5286d74
        private void OnSorted(string sortedTerm)
        {
            _container.SortedText.text = LocalizationManager.GetTermTranslation(sortedTerm, true);
        }

        // PORTED_RVA: 0x52866e4
        private void UpdateSortedText()
        {
            string currentSortLabelTerm = _container.DropDownController.CurrentSortLabelTerm;
            if (!string.IsNullOrEmpty(currentSortLabelTerm))
            {
                _container.SortedText.text = LocalizationManager.GetTermTranslation(currentSortLabelTerm, true);
            }
        }

        // PORTED_RVA: 0x5286e18
        private void OnResourceTap(PointerEventData eventData, bool state)
        {
            if (!state)
            {
                _tooltipModelView.HideTooltip();
                return;
            }

            ShowResourceTooltip();
        }

        // PORTED_RVA: 0x5286e38
        private void ShowResourceTooltip()
        {
            RectTransform rectTransform = (RectTransform)_container.CurrencyResourceGuiClickController.transform;
            _tooltipModelView.ShowTooltip(
                _currencyResourceView.Name,
                _currencyResourceView.Description,
                rectTransform.position,
                Vector3.up * rectTransform.rect.height * 0.5f);
        }

        // PORTED_RVA: 0x5286fa8
        private void OnCatGrownUp((int, CatInventoryStackBase) catInfo)
        {
            _selection.Item = catInfo.Item1;
        }

        // PORTED_RVA: 0x5287000
        private void OnCatAdded((int, CatInventoryStackBase) catData)
        {
            UpdateCatsCountText();
            _catsListController.RefreshItems();
        }

        // PORTED_RVA: 0x5287020
        private void OnCatRemoved(CatInventoryStackBase catStack)
        {
            UpdateCatsCountText();
            _catsListController.RefreshItems();
        }

        // PORTED_RVA: 0x5285e3c
        private void UpdateCatsCountText()
        {
            string term = LocalizationManager.GetTermTranslation(_dialogDescription.CatsCountTerm, true);
            _container.CatsCountText.text = string.Format(
                term,
                _catsModel.GetOccupiedCatsSlotCount(),
                _catsModel.GetCatsSlotCount());
        }

        // PORTED_RVA: 0x5287040
        private void OnShopButtonClicked()
        {
            Dictionary<string, object> dialogParams = new Dictionary<string, object>
            {
                { "category", _dialogDescription.ShopCategory }
            };
            Manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog("shop", dialogParams);
        }

        // PORTED_RVA: 0x5287138
        protected override void OnNativeReturn()
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            DialogsController.HideDialog();
        }

        // PORTED_RVA: 0x5287140
        protected override GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x5287158
        public CatsListDialog()
        {
        }
    }
}
