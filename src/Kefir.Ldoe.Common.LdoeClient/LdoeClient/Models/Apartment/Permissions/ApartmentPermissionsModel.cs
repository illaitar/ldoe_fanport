// PORTED_CLASS: LdoeClient.Models.Apartment.Permissions.ApartmentPermissionsModel
using System;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using LdoeClient.Models.Fields.Base;
using Models.ApartmentBattlePlayerType;
using Models.Entities;
using Models.Model.BattlePermissions;

namespace LdoeClient.Models.Apartment.Permissions
{
    public class ApartmentPermissionsModel : IApartmentPermissionsModel
    {
        private readonly IField<ApartmentBattlePlayerType> _permissions;
        private readonly LongTsModel _permissionSetCooldownTs;

        // PORTED_RVA: 0x8a67710
        // PORTED_RVA: 0x8a677ac
        public event Action PermissionsChanged;

        // PORTED_RVA: 0x8a67fcc
        public ApartmentBattlePlayerType Permissions => _permissions.Value;

        // PORTED_RVA: 0x8a68070
        public ILongTsModel PermissionSetCooldownTs => _permissionSetCooldownTs;

        // PORTED_RVA: 0x8a67848
        // PORTED_RVA: 0x8a68078
        // PORTED_RVA: 0x8a68120
        // PORTED_RVA: 0x8a681cc
        public ApartmentPermissionsModel(IBattlePermissions permissions, IUpdater<IUserTempEntity> updater)
        {
            _permissions = new GenericField<IBattlePermissions, ApartmentBattlePlayerType>(
                updater,
                handler => permissions.ValueChanged += handler,
                handler => permissions.ValueChanged -= handler,
                () => permissions.Value);
            _permissionSetCooldownTs = new LongTsModel(
                new LongField(updater, updater.Entity.ApartmentPermissionsCooldownTs),
                updater.Entity.Context.Timers);
        }

        // PORTED_RVA: 0x8a67cb8
        private void OnValueChanged(string entityId, ApartmentBattlePlayerType oldValue, ApartmentBattlePlayerType newValue)
        {
            PermissionsChanged?.Invoke();
        }

        // PORTED_RVA: 0x8a67cd4
        public void AddListeners()
        {
            _permissions.AddListener();
            _permissions.ValueChanged += OnValueChanged;
            _permissionSetCooldownTs.AddListeners();
        }

        // PORTED_RVA: 0x8a67e4c
        public void RemoveListeners()
        {
            _permissions.RemoveListener();
            _permissions.ValueChanged -= OnValueChanged;
            _permissionSetCooldownTs.RemoveListeners();
        }
    }
}
