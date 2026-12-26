// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.PoliceStation.PoliceStationWavesTerminalController
using System.Globalization;

namespace Assets.Core.Game.Battle.Location.Generation.PoliceStation
{
    public class PoliceStationWavesTerminalController : global::Assets.Core.Game.Battle.Location.Generation.UseDecorControllerBase
    {
        public global::TMPro.TextMeshPro ScreenText;
        private global::Assets.Core.Models.Resources.IResource _waveCounter;

        // PORTED_RVA: 0x4ae23a4
        public override float Radius => 0.8f;

        // PORTED_RVA: 0x4ae23b0
        public override string ControllerTag => "police_station_waves_terminal";

        // PORTED_RVA: 0x4ae23f0
        public override void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Models.Users.LocationModel location, global::Assets.Core.Models.DecorObjects.Views.LocationDecorObjectView view)
        {
            base.Init(manager, battleController, location, view);
            _waveCounter = LocationModel.Resources["police_wave_count"];
            _waveCounter.AmountChanged += OnWaveChanged;
            LocationModel.TriggerChanged += OnLocationChanged;
            CheckAvailabilities();
            DrawWaveCount();
        }

        // PORTED_RVA: 0x4ae27c8
        private void OnLocationChanged(string triggerId, bool value)
        {
            if (triggerId == "waves_terminal_available")
            {
                CheckAvailabilities();
            }
        }

        // PORTED_RVA: 0x4ae2628
        private void CheckAvailabilities()
        {
            ScreenText.enabled = LocationModel.CheckTrigger("waves_terminal_available");
        }

        // PORTED_RVA: 0x4ae283c
        private void OnWaveChanged(global::Assets.Core.Models.Resources.IResource resource, double oldvalue, double newvalue)
        {
            DrawWaveCount();
        }

        // PORTED_RVA: 0x4ae2694
        private void DrawWaveCount()
        {
            string wave = _waveCounter.GetAmount().ToString(CultureInfo.InvariantCulture);
            ScreenText.text = wave;
            GameManager.AnalyticsManager.SendPoliceStationWaveTrigger(wave);
        }

        // PORTED_RVA: 0x4ae2840
        public override void Dispose()
        {
            if (_waveCounter != null)
            {
                _waveCounter.AmountChanged -= OnWaveChanged;
            }
            LocationModel.TriggerChanged -= OnLocationChanged;
            base.Dispose();
        }

        // PORTED_RVA: 0x4ae29a0
        public PoliceStationWavesTerminalController()
        {
        }
    }
}
