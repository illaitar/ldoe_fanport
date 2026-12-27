// PORTED_CLASS: Assets.Core.Game.Dialogs.GenesisReputation.Controllers.GenesisSpecialRewardCellController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.GenesisReputation.Containers;
using Assets.Core.Game.Dialogs.GenesisReputation.Descriptions;
using Assets.Core.Manager;
using Assets.Core.Models.Resources;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.GenesisReputation.Controllers
{
    public class GenesisSpecialRewardCellController : ControllerBase
    {
        [SerializeField]
        private GenesisSpecialRewardCellContainer _container;
        private GameManager _manager;
        private SpecialRewardDescription _description;
        private IExperienceResource _experience;

        // PORTED_RVA: 0x51750e4
        public void Init(GameManager manager)
        {
            _manager = manager;
            _container.RewardController.Init(_manager.ModelView.TooltipModelView);
        }

        // PORTED_RVA: 0x517512c
        public void VisualizeDescription(SpecialRewardDescription description, IExperienceResource experience)
        {
            _description = description;
            _experience = experience;
            UpdateView();
        }

        // PORTED_RVA: 0x5175164
        private void UpdateView()
        {
            DrawRewardLevel();
            DrawRewardState();
            DrawRewardImage();
        }

        // PORTED_RVA: 0x5175184
        private void DrawRewardLevel()
        {
            _container.LevelLabel.text = string.Format(LocalizationManager.GetTranslation("ui_season_03_cumulative_pack_current_level", true), _description.NecessaryLevel + 1);
        }

        // PORTED_RVA: 0x5175274
        private void DrawRewardState()
        {
            _container.RewardState.State = _experience.CurrentLevelIndex >= _description.NecessaryLevel ? 1 : 0;
        }

        // PORTED_RVA: 0x517534c
        private void DrawRewardImage()
        {
            Sprite sprite = _manager.LoadManager.GetSprite(_description.RewardSpritePath);
            _container.RewardController.SetReward(sprite, _description.RewardToolTipCaption, _description.RewardToolTipDescription);
        }

        // PORTED_RVA: 0x51753a4
        public override void Dispose()
        {
            _container.RewardController.Dispose();
        }

        // PORTED_RVA: 0x51753cc
        public GenesisSpecialRewardCellController()
        {
        }
    }
}
