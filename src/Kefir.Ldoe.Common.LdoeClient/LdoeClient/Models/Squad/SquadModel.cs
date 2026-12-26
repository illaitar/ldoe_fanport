// PORTED_CLASS: LdoeClient.Models.Squad.SquadModel
using System;
using Framework.Legacy.Core.Now;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using LdoeClient.Models.Fields.Base;
using LdoeClient.Models.Fields.Predicted;
using Models.Entities;
using Models.Model.SquadLocationDescription;
using Models.Model.SquadSettingsDescription;

namespace LdoeClient.Models.Squad
{
    public class SquadModel : ISquadModel
    {
        private readonly IPredictionUpdater<IUserTempEntity> _userTempUpdater;
        private readonly ISquadSettingsDescription _squadSettingsDescription;
        private readonly INow _now;
        private readonly IPredictedField<long> _readyCheckTimeoutPredictedField;
        private readonly SelectedField<ISquadLocationDescription> _inviteLocationField;
        private ISquadLocationModel _hostLocation;
        private bool _lastIsReadyCheckInProgress;

        // PORTED_RVA: 0x896085c
        public event Action HostLocationChanged;

        // PORTED_RVA: 0x8960994
        public event Action ReadyCheckStartRequestReceived;

        // PORTED_RVA: 0x8960acc
        public event Action ReadyCheckInProgressChanged;

        // PORTED_RVA: 0x8961858
        public ISquadLocationModel HostLocation => _hostLocation;

        // PORTED_RVA: 0x89611a0
        public bool ReadyCheckInProgress => _inviteLocationField.Value != null || _now.Get < _readyCheckTimeoutPredictedField.Value;

        // PORTED_RVA: 0x8961860
        public long ReadyCheckTimeRemaining => _readyCheckTimeoutPredictedField.Value - (long)_now.Get;

        // PORTED_RVA: 0x896199c
        public IPredictedField<long> ReadyCheckPredictedTimeoutField => _readyCheckTimeoutPredictedField;

        // PORTED_RVA: 0x8960c04
        public SquadModel(IPredictionUpdater<IUserTempEntity> userTempUpdater, ISquadSettingsDescription squadSettingsDescription, INow now)
        {
            _userTempUpdater = userTempUpdater;
            _squadSettingsDescription = squadSettingsDescription;
            _now = now;
            _readyCheckTimeoutPredictedField = new LongPredictedField(userTempUpdater, userTempUpdater.Entity.SquadReadyCheckTimeout);
            _inviteLocationField = new SelectedField<ISquadLocationDescription>(userTempUpdater, userTempUpdater.Entity.SquadLocation);
        }

        // PORTED_RVA: 0x8960ed8
        public void SetHostLocation(ISquadLocationModel location)
        {
            ISquadLocationModel prev = _hostLocation;
            _hostLocation = location;
            if (prev != _hostLocation)
            {
                HostLocationChanged?.Invoke();
            }
        }

        // PORTED_RVA: 0x8960f30
        public void StartReadyCheck()
        {
            if (ReadyCheckInProgress)
            {
                return;
            }

            _readyCheckTimeoutPredictedField.Predict((long)_now.Get + _squadSettingsDescription.ReadyCheckTimeout);
            _userTempUpdater.CompletePrediction();
            ReadyCheckStartRequestReceived?.Invoke();
        }

        // PORTED_RVA: 0x89612ec
        public void ReadyCheckStartFail()
        {
            _readyCheckTimeoutPredictedField.ClearPrediction();
            _userTempUpdater.CompletePrediction();
        }

        // PORTED_RVA: 0x8961408
        public void AddListener()
        {
            _readyCheckTimeoutPredictedField.AddListener();
            _inviteLocationField.AddListener();
            _readyCheckTimeoutPredictedField.ValueChanged += OnReadyCheckChange;
            _inviteLocationField.ValueChanged += OnInviteLocationChange;
            _lastIsReadyCheckInProgress = ReadyCheckInProgress;
        }

        // PORTED_RVA: 0x8961604
        public void RemoveListener()
        {
            _readyCheckTimeoutPredictedField.RemoveListener();
            _inviteLocationField.RemoveListener();
            _readyCheckTimeoutPredictedField.ValueChanged -= OnReadyCheckChange;
            _inviteLocationField.ValueChanged -= OnInviteLocationChange;
        }

        // PORTED_RVA: 0x89617f4
        private void OnInviteLocationChange(string entityid, ISquadLocationDescription oldvalue, ISquadLocationDescription newvalue)
        {
            CallReadyCheckInProgressChanged();
        }

        // PORTED_RVA: 0x8961854
        private void OnReadyCheckChange(string entityid, long oldvalue, long newvalue)
        {
            CallReadyCheckInProgressChanged();
        }

        // PORTED_RVA: 0x89617f8
        private void CallReadyCheckInProgressChanged()
        {
            if (_lastIsReadyCheckInProgress != ReadyCheckInProgress)
            {
                _lastIsReadyCheckInProgress = ReadyCheckInProgress;
                ReadyCheckInProgressChanged?.Invoke();
            }
        }
    }
}
