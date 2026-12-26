// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.ReputationLevelPanelController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Globalization;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Resources;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.Reputation
{
    public sealed class ReputationLevelPanelController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly ReputationDialogContainer _container;
        private readonly ReputationModel _model;
        private string _levelCaptionText;

        // PORTED_RVA: 0x4f555d8
        public ReputationLevelPanelController(GameManager manager, ReputationDialogContainer container, ReputationModel model)
        {
            _manager = manager;
            _container = container;
            _model = model;
        }

        // PORTED_RVA: 0x4f57f2c
        protected override void OnActivate()
        {
            _levelCaptionText = LocalizationManager.GetTermTranslation(_model.Description.LevelCaptionTerm);
            UpdateView();
            Attach();
        }

        // PORTED_RVA: 0x4f58214
        private void Attach()
        {
            _model.ReputationLevelResource.OnExperienceAmountChanged += OnExperienceAmountChanged;
        }

        // PORTED_RVA: 0x4f58308
        private void Detach()
        {
            _model.ReputationLevelResource.OnExperienceAmountChanged -= OnExperienceAmountChanged;
        }

        // PORTED_RVA: 0x4f583fc
        private void OnExperienceAmountChanged(double _1, double _2, double _3)
        {
            UpdateView();
        }

        // PORTED_RVA: 0x4f57fe0
        private void UpdateView()
        {
            Sprite titleIcon = _manager.LoadManager.GetSprite(_model.Description.TitleIcon);
            (int levelNumber, int levelIndex) = GetIndices(_model.ReputationLevelResource.AvailableLevelIndex);
            string levelText = _levelCaptionText + levelNumber.ToString(CultureInfo.InvariantCulture);
            (float fill, float current, float max, float _) = _model.ReputationLevelResource.GetExperienceProgressToNextLevel(levelIndex);
            _container.SetCurrentLevelExperience(levelText, titleIcon, (fill, current, max));
        }

        // PORTED_RVA: 0x4f58400
        private ValueTuple<int, int> GetIndices(int availableLevelIndex)
        {
            if (_model.ReputationLevelResource is ExperienceResource &&
                _model.Description.InfiniteReward.Reward is EmptyReward)
            {
                int currentLevelNumber = _model.ReputationLevelResource.IsMaxLevel
                    ? availableLevelIndex
                    : availableLevelIndex + 1;
                int maxIndex = Math.Min(availableLevelIndex, _model.ReputationLevelResource.MaxLevelIndex);
                return (currentLevelNumber, maxIndex);
            }

            return (availableLevelIndex + 1, availableLevelIndex);
        }

        // PORTED_RVA: 0x4f58654
        protected override void OnDeactivate()
        {
            Detach();
        }
    }
}
