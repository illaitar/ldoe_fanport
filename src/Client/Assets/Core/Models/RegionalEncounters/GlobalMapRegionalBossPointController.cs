// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.GlobalMapRegionalBossPointController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.GlobalMap;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Manager;
using Assets.Core.Models.Users;
using Assets.Core.UI.Common.TimerView;
using Assets.Core.UI.Common.TimerView.Formatters;
using Assets.Core.UI.Common.TimerView.Timers;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class GlobalMapRegionalBossPointController : GlobalMapRegionalEncounterPointController
    {
        private readonly GlobalMapRegionalBossPointContainer _bossPointContainer;
        private RegionalEncountersModel _model;
        private TimerViewController _endOfCycleViewController;

        // PORTED_RVA: 0x5e1b29c
        public GlobalMapRegionalBossPointController(GameManager manager, GlobalMapUiController globalMapUiController, Player player, GlobalMapPlayerModelView playerModelView, GlobalMapLocationDescription locationDescription, GlobalMapRegionalBossPointContainer container)
            : base(manager, globalMapUiController, player, playerModelView, locationDescription, container)
        {
            _bossPointContainer = container;
        }

        // PORTED_RVA: 0x5e1b30c
        public override void Setup(RegionalEncountersModel model, GlobalMapPointController parentController)
        {
            base.Setup(model, parentController);
            _model = model;
            _bossPointContainer.SetBossState(model.CurrentBossState);
            RefreshEndOfCycleTimer();
            model.BossStateChanged += OnBossStateChanged;
        }

        // PORTED_RVA: 0x5e1b7d4
        private void OnBossStateChanged(RegionalEncountersModel.BossState bossState)
        {
            _bossPointContainer.SetBossState(bossState);
            RefreshEndOfCycleTimer();
        }

        // PORTED_RVA: 0x5e1b42c
        private void RefreshEndOfCycleTimer()
        {
            if (_model.EndOfCycleTimer == null)
            {
                _bossPointContainer.EndOfCycleTimerView.SetActive(false);
                _endOfCycleViewController?.Deactivate();
                _endOfCycleViewController = null;
                return;
            }

            IEndOfCycleLocalTimerDurationDescription duration = _model.Description.BossStage.EndOfCycleLocalTimerDuration;
            string bodyTerm = _model.IsBossKilled ? duration.AfterBossKillBodyTerm : duration.BodyTerm;
            DescriptiveTimerViewFormatter formatter = new DescriptiveTimerViewFormatter(bodyTerm, new SimpleTimerViewFormatter());
            if (_endOfCycleViewController != null)
            {
                _endOfCycleViewController.SetFormatter(formatter);
                return;
            }

            LocalTimer timer = new LocalTimer(_model.EndOfCycleTimer);
            _endOfCycleViewController = new TimerViewController(_manager, timer, _bossPointContainer.EndOfCycleTimerView, formatter, duration.CompletionTerm);
            _endOfCycleViewController.Activate();
        }

        // PORTED_RVA: 0x5e1b808
        public override void Detach()
        {
            base.Detach();
            _model.BossStateChanged -= OnBossStateChanged;
            _endOfCycleViewController?.Deactivate();
        }
    }
}
