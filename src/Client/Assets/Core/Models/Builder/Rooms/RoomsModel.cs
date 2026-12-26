// PORTED_CLASS: Assets.Core.Models.Builder.Rooms.RoomsModel
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.BuildingCollections.GradableBuildings;
using Assets.Core.Models.Builder.Grade;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Location;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Users;
using Client.Models.References;
using Framework.Legacy.Core.Awaiter;
using Models.Unit;
using UnityEngine;

namespace Assets.Core.Models.Builder.Rooms
{
    public class RoomsModel : IRoomsModel, IEnumerable<IRoom>, IEnumerable, IModel, ISerializableObject
    {
        private readonly IBuilderModel _builderModel;
        private readonly RoomGraph _graph;
        private readonly LocationDescription _locationDescription;
        private List<IRoom> _rooms;
        private bool _inProcess;
        private readonly AnalyticsManager _analytics;
        private Dictionary<IRoom, string> _roomsSpecialization;
        private readonly References _references;
        private readonly EntityContext _context;
        private readonly LocationModel _location;
        private const string _buildNewRoomRewardId = "build_new_room_reward";

        // PORTED_RVA: 0x5ebe98c
        // PORTED_RVA: 0x5ebea28
        public event Action Changed;

        // PORTED_RVA: 0x5ebeac4
        public bool IsSerializable => false;

        // PORTED_RVA: 0x5ebeacc
        public RoomsModel(EntityContext context, References references, LocationModel location)
        {
            _location = location;
            _context = context;
            _builderModel = _location.BuilderModel;
            _locationDescription = _location.Description;
            _analytics = _context.AnalyticsManager;
            _references = references;
            _graph = new RoomGraph(_context, _builderModel, _locationDescription);
            _rooms = new List<IRoom>();
            _roomsSpecialization = new Dictionary<IRoom, string>();
        }

        // PORTED_RVA: 0x5ebec7c
        public void Attach()
        {
            _builderModel.OnAddGradeBuildingWithDescription += OnBuildingBuilt;
            _builderModel.Foundations.Removed += OnBuildingRemoved;
            _builderModel.Walls.Removed += OnBuildingRemoved;
            foreach (var room in _rooms)
            {
                room.Init();
                room.Changed += OnRoomChanged;
            }

            _location.TriggerChanged += OnLocationTriggerChanged;
        }

        // PORTED_RVA: 0x5ebf218
        public void Detach()
        {
            _builderModel.OnAddGradeBuildingWithDescription -= OnBuildingBuilt;
            _builderModel.Foundations.Removed -= OnBuildingRemoved;
            _builderModel.Walls.Removed -= OnBuildingRemoved;
            foreach (var room in _rooms)
            {
                room.Changed -= OnRoomChanged;
                room.Dispose();
            }

            _location.TriggerChanged -= OnLocationTriggerChanged;
        }

        // PORTED_RVA: 0x5ebf7b4
        private void OnRoomChanged(IRoom room)
        {
            var info = room.GetRoomInfo();
            if (room.WasBroken)
            {
                RebuildRooms();
                return;
            }

            if (_roomsSpecialization[room] != info.Item1)
            {
                SendRoomChangeSpecializationAnalytics(_roomsSpecialization[room], room);
                _roomsSpecialization[room] = info.Item1;
            }

            CallChanged();
        }

        // PORTED_RVA: 0x5ebfda4
        private void OnLocationTriggerChanged(string triggerid, bool value)
        {
            UpdateRoomsInfo();
        }

        // PORTED_RVA: 0x5ebff48
        private List<ValueTuple<string, int>> GetRoomSizeSpecializations()
        {
            var result = new List<ValueTuple<string, int>>(_rooms.Count);
            foreach (var room in _rooms)
            {
                result.Add((room.GetRoomInfo().Item1, room.Foundations.Count));
            }

            return result;
        }

        // PORTED_RVA: 0x5ec02f4
        public async IAwaiter<Unit> BuildRooms()
        {
            if (_inProcess)
            {
                return Unit.unit;
            }

            _inProcess = true;
            await Task.Yield();
            await Task.Yield();
            await Task.Yield();
            _inProcess = false;

            _roomsSpecialization.Clear();
            foreach (var room in _rooms)
            {
                room.Dispose();
                room.Changed -= OnRoomChanged;
            }

            _rooms = _graph.BuildRooms(true);
            foreach (var room in _rooms)
            {
                _roomsSpecialization.Add(room, room.GetRoomInfo().Item1);
                room.Init();
                room.Changed += OnRoomChanged;
            }

            CallChanged();
            return Unit.unit;
        }

