// PORTED_CLASS: Assets.Core.Game.Dialogs.GenesisReputation.Controllers.GenesisSpecialRewardCellsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.GenesisReputation.Containers;
using Assets.Core.Game.Dialogs.GenesisReputation.Descriptions;
using Assets.Core.Manager;
using Assets.Core.Models.Resources;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.GenesisReputation.Controllers
{
    public class GenesisSpecialRewardCellsController : ControllerBase
    {
        [SerializeField]
        private GenesisSpecialRewardCellsContainer _container;
        private GameManager _manager;

        // PORTED_RVA: 0x5171390
        public void Init(GameManager manager)
        {
            _manager = manager;
            foreach (GenesisSpecialRewardCellController rewardController in _container.RewardsControllers)
            {
                rewardController.Init(_manager);
            }
        }

        // PORTED_RVA: 0x51724c0
        public void VisualizeDescription(GenesisTabDescription description)
        {
            IExperienceResource experience = _manager.Player.Get<IResourceCollection>("resources").Get<IExperienceResource>(description.ExperienceId);
            for (int i = 0; i < _container.RewardsControllers.Count; i++)
            {
                _container.RewardsControllers[i].VisualizeDescription(description.SpecialRewardDescriptions[i], experience);
            }
        }

        // PORTED_RVA: 0x51753d4
        public override void Dispose()
        {
            foreach (GenesisSpecialRewardCellController rewardController in _container.RewardsControllers)
            {
                rewardController.Dispose();
            }
        }

        // PORTED_RVA: 0x5175510
        public GenesisSpecialRewardCellsController()
        {
        }
    }
}
