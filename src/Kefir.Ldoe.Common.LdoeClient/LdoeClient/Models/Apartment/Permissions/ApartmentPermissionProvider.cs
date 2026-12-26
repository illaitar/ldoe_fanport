// PORTED_CLASS: LdoeClient.Models.Apartment.Permissions.ApartmentPermissionProvider
using Models.ApartmentBattlePlayerType;

namespace LdoeClient.Models.Apartment.Permissions
{
    public class ApartmentPermissionProvider : IApartmentPermissionProvider
    {
        private readonly IApartmentPermissionsModel _original;
        private readonly IApartmentPermissionInputModel _input;
        private bool _isInited;

        // PORTED_RVA: 0x8a66b44
        public ApartmentBattlePlayerType Permissions => _isInited ? _input.Input : _original.Permissions;

        // PORTED_RVA: 0x8a6690c
        public ApartmentPermissionProvider(IApartmentPermissionsModel original, IApartmentPermissionInputModel input)
        {
            _original = original;
            _input = input;
        }

        // PORTED_RVA: 0x8a66950
        private void OnInited()
        {
            _isInited = true;
        }

        // PORTED_RVA: 0x8a6695c
        public void AddListeners()
        {
            _input.Inited += OnInited;
        }

        // PORTED_RVA: 0x8a66a50
        public void RemoveListeners()
        {
            _input.Inited -= OnInited;
        }
    }
}