        // PORTED_RVA: 0x5ebf988
        private async void RebuildRooms()
        {
            var oldRooms = GetRoomSizeSpecializations();
            await BuildRooms();
            var newRooms = GetRoomSizeSpecializations();
            var diff = FindNewAndDeletedRooms(oldRooms, newRooms);
            SendRebuildRoomsAnalytics(diff.Item1, diff.Item2);
            TryAwardForBuildingRoom(diff.Item2);
        }

        // PORTED_RVA: 0x5ebfda8
        private void UpdateRoomsInfo()
        {
            foreach (var room in _rooms)
            {
                room.GetRoomInfo();
            }
        }

        // PORTED_RVA: 0x5ec03bc
        private void SendRebuildRoomsAnalytics(List<ValueTuple<string, int>> removedRooms, List<ValueTuple<string, int>> newRooms)
        {
            foreach (var room in removedRooms)
            {
                if (room.Item1 != "free")
                {
                    _analytics.CustomTrack(true, true, "new_base", "room", "break", room.Item2, room.Item1);
                }
            }

            foreach (var room in newRooms)
            {
                if (room.Item1 != "free")
                {
                    _analytics.CustomTrack(true, true, "new_base", "room", "build", room.Item2, room.Item1);
                }
            }
        }

        // PORTED_RVA: 0x5ec06a8
        private void TryAwardForBuildingRoom(List<ValueTuple<string, int>> newRooms)
        {
            if (newRooms.Count < 1)
            {
                return;
            }

            _references.Rewards[_buildNewRoomRewardId].Reward.Award(_context.Player, _context.Arguments);
        }

        // PORTED_RVA: 0x5ebfd88
        private void CallChanged()
        {
            Changed?.Invoke();
        }

        // PORTED_RVA: 0x5ec0868
        public void DrawDebugRooms()
        {
            foreach (var room in _rooms)
            {
                var color = new Color(UnityEngine.Random.value, UnityEngine.Random.value, UnityEngine.Random.value, 1f);
                foreach (var node in room.RoomNodes)
                {
                    node.DrawDebugBound(_locationDescription, color, 10f, 1f);
                }
            }
        }

        // PORTED_RVA: 0x5ec0f50
        private void OnBuildingBuilt(IGradeDescription building)
        {
            RebuildRooms();
        }

        // PORTED_RVA: 0x5ec0f54
        private void OnBuildingRemoved(IGradableBuildingsCollection buildingsCollection, IGradableBuilding building)
        {
            RebuildRooms();
        }

        // PORTED_RVA: 0x5ec0f58
        public IRoom GetRoom(int x, int y)
        {
            for (int i = 0; i < _rooms.Count; i++)
            {
                var room = _rooms[i];
                if (room.ContainsPosition(x, y))
                {
                    return room;
                }
            }

            return null;
        }

        // PORTED_RVA: 0x5ec107c
        public IEnumerator<IRoom> GetEnumerator()
        {
            return _rooms.GetEnumerator();
        }

        // PORTED_RVA: 0x5ec110c
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // PORTED_RVA: 0x5ec1110
        private ValueTuple<List<ValueTuple<string, int>>, List<ValueTuple<string, int>>> FindNewAndDeletedRooms(List<ValueTuple<string, int>> oldRoomsSizes, List<ValueTuple<string, int>> newRoomsSizes)
        {
            var removed = new List<ValueTuple<string, int>>();
            var added = new List<ValueTuple<string, int>>();
            foreach (var oldRoom in oldRoomsSizes)
            {
                var match = newRoomsSizes.Find(tuple => tuple.Item1 == oldRoom.Item1 && tuple.Item2 == oldRoom.Item2);
                if (match.Item1 == null && match.Item2 == 0)
                {
                    removed.Add((oldRoom.Item1, oldRoom.Item2));
                }
                else
                {
                    newRoomsSizes.Remove(match);
                }
            }

            foreach (var newRoom in newRoomsSizes)
            {
                added.Add((newRoom.Item1, newRoom.Item2));
            }

            return (removed, added);
        }

        // PORTED_RVA: 0x5ebfa2c
        private void SendRoomChangeSpecializationAnalytics(string oldSpecialization, IRoom room)
        {
            var info = room.GetRoomInfo();
            if (oldSpecialization == "free")
            {
                _analytics.CustomTrack(true, true, "new_base", "room", "build", room.Foundations.Count, info.Item1);
            }
            else if (info.Item1 == "free")
            {
                _analytics.CustomTrack(true, true, "new_base", "room", "break", room.Foundations.Count, oldSpecialization);
            }
        }

        // PORTED_RVA: 0x5ec15d8
        public void Serialize(ISerializeWriter writer)
        {
            throw new NotImplementedException();
        }
    }
}
