// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.CatHouse.MultiCatHouseDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any.Addressable;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Dialogs.Cats.Crossbreeding;
using Assets.Core.Game.Dialogs.Cats.Playpen;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.Cats;
using Assets.Core.Models.Identified;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Assets.Core.Models.Users;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.CatHouse
{
    public class MultiCatHouseDialog : DialogController, IWorkbenchDialog
    {
        public InventoryUiController InventoryUiController;
        private InventoryViewModel _inventoryViewModel;
        private CatsModel _catsModel;
        private LocationModel _locationModel;
        private MultiCatHouseDialogDescription _description;
        private CatListFilter _catListFilter;
        private MultiCatHouseContainer _container;
        private IBuilding _building;
        private IBuildingButtonController _buildingButtonController;
        private CatFeedingPanel _catFeedingPanel;
        private CatCurtainPanelController _catCurtainPanelController;
        private GameObject _catCurtainGo;
        private bool _hasPlayground;
        private readonly List<MultiCatHouseWorkbench> _workbenches = new List<MultiCatHouseWorkbench>();
        private readonly Selection<MultiCatHouseTabController> _tabSelection = new Selection<MultiCatHouseTabController>();
        private readonly IList<MultiCatHouseTabController> _tabs = new List<MultiCatHouseTabController>();
        private const string _fishInfoDialogId = "cat_house_fish_info_dialog";
        private readonly Dictionary<string, object> _cachedParams = new Dictionary<string, object>(4)
        {
            { "uid", null },
            { "location", null },
            { "building", null },
            { "workbenches", null },
        };

        // PORTED_RVA: 0x516cf40
        public override string DialogId => "multi_cat_house_dialog";

        // PORTED_RVA: 0x516cf80
        public IWorkbench Workbench => _currentWorkbench;

        // PORTED_RVA: 0x516cf84
        private MultiCatHouseWorkbench _currentWorkbench => _tabSelection.Item != null ? _workbenches[_tabSelection.Item.Index] : null;

        // PORTED_RVA: 0x516d004
        protected override void OnInit()
        {
            _inventoryViewModel = InventoryUiController.InventoryViewModel;
            _catsModel = Manager.Player.CatsModel;
            _locationModel = Manager.LocationsManager.Current;
            _description = new MultiCatHouseDialogDescription(DialogDescription.Params);
            _catListFilter = new CatListFilter
            {
                ShowKittens = false,
                ShowInHouse = false,
                GenderFilter = CatListFilter.CatGenderFilter.All,
            };
        }

        // PORTED_RVA: 0x516d4b8
        protected override GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x516d4d0
        protected override void OnShow()
        {
            _container = InventoryUiController.Container.Get<MultiCatHouseContainer>(DialogId);
            _hasPlayground = _catsModel.HasCatPlayground(Manager);

            InventoryUiController.Show();
            InventoryUiController.Container.InventoryUiGo.SetActive(true);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(true);
            _container.Root.SetActive(true);

            List<IWorkbench> workbenches = GetParam<List<IWorkbench>>("workbenches", new List<IWorkbench>());
            foreach (IWorkbench workbench in workbenches)
            {
                _workbenches.Add((MultiCatHouseWorkbench)workbench);
            }

            CreateTabsControllers();
            MultiCatHouseTabController selectedTab = _tabs.FirstOrDefault(tab => !tab.IsLocked && tab.HasReward) ?? _tabs.First();
            _tabSelection.Item = selectedTab;

            _building = GetParam<IBuilding>("building", null);
            SetupGradeUpButtonController(_building);
            UpdateTitle();

            _catFeedingPanel = new CatFeedingPanel(
                Manager,
                _inventoryViewModel,
                _container.CatFeedingContainer,
                SceneController,
                InventoryUiController,
                _currentWorkbench,
                _description,
                ((IUIdentified)_building).UId,
                _locationModel.Description.Id,
                ReOpenDialog);
            _catFeedingPanel.Activate();

            CreateCatCurtain();
            UpdateView();
            Attach();

            Manager.AnalyticsManager.CustomTrack(true, true, "cat_workbench", "window_open", DialogId, 1, string.Empty, null);
        }

        // PORTED_RVA: 0x516dbd4
        private void CreateTabsControllers()
        {
            int availableCats = _workbenches[0].Description.AvailableCats;
            for (int i = 0; i < _container.TabContainers.Length; i++)
            {
                MultiCatHouseTabController tabController = new MultiCatHouseTabController(
                    i,
                    Manager,
                    _tabSelection,
                    _workbenches[i],
                    _container.TabContainers[i],
                    _container.NotificationContainer,
                    _description.NotificationUpgrade,
                    i >= availableCats);
                tabController.Activate();
                _tabs.Add(tabController);
            }
        }

        // PORTED_RVA: 0x516e230
        private void CreateCatCurtain()
        {
            BundleLoader loader = Manager.LoadManager.GetLoader(LoaderType.Other);
            GameObject prefab = loader.Get<GameObject>("prefab_CatCurtainPanel");
            _catCurtainGo = Instantiate(prefab, InventoryUiController.Container.Root);
            CatCurtainPanelContainer container = _catCurtainGo.GetComponent<CatCurtainPanelContainer>();

            CatListFilter filter = new CatListFilter
            {
                GenderFilter = CatListFilter.CatGenderFilter.All,
                ShowKittens = false,
                ShowInHouse = false,
            };
            CatsDisplaySettings displaySettings = new CatsDisplaySettings
            {
                CatsFilter = filter,
                HideIfNoStack = true,
                ExperienceTerm = _description.ExperienceTerm,
                RandomRewardTooltipHeader = _description.RandomRewardTooltipHeader,
                RandomRewardTooltipBody = _description.RandomRewardTooltipBody,
                HideRankTexts = true,
            };

            _catCurtainPanelController = new CatCurtainPanelController(Manager, container, displaySettings, _description.ChooseCatTerm, OnAddCat);
            _catCurtainPanelController.Activate();

            CatsSortRuleDescription sortRule = _description.CatCurtainPanelSortRule;
            _catCurtainPanelController.SortCatsList(sortRule.SortId, sortRule.Ascending, sortRule.SortRuleLabelTerm);
            _catCurtainPanelController.Hide();
        }

        // PORTED_RVA: 0x516e630
        private void Attach()
        {
            InventoryUiController.Container.CloseButton.onClick.AddListener(CloseDialog);
            _container.FishInfoButton.onClick.AddListener(ShowFishInfoDialog);
            _container.OpenCraftButton.onClick.AddListener(ShowCraftDialog);
            _container.OpenCraftBigButton.onClick.AddListener(ShowCraftDialog);
            _container.OpenCatListButton.onClick.AddListener(OnOpenCatList);
            _container.OpenCatListButtonDisabled.onClick.AddListener(OnOpenCatListDisabled);
            _container.RemoveCatButton.onClick.AddListener(OnRemoveCat);
            _tabSelection.Selected += OnTabSelected;
        }

        // PORTED_RVA: 0x516e520
        private void UpdateView()
        {
            MultiCatHouseWorkbench workbench = _currentWorkbench;
            if (workbench == null)
            {
                return;
            }

            _container.AddCatOrFeedingPanelState.State = workbench.CatIndex < 0 ? 1 : 0;
            _container.RemoveOrBuildButtonsStateGroup.State = _hasPlayground ? 1 : 0;

            int addCatState;
            if (!_hasPlayground)
            {
                addCatState = 2;
            }
            else
            {
                addCatState = _catsModel.GetAvailableCatsCount() < 1 ? 1 : 0;
            }

            _container.AddCatOrBuildButtonsStateGroup.State = addCatState;
            _catFeedingPanel.UpdateView(false);
        }

        // PORTED_RVA: 0x516ea2c
        private void OnTabSelected(Selection<MultiCatHouseTabController> self, MultiCatHouseTabController olditem, MultiCatHouseTabController newitem)
        {
            _container.NotificationContainer.HideNotification();
            _catFeedingPanel.Deactivate();

            _catFeedingPanel = new CatFeedingPanel(
                Manager,
                _inventoryViewModel,
                _container.CatFeedingContainer,
                SceneController,
                InventoryUiController,
                _currentWorkbench,
                _description,
                ((IUIdentified)_building).UId,
                _locationModel.Description.Id,
                ReOpenDialog);
            _catFeedingPanel.Activate();

            UpdateView();
        }

        // PORTED_RVA: 0x516ec54
        private void ShowFishInfoDialog()
        {
            Dictionary<string, object> param = new Dictionary<string, object>
            {
                { "fish_group_descriptions", _catsModel.GetFishGroups() },
            };
            Manager.ModelView.DialogsModel.ShowOverlayDialog(new DialogParams(_fishInfoDialogId, param));
            Manager.AnalyticsManager.CustomTrack(true, true, "cat_workbench", "window_open", DialogId, 1, _fishInfoDialogId, null);
        }

        // PORTED_RVA: 0x516ee20
        private void ShowCraftDialog()
        {
            Dictionary<string, object> param = new Dictionary<string, object>
            {
                { "recipe_id", "recipe_furniture_cat_playground" },
            };
            Manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams("craft", param));
        }

        // PORTED_RVA: 0x516ef84
        private void OnOpenCatList()
        {
            _catCurtainPanelController.Show(new CurtainPanelShowModel(IconState.Cats, _description.CurtainPanelHeaderTerm, -1, _catListFilter, 1));
        }

        // PORTED_RVA: 0x516f018
        private void OnOpenCatListDisabled()
        {
            _container.NotificationContainer.ShowNotification(LocalizationManager.GetTermTranslation(_description.NotificationNoCats, true, 0, true, false, null, null, true));
        }

        // PORTED_RVA: 0x516f170
        private void OnAddCat(int catIndex)
        {
            CatInventoryStack cat = _catsModel.GetCat(catIndex);
            if (cat == null)
            {
                return;
            }

            _catsModel.ChangeCatHouseStatus(cat, true);
            _currentWorkbench.SetCatIndex(catIndex);
            UpdateView();
        }

        // PORTED_RVA: 0x516f1e4
        private void RemoveCat()
        {
            if (_currentWorkbench.CatIndex < 0)
            {
                return;
            }

            CatInventoryStack cat = _catsModel.GetCat(_currentWorkbench.CatIndex);
            if (cat != null)
            {
                _catsModel.ChangeCatHouseStatus(cat, false);
            }

            _currentWorkbench.SetCatIndex(-1);
            _currentWorkbench.SetPoints(0);
            UpdateView();
        }

        // PORTED_RVA: 0x516f290
        private void OnRemoveCat()
        {
            if (_currentWorkbench.Points > 0)
            {
                YesNoDialog dialog = Manager.ModelView.DialogsModel.OverlayDialogs.Get<YesNoDialog>("yes_no");
                dialog.Setup(_description.ConfirmDialogHeader, _description.ConfirmDialogDescription, _description.ConfirmDialogConfirmButton, true);
                dialog.AddOnConfirm(OnConfirmRemoveCat);
                dialog.Show();
                return;
            }

            RemoveCat();
        }

        // PORTED_RVA: 0x516f3cc
        private void OnConfirmRemoveCat(bool isConfirmed)
        {
            if (isConfirmed)
            {
                RemoveCat();
            }
        }

        // PORTED_RVA: 0x516ddd4
        private void SetupGradeUpButtonController(IBuilding building)
        {
            _locationModel.BuilderModel.BuilderEventsDispatcher.BuildingUpgraded -= OnBuildingUpgraded;
            _buildingButtonController = new GradeUpBuildingButtonController(
                Manager,
                InventoryUiController,
                _locationModel.BuilderModel,
                (IFurnitureBuilding)building,
                _container.UpgradeFurnitureButton);
            _buildingButtonController.Activate();
            _locationModel.BuilderModel.BuilderEventsDispatcher.BuildingUpgraded += OnBuildingUpgraded;
        }

        // PORTED_RVA: 0x516f3d8
        private void OnBuildingUpgraded(IBuilding oldBuilding, IBuilding newBuilding)
        {
            if (_building == null || _building != oldBuilding)
            {
                return;
            }

            _buildingButtonController.Deactivate();
            _buildingButtonController = null;
            _locationModel.BuilderModel.BuilderEventsDispatcher.BuildingUpgraded -= OnBuildingUpgraded;
            _building = newBuilding;
            UpdateTitle();
            _workbenches.Clear();

            if (newBuilding is MultiWorkbenchFurnitureBuilding multiWorkbenchBuilding)
            {
                foreach (IWorkbench workbench in multiWorkbenchBuilding.Workbenches)
                {
                    _workbenches.Add((MultiCatHouseWorkbench)workbench);
                }
            }

            _tabSelection.Selected -= OnTabSelected;
            _tabSelection.Item = null;
            ClearTabs();
            CreateTabsControllers();
            _tabSelection.Selected += OnTabSelected;

            MultiCatHouseTabController selectedTab = _tabs.FirstOrDefault(tab => !tab.IsLocked && tab.HasReward) ?? _tabs.First();
            _tabSelection.Item = selectedTab;
            SetupGradeUpButtonController(_building);
        }

        // PORTED_RVA: 0x516e0d0
        private void UpdateTitle()
        {
            InventoryStackView view = Manager.References.InventoryStackViews[((IIdentified)_building).Id];
            _container.TitleLabel.SetText(LocalizationManager.GetTermTranslation(view.Name, true, 0, true, false, null, null, true));
        }

        // PORTED_RVA: 0x516fe84
        private void ReOpenDialog()
        {
            _cachedParams["uid"] = ((IUIdentified)_building).UId;
            _cachedParams["location"] = _locationModel.Description.Id;
            _cachedParams["building"] = _building;
            _cachedParams["workbenches"] = ((MultiWorkbenchFurnitureBuilding)_building).Workbenches;
            Manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams(DialogId, _cachedParams));
        }

        // PORTED_RVA: 0x51700e8
        protected override void OnHide()
        {
            InventoryUiController.Hide();
            InventoryUiController.HideTooltip();
            InventoryUiController.Container.InventoryUiGo.SetActive(false);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(false);
            InnerDispose();
            _container.Root.SetActive(false);
            _container = null;
        }

        // PORTED_RVA: 0x5170370
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x5170378
        private void Detach()
        {
            InventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
            _container.FishInfoButton.onClick.RemoveListener(ShowFishInfoDialog);
            _container.OpenCraftButton.onClick.RemoveListener(ShowCraftDialog);
            _container.OpenCraftBigButton.onClick.RemoveListener(ShowCraftDialog);
            _container.OpenCatListButton.onClick.RemoveListener(OnOpenCatList);
            _container.OpenCatListButtonDisabled.onClick.RemoveListener(OnOpenCatListDisabled);
            _container.RemoveCatButton.onClick.RemoveListener(OnRemoveCat);
            _tabSelection.Selected -= OnTabSelected;

            if (_locationModel != null)
            {
                _locationModel.BuilderModel.BuilderEventsDispatcher.BuildingUpgraded -= OnBuildingUpgraded;
            }
        }

        // PORTED_RVA: 0x51701a4
        private void InnerDispose()
        {
            Detach();
            ClearTabs();
            _tabSelection.Item = null;
            _buildingButtonController?.Deactivate();
            _buildingButtonController = null;
            _workbenches.Clear();
            _catFeedingPanel.Deactivate();
            _catFeedingPanel = null;
            _catCurtainPanelController.Deactivate();
            _catCurtainPanelController = null;
            Destroy(_catCurtainGo);
            _catCurtainGo = null;
            _container.NotificationContainer.HideNotification();
        }

        // PORTED_RVA: 0x516fb60
        private void ClearTabs()
        {
            foreach (MultiCatHouseTabController tab in _tabs)
            {
                tab.Deactivate();
            }

            _tabs.Clear();
        }

        // PORTED_RVA: 0x517077c
        protected override void OnDispose()
        {
            if (IsShow)
            {
                InnerDispose();
            }
        }

        // PORTED_RVA: 0x517078c
        public MultiCatHouseDialog()
        {
        }
    }
}
