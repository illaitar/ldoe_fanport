// PORTED_CLASS: LdoeClient.Models.Battle.UserBattleModel
using System;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using LdoeClient.Models.Fields.Base;
using LdoeClient.Models.Fields.Predicted;
using Models.Entities;

namespace LdoeClient.Models.Battle
{
    public class UserBattleModel : AbstractUserModel, IUserBattleModel, IAbstractUserModel, IListener
    {
        private readonly IPredictionUpdater<IUserTempEntity> _updater;
        private readonly IUserTempEntity _entity;
        private readonly BoolField _connectedField;
        private readonly StringField _roomChanged;
        private readonly IPredictedField<bool> _requestingPredictedField;

        // PORTED_RVA: 0x8a18150
        public event Action<bool> ConnectedChanged;

        // PORTED_RVA: 0x8a182b0
        public event Action<string> RoomChanged;

        // PORTED_RVA: 0x8a18bbc
        public bool IsBattleFound => !string.IsNullOrEmpty(Room);

        // PORTED_RVA: 0x8a18c24
        public IField<bool> RequestingField => _requestingPredictedField;

        // PORTED_RVA: 0x8a18c2c
        public bool Connected => _connectedField.Value;

        // PORTED_RVA: 0x8a18bdc
        public string Room => GetString("room");

        // PORTED_RVA: 0x8a18410
        public UserBattleModel(IPredictionUpdater<IUserTempEntity> updater)
        {
            _updater = updater;
            _entity = updater.Entity;
            _connectedField = new BoolField(updater, _entity.Connected);
            _roomChanged = new StringField(updater, _entity.Strings["room"]);
            _requestingPredictedField = new BoolPredictedField(updater, _entity.Requesting);
        }

        // PORTED_RVA: 0x8a187a4
        public void PredictRequesting(bool value)
        {
            _requestingPredictedField.Predict(value);
            _updater.CompletePrediction();
        }

        // PORTED_RVA: 0x8a188c4
        public void ClearPrediction()
        {
            _requestingPredictedField.ClearPrediction();
            _updater.CompletePrediction();
        }

        // PORTED_RVA: 0x8a189e0
        private void OnConnectedChanged(string entityid, bool oldvalue, bool newValue)
        {
            ConnectedChanged?.Invoke(newValue);
        }

        // PORTED_RVA: 0x8a18a00
        private void OnRoomChanged(string entityId, string olvValue, string newValue)
        {
            RoomChanged?.Invoke(newValue);
        }

        // PORTED_RVA: 0x8a18a20
        private string GetString(string name)
        {
            return _entity.Strings[name].Value;
        }

        // PORTED_RVA: 0x8a18c48
        public void AddListener()
        {
            _connectedField.AddListener();
            _connectedField.ValueChanged += OnConnectedChanged;
            _requestingPredictedField.AddListener();
            _roomChanged.AddListener();
            _roomChanged.ValueChanged += OnRoomChanged;
        }

        // PORTED_RVA: 0x8a18df8
        public void RemoveListener()
        {
            _connectedField.RemoveListener();
            _connectedField.ValueChanged -= OnConnectedChanged;
            _requestingPredictedField.RemoveListener();
            _roomChanged.RemoveListener();
            _roomChanged.ValueChanged -= OnRoomChanged;
        }
    }
}
