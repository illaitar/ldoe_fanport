// PORTED_CLASS: LdoeClient.Models.Builder.BuilderRoomsSkinModel
using System;
using System.Collections.Generic;
using LdoeClient.Models.Battle.Updater;
using Models.Entities;
using Models.Model.BuilderRoom;

namespace LdoeClient.Models.Builder
{
    public class BuilderRoomsSkinModel : IBuilderSkinsModel, IBuilderRoomsSkinPredictionModel
    {
        private readonly Dictionary<string, BuilderRoomSkinModel> _roomModels;

        // PORTED_RVA: 0x89f08c0
        public event Action AnyRoomChanged;

        // PORTED_RVA: 0x89f12b4
        public IEnumerable<IBuilderRoomSkinPredictionModel> Rooms => _roomModels.Values;

        // PORTED_RVA: 0x89f09f8
        public BuilderRoomsSkinModel(IUpdater<IBattleWorldEntity> updater)
        {
            _roomModels = new Dictionary<string, BuilderRoomSkinModel>();
            foreach (IBuilderRoom room in updater.Entity.BuilderRooms)
            {
                BuilderRoomSkinModel roomModel = new BuilderRoomSkinModel(updater, room);
                _roomModels.Add(room.Id, roomModel);
            }
        }

        // PORTED_RVA: 0x89f0ed8
        private void OnRoomChange()
        {
            AnyRoomChanged?.Invoke();
        }

        // PORTED_RVA: 0x89f0ef4
        public void AddListeners()
        {
            foreach (BuilderRoomSkinModel roomModel in _roomModels.Values)
            {
                roomModel.AddListeners();
                roomModel.AnyRoomSkinChanged += OnRoomChange;
            }
        }

        // PORTED_RVA: 0x89f10a8
        public void RemoveListeners()
        {
            foreach (BuilderRoomSkinModel roomModel in _roomModels.Values)
            {
                roomModel.RemoveListeners();
                roomModel.AnyRoomSkinChanged -= OnRoomChange;
            }
        }

        // PORTED_RVA: 0x89f125c
        public IBuilderRoomSkinModel GetRoomModel(string roomId)
        {
            return _roomModels[roomId];
        }
    }
}
