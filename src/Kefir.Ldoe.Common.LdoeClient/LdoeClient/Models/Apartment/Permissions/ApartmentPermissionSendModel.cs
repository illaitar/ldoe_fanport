// PORTED_CLASS: LdoeClient.Models.Apartment.Permissions.ApartmentPermissionSendModel
using System;
using Models.ApartmentBattlePlayerType;

namespace LdoeClient.Models.Apartment.Permissions
{
    public class ApartmentPermissionSendModel : IApartmentPermissionSendModel
    {
        private readonly IApartmentPermissionInputModel _input;
        private readonly IApartmentPermissionsModel _permissions;
        private bool _isInited;

        // PORTED_RVA: 0x8a66c54
        // PORTED_RVA: 0x8a66cf0
        public event Action EventNeedSend;

        // PORTED_RVA: 0x8a6770c
        public bool NeedSend => CanSend();

        // PORTED_RVA: 0x8a66d8c
        public ApartmentPermissionSendModel(IApartmentPermissionInputModel input, IApartmentPermissionsModel permissions)
        {
            _input = input;
            _permissions = permissions;
        }

        // PORTED_RVA: 0x8a66dd0
        private void OnInputInited()
        {
            _isInited = true;
        }

        // PORTED_RVA: 0x8a66ddc
        private void TrySend()
        {
            if (CanSend())
            {
                EventNeedSend?.Invoke();
            }
        }

        // PORTED_RVA: 0x8a66e10
        private bool CanSend()
        {
            return _permissions.Permissions != _input.Input && _permissions.PermissionSetCooldownTs.IsElapsed && _isInited;
        }

        // PORTED_RVA: 0x8a6703c
        private void OnPermissionInput(ApartmentBattlePlayerType type)
        {
            TrySend();
        }

        // PORTED_RVA: 0x8a67040
        private void OnPermissionSetCooldownTsElapsed()
        {
            TrySend();
        }

        // PORTED_RVA: 0x8a67044
        private void OnPermissionsChanged()
        {
            TrySend();
        }

        // PORTED_RVA: 0x8a67048
        public void AddListeners()
        {
            _input.Inited += OnInputInited;
            _input.PermissionInput += OnPermissionInput;
            _permissions.PermissionSetCooldownTs.Elapsed += OnPermissionSetCooldownTsElapsed;
            _permissions.PermissionsChanged += OnPermissionsChanged;
        }

        // PORTED_RVA: 0x8a673a4
        public void RemoveListeners()
        {
            _input.Inited -= OnInputInited;
            _input.PermissionInput -= OnPermissionInput;
            _permissions.PermissionSetCooldownTs.Elapsed -= OnPermissionSetCooldownTsElapsed;
            _permissions.PermissionsChanged -= OnPermissionsChanged;
        }
    }
}
