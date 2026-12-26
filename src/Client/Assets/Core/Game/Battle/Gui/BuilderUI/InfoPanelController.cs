// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.InfoPanelController
using Assets.Core.Game.Battle.Gui.BuilderUI.Tabs;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.BuilderCategories.Descriptions;
using Assets.Core.Models.Resources;
using I2.Loc;

namespace Assets.Core.Game.Battle.Gui.BuilderUI
{
    public class InfoPanelController : ControllerBase
    {
        public InfoPanelContainer Container;
        private GameManager _manager;
        private string _levelText;
        private string _limitText;
        private StaticResource _levelResource;
        private LimitedResource _limitResource;
        private Selection<BuilderUiTabControllerBase> _currentTab;

        // PORTED_RVA: 0x4ca70a4
        public void Init(GameManager manager, Selection<BuilderUiTabControllerBase> tab)
        {
            _manager = manager;
            _currentTab = tab;
            _currentTab.Selected += OnTabChanged;
        }

        // PORTED_RVA: 0x4ca9ba4
        private void OnTabChanged(Selection<BuilderUiTabControllerBase> self, BuilderUiTabControllerBase olditem, BuilderUiTabControllerBase newitem)
        {
            ClearResources();
            UpdateInfoPanel(newitem.Description.InfoPanelDescription);
        }

        // PORTED_RVA: 0x4ca9d8c
        private void UpdateInfoPanel(InfoPanelDescription description)
        {
            if (description.ShowInfoPanel)
            {
                ShowInfoPanel(description);
            }
            else
            {
                HideInfoPanel();
            }
        }

        // PORTED_RVA: 0x4ca9dc8
        private void ShowInfoPanel(InfoPanelDescription description)
        {
            SetActive(true);
            _levelText = LocalizationManager.GetTermTranslation(description.LevelTerm, true);
            IResourceCollection resources = _manager.Player.Get<IResourceCollection>("resources");
            _levelResource = resources.Get<StaticResource>(description.LevelResourceId);
            _levelResource.AmountChanged += OnLevelChanged;
            SetLevelText((int)_levelResource.GetAmount());

            _limitText = LocalizationManager.GetTermTranslation(description.LimitTerm, true);
            IResourceCollection limitResources = _manager.Player.Get<IResourceCollection>("resources");
            _limitResource = limitResources.Get<LimitedResource>(description.LimitResourceId);
            _limitResource.AmountChanged += OnLimitChanged;
            SetLimitText((int)_limitResource.GetAmount(), (int)_limitResource.Maximum);
        }

        // PORTED_RVA: 0x4caa1ec
        private void HideInfoPanel()
        {
            ClearResources();
            SetActive(false);
        }

        // PORTED_RVA: 0x4caa208
        private void SetActive(bool active)
        {
            if (Container.RootGo.activeSelf != active)
            {
                Container.RootGo.SetActive(active);
            }
        }

        // PORTED_RVA: 0x4caa31c
        private void OnLevelChanged(IResource resource, double oldvalue, double newvalue)
        {
            SetLevelText((int)_levelResource.GetAmount());
        }

        // PORTED_RVA: 0x4caa364
        private void OnLimitChanged(IResource resource, double oldvalue, double newvalue)
        {
            SetLimitText((int)_limitResource.GetAmount(), (int)_limitResource.Maximum);
        }

        // PORTED_RVA: 0x4caa228
        private void SetLevelText(int level)
        {
            Container.LevelText.text = string.Format(_levelText, level);
        }

        // PORTED_RVA: 0x4caa28c
        private void SetLimitText(int currentAmount, int maxAmount)
        {
            Container.LimitText.text = string.Format(_limitText, currentAmount, maxAmount);
        }

        // PORTED_RVA: 0x4ca9c80
        private void ClearResources()
        {
            if (_levelResource != null)
            {
                _levelResource.AmountChanged -= OnLevelChanged;
            }
            if (_limitResource != null)
            {
                _limitResource.AmountChanged -= OnLimitChanged;
            }
        }

        // PORTED_RVA: 0x4caa3dc
        public override void Dispose()
        {
            _currentTab.Selected -= OnTabChanged;
            ClearResources();
        }

        // PORTED_RVA: 0x4caa488
        public InfoPanelController()
        {
        }
    }
}
