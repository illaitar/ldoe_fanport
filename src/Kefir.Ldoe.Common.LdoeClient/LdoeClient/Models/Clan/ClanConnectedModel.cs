// PORTED_CLASS: LdoeClient.Models.Clan.ClanConnectedModel
using System;
using Framework.Legacy.Ecs.Entity;
using Models.Model.BoolModel;

namespace LdoeClient.Models.Clan
{
    public class ClanConnectedModel : IClanConnectedModel
    {
        private readonly IEntity _entity;
        private bool _isConnected;
        private bool _isWhole;

        // PORTED_RVA: 0x89ca5e0
        // PORTED_RVA: 0x89ca67c
        public event Action Changed;

        // PORTED_RVA: 0x89ca844
        private IBoolModel FieldClanConnected => _entity.Get<IBoolModel>("clan_connected");

        // PORTED_RVA: 0x89cab84
        public bool IsConnected => _isConnected;

        // PORTED_RVA: 0x89ca718
        public ClanConnectedModel(IEntity entity)
        {
            _entity = entity;
        }

        // PORTED_RVA: 0x89ca748
        public void AddListener()
        {
            FieldClanConnected.ValueChanged += OnClanConnectedChanged;
        }

        // PORTED_RVA: 0x89ca918
        public void RemoveListener()
        {
            FieldClanConnected.ValueChanged -= OnClanConnectedChanged;
        }

        // PORTED_RVA: 0x89caa18
        public void Whole()
        {
            _isWhole = true;
            TryClanConnectedChanged();
        }

        // PORTED_RVA: 0x89cab10
        private void OnClanConnectedChanged(IBoolModel model, bool oldValue, bool newValue)
        {
            if (oldValue != newValue)
            {
                if (newValue)
                {
                    TryClanConnectedChanged();
                }
                else
                {
                    _isWhole = false;
                    SetConnection(false);
                }
            }
        }

        // PORTED_RVA: 0x89caa24
        private void TryClanConnectedChanged()
        {
            if (FieldClanConnected.Value && _isWhole)
            {
                SetConnection(true);
            }
        }

        // PORTED_RVA: 0x89cab54
        private void SetConnection(bool isConnected)
        {
            if (_isConnected != isConnected)
            {
                _isConnected = isConnected;
                Changed?.Invoke();
            }
        }
    }
}
