// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.CatHouse.MultiCatHouseTabController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.Cats;
using Assets.Core.Models.InventoryModels.InventoryStack;
using I2.Loc;

namespace Assets.Core.Game.Dialogs.Inventory.CatHouse
{
    public class MultiCatHouseTabController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly Selection<MultiCatHouseTabController> _selection;
        private readonly MultiCatHouseWorkbench _workbench;
        private readonly MultiCatHouseTabContainer _container;
        private readonly NotificationContainer _notificationContainer;
        private readonly string _notificationLabel;
        private readonly CatsModel _catsModel;

        // PORTED_RVA: 0x5170cec
        public int Index { get; }

        // PORTED_RVA: 0x5170cf4
        public bool IsLocked { get; }

        // PORTED_RVA: 0x5170a78
        public bool HasReward => !_workbench.OutputInventories.IsEmpty() || _workbench.PendingResources.Count > 0;

        // PORTED_RVA: 0x516e944
        public MultiCatHouseTabController(int index, GameManager manager, Selection<MultiCatHouseTabController> selection, MultiCatHouseWorkbench workbench, MultiCatHouseTabContainer container, NotificationContainer notificationContainer, string notificationLabel, bool isLocked)
        {
            Index = index;
            _manager = manager;
            IsLocked = isLocked;
            _selection = selection;
            _workbench = workbench;
            _container = container;
            _notificationContainer = notificationContainer;
            _notificationLabel = notificationLabel;
            _catsModel = _manager.Player.CatsModel;
        }

        // PORTED_RVA: 0x5170cfc
        protected override void OnActivate()
        {
            SetActiveTab(!IsLocked);
            SelectTab(_selection.Item);
            UpdateCatState();
            Attach();
        }

        // PORTED_RVA: 0x5170f30
        private void Attach()
        {
            _container.SelfButton.onClick.AddListener(OnSelfButtonClicked);
            _selection.Selected += OnItemSelected;
            _workbench.Changed += OnWorkbenchChanged;
        }

        // PORTED_RVA: 0x51710b0
        private void OnWorkbenchChanged(IWorkbench workbench)
        {
            UpdateCatState();
        }

        // PORTED_RVA: 0x51710b4
        private void OnItemSelected(Selection<MultiCatHouseTabController> self, MultiCatHouseTabController olditem, MultiCatHouseTabController newitem)
        {
            SelectTab(newitem);
        }

        // PORTED_RVA: 0x5170d6c
        private void SetActiveTab(bool isActive)
        {
            _container.SetActiveTab(isActive);
        }

        // PORTED_RVA: 0x5170da0
        private void SelectTab(MultiCatHouseTabController tab)
        {
            if (IsLocked)
            {
                return;
            }

            if (tab == this)
            {
                _container.SelectTab();
            }
            else
            {
                _container.DeselectTab();
            }
        }

        // PORTED_RVA: 0x51710bc
        private void OnSelfButtonClicked()
        {
            if (IsLocked)
            {
                _notificationContainer.ShowNotification(LocalizationManager.GetTermTranslation(_notificationLabel, true, 0, true, false, null, null, true));
                return;
            }

            _selection.Item = this;
        }

        // PORTED_RVA: 0x5170dfc
        private void UpdateCatState()
        {
            int catIndex = _workbench.CatIndex;
            _container.SetCatState(catIndex >= 0);
            if (catIndex >= 0)
            {
                CatInventoryStack cat = _catsModel.GetCat(catIndex);
                CatIconInfo iconInfo = _catsModel.GetIcon(_manager, cat.Data, false);
                _container.SetCatIcon(iconInfo);
                int rank = _manager.References.CatsDescription.CalculateRankFromExperience(cat.Experience);
                _container.SetCatRankState(rank);
            }

            _container.SetRewardNotificationState(_workbench.HasPendingReward);
        }

        // PORTED_RVA: 0x5171154
        private void Detach()
        {
            _container.SelfButton.onClick.RemoveListener(OnSelfButtonClicked);
            _selection.Selected -= OnItemSelected;
            _workbench.Changed -= OnWorkbenchChanged;
        }

        // PORTED_RVA: 0x51712d4
        protected override void OnDeactivate()
        {
            Detach();
        }
    }
}
