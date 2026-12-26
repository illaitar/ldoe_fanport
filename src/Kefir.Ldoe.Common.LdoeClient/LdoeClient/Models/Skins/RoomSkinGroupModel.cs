// PORTED_CLASS: LdoeClient.Models.Skins.RoomSkinGroupModel
using LdoeClient.Models.Battle.Updater;
using Models.Entities;

namespace LdoeClient.Models.Skins
{
    public class RoomSkinGroupModel : IRoomSkinGroupModel
    {
        private readonly RoomSkinModel _wall;
        private readonly RoomSkinModel _floor;

        // PORTED_RVA: 0x896429c
        public IRoomSkinModel Wall => _wall;

        // PORTED_RVA: 0x89642a4
        public IRoomSkinModel Floor => _floor;

        // PORTED_RVA: 0x8963674
        public RoomSkinGroupModel(IUpdater<IUserEntity> updater)
        {
            _wall = new RoomSkinModel(updater, updater.Entity.RoomSkins["wall"]);
            _floor = new RoomSkinModel(updater, updater.Entity.RoomSkins["floor"]);
        }

        // PORTED_RVA: 0x8963ab4
        public void AddListeners()
        {
            _wall.AddListeners();
            _floor.AddListeners();
        }

        // PORTED_RVA: 0x8964088
        public void RemoveListeners()
        {
            _wall.RemoveListeners();
            _floor.RemoveListeners();
        }
    }
}
