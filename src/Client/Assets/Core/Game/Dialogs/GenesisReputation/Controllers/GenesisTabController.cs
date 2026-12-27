// PORTED_CLASS: Assets.Core.Game.Dialogs.GenesisReputation.Controllers.GenesisTabController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Game.Dialogs.GenesisReputation.Containers;
using Assets.Core.Game.Dialogs.GenesisReputation.Descriptions;
using Assets.Core.Manager;
using Assets.Core.Models.Users;
using Extensions;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.GenesisReputation.Controllers
{
    public class GenesisTabController : ControllerBase
    {
        [SerializeField]
        private GenesisTabContainer _container;

        // PORTED_RVA: 0x5175518
        // PORTED_RVA: 0x51755c8
        public event Action<GenesisTabDescription> TabPressed;

        // PORTED_RVA: 0x5175678
        // PORTED_RVA: 0x5175680
        public GenesisTabDescription Description { get; private set; }

        // PORTED_RVA: 0x5175688
        public void Init(GenesisTabDescription description)
        {
            Description = description;
            _container.TabButton.onClick.AddListener(OnTabButtonClick);
        }

        // PORTED_RVA: 0x5175738
        public void SetIcon(LoadManager loadManager)
        {
            if (!string.IsNullOrEmpty(Description.TabIcon))
            {
                _container.TabIcon.sprite = loadManager.GetSprite(Description.TabIcon);
            }
        }

        // PORTED_RVA: 0x51757b4
        public void SetTabLabels()
        {
            _container.TabLabel.text = LocalizationManager.GetTermTranslation(Description.TabLabel, true);
            _container.TabNotInteractiveLabel.text = LocalizationManager.GetTermTranslation(Description.TabNotInteractiveLabel, true);
        }

        // PORTED_RVA: 0x51758b0
        public void SetLevelLabel(Player player, string text)
        {
            bool showLevel = Description.ShowTabLevel.Check(player, player.Context.Arguments) && Description.InteractRequirement.Check(player, player.Context.Arguments);
            _container.LevelLabel.gameObject.SetSafeActive(showLevel);
            if (showLevel)
            {
                _container.LevelLabel.text = text;
            }
        }

        // PORTED_RVA: 0x5175a7c
        public void SetTabState(GenesisTabState state)
        {
            _container.TabState.State = Convert.ToInt32(state);
        }

        // PORTED_RVA: 0x5175b38
        private void OnTabButtonClick()
        {
            TabPressed?.Invoke(Description);
        }

        // PORTED_RVA: 0x5175b58
        public override void Dispose()
        {
            _container.TabButton.onClick.RemoveListener(OnTabButtonClick);
        }

        // PORTED_RVA: 0x5175bf0
        public GenesisTabController()
        {
        }
    }
}
