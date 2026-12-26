// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.Tabs.BuilderUiTabControllerBase
using System;
using Assets.Core.Factory;
using Assets.Core.Game.Battle.Gui.BuilderUI.BuilderItems;
using Assets.Core.Game.Battle.Gui.BuilderUI.CategoryControllers;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.BuilderCategories.Descriptions;
using Extensions;
using I2.Loc;

namespace Assets.Core.Game.Battle.Gui.BuilderUI.Tabs
{
    public abstract class BuilderUiTabControllerBase : ControllerBase
    {
        public BuilderUiTabContainer Container;
        private GameManager _manager;
        protected BattleController BattleController;
        private Selection<BuilderUiTabControllerBase> _currentTab;
        private IBuilderCategoryController _categoryControllerBase;

        // PORTED_RVA: 0x4cabd80
        // PORTED_RVA: 0x4cabe28
        public event Action BuilderItemsDataChanged
        {
            add => _categoryControllerBase.BuilderItemsDataChanged += value;
            remove => _categoryControllerBase.BuilderItemsDataChanged -= value;
        }

        // PORTED_RVA: 0x4caa644
        public IBuilderCategoryDescription Description => _categoryControllerBase.CategoryDescription;

        // PORTED_RVA: 0x4cabed4
        public BuilderItemsSortedCollection BuilderItemsData => _categoryControllerBase.BuilderItemsData;

        // PORTED_RVA: 0x4cab418
        public Selection<BaseBuilderItemController> SelectedBuilderItem => _categoryControllerBase.SelectedBuilderItem;

        // PORTED_RVA: 0x4cabf78
        public Selection<ICategorySubsectionController> SelectedSubsection => _categoryControllerBase.SelectedSubsection;

        // PORTED_RVA: 0x4cac01c
        protected virtual string SubsectionsType => "simple";

        // PORTED_RVA: 0x4cac05c
        public void Init(
            GameManager manager,
            BattleController battleController,
            Selection<BuilderUiTabControllerBase> currentTab,
            Selection<string> notify,
            InfoPanelController infoPanelController,
            IBuilderCategoryDescription categoryDescription)
        {
            _manager = manager;
            _currentTab = currentTab;
            BattleController = battleController;
            _categoryControllerBase = FactoryManager.Factory.Build<IBuilderCategoryController>(
                categoryDescription.Type,
                manager,
                battleController,
                categoryDescription,
                SubsectionsType);
            _categoryControllerBase.Activate();
            Container.ChangeUIId("builder_tab_" + Description.Id);
            _categoryControllerBase.SelectedSubsection.Selected += OnSelectedSubsectionChanged;
            Container.Button.onClick.AddListener(OnButtonClick);
            OnInit();
        }

        // PORTED_RVA: 0x4cac578
        protected virtual void OnInit()
        {
        }

        // PORTED_RVA: 0x4cac57c
        private void OnButtonClick()
        {
            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            if (_currentTab.Item != this)
            {
                _currentTab.Item = this;
            }
            if (_currentTab.Item == this)
            {
                _categoryControllerBase.ResetSubsectionSelection();
            }
        }

        // PORTED_RVA: 0x4cac738
        public bool CheckHasItem(string itemId)
        {
            return _categoryControllerBase.CheckItemAppropriate(itemId);
        }

        // PORTED_RVA: 0x4cac7e4
        public bool TryGetSelectedSubsectionDescription(out ICategorySubsectionDescription subsectionDescription)
        {
            ICategorySubsectionController item = SelectedSubsection.Item;
            subsectionDescription = item != null ? item.Description : null;
            return subsectionDescription != null;
        }

        // PORTED_RVA: 0x4cac8d4
        public void TrySelectSubsectionContainedItem(string builderItemId)
        {
            _categoryControllerBase.TrySelectSubsectionContainedItem(builderItemId);
        }

        // PORTED_RVA: 0x4cac694
        public void Reset()
        {
            _categoryControllerBase.ResetSubsectionSelection();
        }

        // PORTED_RVA: 0x4cac980
        public void UpdateTabVisibility()
        {
            Container.RootGo.SetSafeActive(Description.VisibleRequirement.Check(_manager.Player));
        }

        // PORTED_RVA: 0x4cacadc
        public void UpdateTabAvailability()
        {
            bool available = Description.AvailableRequirement.Check(_manager.Player);
            if (Container.Lock != null)
            {
                Container.Lock.SetActive(!available);
            }
            Container.Button.interactable = available;
        }

        // PORTED_RVA: 0x4cacca0
        public void SetLabel()
        {
            if (string.IsNullOrEmpty(Description.TabLabel))
            {
                return;
            }

            string translation = LocalizationManager.GetTermTranslation(Description.TabLabel, true);
            Container.InactiveLabel.text = translation;
            Container.ActiveLabel.SetText(translation);
        }

        // PORTED_RVA: 0x4cacf0c
        public void SetIcon()
        {
            if (string.IsNullOrEmpty(Description.TabIcon) || Container.TabIcon == null)
            {
                return;
            }

            Container.TabIcon.sprite = _manager.LoadManager.GetSprite(Description.TabIcon);
        }

        // PORTED_RVA: 0x4cad0cc
        private void OnSelectedSubsectionChanged(Selection<ICategorySubsectionController> self, ICategorySubsectionController oldItem, ICategorySubsectionController newItem)
        {
            if (_currentTab.Item != this)
            {
                return;
            }

            Container.TabState.State = newItem != null ? 2 : 1;
            Container.SetTabSubsection(newItem != null ? newItem.Description.NameTerm : null);
            if (!BattleController.BuilderController.BuilderMode)
            {
                return;
            }

            string subsectionId = newItem != null ? newItem.Description.Id : "default";
            BattleController.BuilderController.ChangeStructureCategory((buildingType, objectId) => Description.CalcSelectableType(subsectionId, buildingType, objectId));
        }

        // PORTED_RVA: 0x4cad470
        public virtual void SetActive(bool state)
        {
            Container.TabState.State = state ? 1 : 0;
            _categoryControllerBase.SetActive(state);
            string subsectionId = SelectedSubsection.Item != null ? SelectedSubsection.Item.Description.Id : "default";
            BattleController.BuilderController.ChangeStructureCategory(
                (buildingType, objectId) => Description.CalcSelectableType(subsectionId, buildingType, objectId),
                state);
            if (state)
            {
                SetLabel();
            }
        }

        // PORTED_RVA: 0x4cad75c
        public override void Dispose()
        {
            _categoryControllerBase.SelectedSubsection.Selected -= OnSelectedSubsectionChanged;
            Container.Button.onClick.RemoveListener(OnButtonClick);
            _categoryControllerBase.Deactivate();
        }

        // PORTED_RVA: 0x4cabc98
        protected BuilderUiTabControllerBase()
        {
        }
    }
}
