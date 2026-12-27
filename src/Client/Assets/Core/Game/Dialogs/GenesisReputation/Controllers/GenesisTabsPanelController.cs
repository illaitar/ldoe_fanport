// PORTED_CLASS: Assets.Core.Game.Dialogs.GenesisReputation.Controllers.GenesisTabsPanelController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Game.Dialogs.GenesisReputation.Containers;
using Assets.Core.Game.Dialogs.GenesisReputation.Descriptions;
using Assets.Core.Manager;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.GenesisReputation.Controllers
{
    public class GenesisTabsPanelController : ControllerBase
    {
        [SerializeField]
        private GenesisTabsPanelContainer _container;
        private GenesisReputationDialogViewDescription _description;
        private Player _player;
        private GenesisTabDescription _currentTabDescription;
        private GameManager _manager;

        // PORTED_RVA: 0x5172d14
        // PORTED_RVA: 0x5172ebc
        public event Action<GenesisTabDescription> TabSelected;

        // PORTED_RVA: 0x5171e90
        public void Init(GenesisReputationDialogViewDescription description, GameManager manager)
        {
            _manager = manager;
            _description = description;
            _player = _manager.Player;
            for (int i = 0; i < _container.TabsControllers.Count; i++)
            {
                GenesisTabController tabController = _container.TabsControllers[i];
                tabController.Init(_description.GenesisTabDescriptions[i]);
                tabController.TabPressed += OnTabPressed;
            }
        }

        // PORTED_RVA: 0x517247c
        public void VisualizeDescription(GenesisTabDescription selectedTab)
        {
            _currentTabDescription = selectedTab;
            UpdateView();
        }

        // PORTED_RVA: 0x5175bf8
        private void UpdateView()
        {
            foreach (GenesisTabController tabController in _container.TabsControllers)
            {
                DrawTabState(tabController);
                DrawTabLevelLabel(tabController);
                DrawTabLabels(tabController);
                DrawTabIcon(tabController);
            }
        }

        // PORTED_RVA: 0x5175f5c
        private void DrawTabIcon(GenesisTabController tabController)
        {
            tabController.SetIcon(_manager.LoadManager);
        }

        // PORTED_RVA: 0x5175f48
        private void DrawTabLabels(GenesisTabController tabController)
        {
            tabController.SetTabLabels();
        }

        // PORTED_RVA: 0x5175d68
        private void DrawTabState(GenesisTabController controller)
        {
            GenesisTabState state = !controller.Description.InteractRequirement.Check(_player)
                ? GenesisTabState.NotInteractive
                : (controller.Description == _currentTabDescription ? GenesisTabState.Selected : GenesisTabState.NotSelected);
            controller.SetTabState(state);
        }

        // PORTED_RVA: 0x5175e50
        private void DrawTabLevelLabel(GenesisTabController tabController)
        {
            int tabLevel = GetTabLevel(tabController);
            string text = string.Format(LocalizationManager.GetTranslation("ui_season_03_cumulative_pack_current_level", true), tabLevel);
            tabController.SetLevelLabel(_player, text);
        }

        // PORTED_RVA: 0x5175f84
        private int GetTabLevel(GenesisTabController tabController)
        {
            if (!tabController.Description.InteractRequirement.Check(_player) || !tabController.Description.WorkRequirement.Check(_player))
            {
                return 1;
            }

            IExperienceResource experience = _player.Get<IResourceCollection>("resources").Get<IExperienceResource>(tabController.Description.ExperienceId);
            return experience.CurrentLevelIndex + 1;
        }

        // PORTED_RVA: 0x5176230
        private void OnTabPressed(GenesisTabDescription tabDescription)
        {
            if (tabDescription.InteractRequirement.Check(_player))
            {
                TabSelected?.Invoke(tabDescription);
            }
        }

        // PORTED_RVA: 0x517631c
        public override void Dispose()
        {
            foreach (GenesisTabController tabController in _container.TabsControllers)
            {
                tabController.TabPressed -= OnTabPressed;
                tabController.Dispose();
            }
        }

        // PORTED_RVA: 0x51764bc
        public GenesisTabsPanelController()
        {
        }
    }
}
