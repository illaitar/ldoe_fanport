// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.RegionalEncountersAnalyticsSender
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Any;
using Assets.Core.Manager;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class RegionalEncountersAnalyticsSender : BaseCoreController
    {
        private readonly AnalyticsManager _analyticsManager;
        private readonly RegionalEncountersModel _model;
        private readonly EncountersStageModel _encountersStageModel;
        private readonly BossStageModel _bossStageModel;
        private bool _isAutoPassingEncounterComplete;

        // PORTED_RVA: 0x5e0804c
        public RegionalEncountersAnalyticsSender(AnalyticsManager analyticsManager, RegionalEncountersModel model, EncountersStageModel encountersStageModel, BossStageModel bossStageModel)
        {
            _analyticsManager = analyticsManager;
            _model = model;
            _encountersStageModel = encountersStageModel;
            _bossStageModel = bossStageModel;
        }

        // PORTED_RVA: 0x5e080c0
        protected override void OnActivate()
        {
            _encountersStageModel.ActiveEncounterCompleted += OnActiveEncounterCompleted;
            _encountersStageModel.BossAccessUnlocked += OnBossAccessUnlocked;
            if (_bossStageModel != null)
            {
                _bossStageModel.BossKilled += OnBossKilled;
            }
        }

        // PORTED_RVA: 0x5e082c4
        public void BeginAutoPassingEncounterComplete()
        {
            _isAutoPassingEncounterComplete = true;
        }

        // PORTED_RVA: 0x5e082d0
        public void EndAutoPassingEncounterComplete()
        {
            _isAutoPassingEncounterComplete = false;
        }

        // PORTED_RVA: 0x5e082d8
        private void OnActiveEncounterCompleted(EncountersStageDescription _, ValueTuple<string, string, int, double> encounterInfo)
        {
            string locationId = encounterInfo.Item1;
            string questId = encounterInfo.Item2;
            double additionalResourceAmount = encounterInfo.Item4;
            double? additionalResource = !string.IsNullOrEmpty(_model.Description.AdditionalResource)
                ? additionalResourceAmount
                : null;
            _analyticsManager.SendBossSystemEncounterComplete(
                _model.Description.AnalyticsCategory,
                _isAutoPassingEncounterComplete,
                questId,
                locationId,
                additionalResource);
        }

        // PORTED_RVA: 0x5e083b4
        private void OnBossAccessUnlocked(EncountersStageModel.BossAccessUnlockMethod method)
        {
            BossStageDescription bossStage = _model.Description.BossStage;
            if (_model.CurrentBossState == RegionalEncountersModel.BossState.Unlocked || bossStage == null)
            {
                return;
            }

            _analyticsManager.SendBossSystemBossAccessUnlock(
                _model.Description.AnalyticsCategory,
                bossStage.Quest,
                bossStage.Location,
                method);
        }

        // PORTED_RVA: 0x5e08430
        private void OnBossKilled(double additionalResourceAmount)
        {
            BossStageDescription bossStage = _model.Description.BossStage;
            double? additionalResource = !string.IsNullOrEmpty(_model.Description.AdditionalResource)
                ? additionalResourceAmount
                : null;
            _analyticsManager.SendBossSystemBossKill(
                _model.Description.AnalyticsCategory,
                bossStage.Quest,
                bossStage.Location,
                additionalResource);
        }

        // PORTED_RVA: 0x5e08510
        protected override void OnDeactivate()
        {
            _encountersStageModel.ActiveEncounterCompleted -= OnActiveEncounterCompleted;
            _encountersStageModel.BossAccessUnlocked -= OnBossAccessUnlocked;
            if (_bossStageModel != null)
            {
                _bossStageModel.BossKilled -= OnBossKilled;
            }
        }
    }
}
