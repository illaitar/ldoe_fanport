// PORTED_CLASS: LdoeClient.Models.Builder.BuilderRoomSkinModel
using System;
using System.Collections.Generic;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using Models.Entities;
using Models.Model.BuilderRoom;

namespace LdoeClient.Models.Builder
{
    public class BuilderRoomSkinModel : IBuilderRoomSkinModel, IBuilderRoomSkinPredictionModel
    {
        private readonly IBuilderRoom _room;
        private readonly BuilderRoomSkinPartModel _wall;
        private readonly BuilderRoomSkinPartModel _floor;
        private readonly IEnumerable<BuilderRoomSkinPartModel> _parts;

        // PORTED_RVA: 0x89ef098
        public event Action AnyRoomSkinChanged;

        // PORTED_RVA: 0x89efff0
        public string Room => _room.Id;

        // PORTED_RVA: 0x89f0090
        IBuilderRoomSkinPartModel IBuilderRoomSkinModel.Wall => _wall;

        // PORTED_RVA: 0x89f0098
        IBuilderRoomSkinPartModel IBuilderRoomSkinModel.Floor => _floor;

        // PORTED_RVA: 0x89f00a0
        IBuilderRoomSkinPartPredictionModel IBuilderRoomSkinPredictionModel.Wall => _wall;

        // PORTED_RVA: 0x89f00a8
        IBuilderRoomSkinPartPredictionModel IBuilderRoomSkinPredictionModel.Floor => _floor;

        // PORTED_RVA: 0x89ef1d0
        public BuilderRoomSkinModel(IUpdater<IBattleWorldEntity> updater, IBuilderRoom room)
        {
            _room = room;
            _parts = new BuilderRoomSkinPartModel[]
            {
                _wall = new BuilderRoomSkinPartModel(new GenericField<IBuilderRoom, string>(
                    updater,
                    handler => room.WallSkinChanged += handler,
                    handler => room.WallSkinChanged -= handler,
                    () => room.WallSkin)),
                _floor = new BuilderRoomSkinPartModel(new GenericField<IBuilderRoom, string>(
                    updater,
                    handler => room.FloorSkinChanged += handler,
                    handler => room.FloorSkinChanged -= handler,
                    () => room.FloorSkin))
            };
        }

        // PORTED_RVA: 0x89ef5ac
        private void OnRoomSkinChange()
        {
            AnyRoomSkinChanged?.Invoke();
        }

        // PORTED_RVA: 0x89ef5c8
        public void AddListeners()
        {
            foreach (BuilderRoomSkinPartModel part in _parts)
            {
                part.AddListeners();
                part.SkinChanged += OnRoomSkinChange;
            }
        }

        // PORTED_RVA: 0x89efad8
        public void RemoveListeners()
        {
            foreach (BuilderRoomSkinPartModel part in _parts)
            {
                part.RemoveListeners();
                part.SkinChanged -= OnRoomSkinChange;
            }
        }
    }
}
