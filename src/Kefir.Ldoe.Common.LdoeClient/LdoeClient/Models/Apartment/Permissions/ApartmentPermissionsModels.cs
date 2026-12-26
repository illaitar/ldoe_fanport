// PORTED_CLASS: LdoeClient.Models.Apartment.Permissions.ApartmentPermissionsModels
using LdoeClient.Models.Battle.Updater;
using Models.Entities;
using Models.Model.BattlePermissions;

namespace LdoeClient.Models.Apartment.Permissions
{
    public class ApartmentPermissionsModels : IApartmentPermissionsModels
    {
        private readonly ApartmentPermissionsModel _permissions;
        private readonly ApartmentPermissionProvider _provider;
        private readonly ApartmentPermissionInputModel _input;
        private readonly ApartmentPermissionSendModel _send;

        // PORTED_RVA: 0x8a685ac
        public IApartmentPermissionProvider Provider => _provider;

        // PORTED_RVA: 0x8a685b4
        public IApartmentPermissionInputModel Input => _input;

        // PORTED_RVA: 0x8a685bc
        public IApartmentPermissionSendModel Send => _send;

        // PORTED_RVA: 0x8a68270
        public ApartmentPermissionsModels(IUpdater<IUserTempEntity> updater, IBattlePermissions battlePermissions)
        {
            _permissions = new ApartmentPermissionsModel(battlePermissions, updater);
            _input = new ApartmentPermissionInputModel(updater.Entity.Context.Timers, 1500L);
            _provider = new ApartmentPermissionProvider(_permissions, _input);
            _send = new ApartmentPermissionSendModel(_input, _permissions);
        }

        // PORTED_RVA: 0x8a68544
        public void AddListeners()
        {
            _permissions.AddListeners();
            _provider.AddListeners();
            _send.AddListeners();
        }

        // PORTED_RVA: 0x8a68578
        public void RemoveListeners()
        {
            _permissions.RemoveListeners();
            _provider.RemoveListeners();
            _send.RemoveListeners();
        }
    }
}
