// PORTED_CLASS: LdoeClient.Models.GlobalMap.Road.GlobalMapRoadsModel
using System.Collections.Generic;
using System.Linq;
using LdoeClient.Models.Battle;
using LdoeClient.Models.Clan;
using LdoeClient.Models.Dormitory;
using LdoeClient.Models.Fields.Base;
using LdoeClient.Utils;
using Models.Model.MapPoint;

namespace LdoeClient.Models.GlobalMap.Road
{
    public class GlobalMapRoadsModel : IGlobalMapRoadsModel, IListener
    {
        private readonly IGlobalMapUserModel _globalMapPlayer;
        private readonly IList<IRoadModel> _roadsPool;
        private readonly HomeModel _homeModel;
        private readonly IClanMembersModel _clanMembers;
        private readonly DormitoryMembersModel _dormitoryMembers;
        private readonly ITickModel _tickModel;
        private readonly IMapPointsModel _mapPointsModel;
        private readonly IPlayerUidProvider _playerUidProvider;
        private readonly IDictionary<IGlobalMapUserModel, IRoadModel> _reservedRoads = new Dictionary<IGlobalMapUserModel, IRoadModel>();
        private IRoadModel _playerRoad;

        // PORTED_RVA: 0x899cd00
        public IEnumerable<IReadOnlyRoadModel> Roads => _roadsPool;

        // PORTED_RVA: 0x899cd08
        public IReadOnlyRoadModel PlayerRoad => _playerRoad;

        // PORTED_RVA: 0x8999944
        public GlobalMapRoadsModel(
            IGlobalMapUserModel globalMapPlayer,
            IList<IRoadModel> roads,
            HomeModel homeModel,
            IClanMembersModel clanMembers,
            DormitoryMembersModel dormitoryMembers,
            ITickModel tickModel,
            IMapPointsModel mapPointsModel,
            IPlayerUidProvider playerUidProvider)
        {
            _globalMapPlayer = globalMapPlayer;
            _roadsPool = roads;
            _homeModel = homeModel;
            _clanMembers = clanMembers;
            _dormitoryMembers = dormitoryMembers;
            _tickModel = tickModel;
            _mapPointsModel = mapPointsModel;
            _playerUidProvider = playerUidProvider;
        }

        // PORTED_RVA: 0x8999a84
        public void Update()
        {
            if (!_homeModel.IsStableState)
            {
                return;
            }

            Clear();
            if (_homeModel.CurrentState == HomeState.Dormitory)
            {
                OnDormitoryInited();
            }
            else if (_homeModel.CurrentState == HomeState.Clan)
            {
                OnClanInited();
            }
        }

        // PORTED_RVA: 0x8999ae8
        public void Clear()
        {
            ClientLogger.LogFormat(LogChannel.SYNC_MAP, "--- Start clear roads {0}", _reservedRoads.Keys.Count);
            var toRemove = new List<IGlobalMapUserModel>();
            foreach (var user in _reservedRoads.Keys)
            {
                if (user != _globalMapPlayer)
                {
                    toRemove.Add(user);
                }
            }

            foreach (var user in toRemove)
            {
                RemoveUserRoad(user);
            }

            ClientLogger.LogFormat(LogChannel.SYNC_MAP, "--- Complete clear roads {0}", _reservedRoads.Keys.Count);
            RemoveClanListeners();
            RemoveDormitoryListeners();
        }

        // PORTED_RVA: 0x899b284
        private IRoadModel AddUserRoad(IGlobalMapUserModel user, MapMarkerType markerType)
        {
            ClientLogger.LogFormat(LogChannel.SYNC_MAP, "AddUserRoad: {0}#{1} IsOnline: {2}", user.TagModel.Name, user.TagModel.Index, user.IsOnline);
            if (_reservedRoads.TryGetValue(user, out var road))
            {
                return road;
            }

            road = _roadsPool.First(r => r.IsEmpty);
            road.SetUser(user);
            road.SetMarkerType(markerType);
            road.MapPointChanged += OnMapPointChanged;
            road.InTransitionChanged += OnInTransitionChanged;
            _mapPointsModel.UpdateRoad(road);
            _reservedRoads.Add(user, road);
            return road;
        }

        // PORTED_RVA: 0x899a904
        private void RemoveUserRoad(IGlobalMapUserModel user)
        {
            ClientLogger.LogFormat(LogChannel.SYNC_MAP, "RemoveUserRoad: {0}#{1} contains: {2}", user.TagModel.Name, user.TagModel.Index, _reservedRoads.ContainsKey(user));
            if (!_reservedRoads.TryGetValue(user, out var road))
            {
                return;
            }

            road.MapPointChanged -= OnMapPointChanged;
            road.InTransitionChanged -= OnInTransitionChanged;
            road.Clear();
            _mapPointsModel.RemoveRoad(road);
            _reservedRoads.Remove(user);
        }

        // PORTED_RVA: 0x899bac4
        private void OnHomeChanged(HomeState oldState, HomeState newState)
        {
            Update();
        }

        // PORTED_RVA: 0x899a29c
        private void OnClanInited()
        {
            ClientLogger.LogFormat(LogChannel.SYNC_MAP, "OnClanInited");
            foreach (var member in _clanMembers)
            {
                OnClanMemberAdded(member);
            }

            AddClanListeners();
        }

        // PORTED_RVA: 0x899bac8
        private void OnClanMemberAdded(IClanMemberModel member)
        {
            if (_clanMembers.Player != member)
            {
                AddUserRoad(member.GlobalMapUserModel, MapMarkerType.Clan);
            }
        }

        // PORTED_RVA: 0x899bd9c
        private void OnClanMemberRemoved(IClanMemberModel member)
        {
            if (_clanMembers.Player != member)
            {
                RemoveUserRoad(member.GlobalMapUserModel);
            }
        }

        // PORTED_RVA: 0x899a5d4
        private void OnDormitoryInited()
        {
            ClientLogger.LogFormat(LogChannel.SYNC_MAP, "OnDormitoryInited members: {0}", _dormitoryMembers.Count);
            foreach (var member in _dormitoryMembers)
            {
                OnDormitoryMemberAdded(member);
            }

            AddDormitoryListeners();
        }

        // PORTED_RVA: 0x899bed8
        private void OnDormitoryMemberAdded(IDormitoryMemberModel member)
        {
            if (_playerUidProvider.PlayerUid != member.Id)
            {
                AddUserRoad(member.GlobalMapUserModel, MapMarkerType.Dormitory);
            }
        }

        // PORTED_RVA: 0x899c190
        private void OnDormitoryMemberRemoved(IDormitoryMemberModel member)
        {
            if (_playerUidProvider.PlayerUid != member.Id)
            {
                RemoveUserRoad(member.GlobalMapUserModel);
            }
        }

        // PORTED_RVA: 0x899c344
        private void OnTicked()
        {
            foreach (var road in _reservedRoads.Values)
            {
                road.MonoUpdate();
            }
        }

        // PORTED_RVA: 0x899c6cc
        private void OnMapPointChanged(IReadOnlyRoadModel road, IMapPointDescription oldValue, IMapPointDescription newValue)
        {
            _mapPointsModel.UpdateRoad(road);
        }

        // PORTED_RVA: 0x899c778
        private void OnInTransitionChanged(IReadOnlyRoadModel road, bool oldValue, bool newValue)
        {
            _mapPointsModel.UpdateRoad(road);
        }

        // PORTED_RVA: 0x899bc08
        private void AddClanListeners()
        {
            _clanMembers.Added += OnClanMemberAdded;
            _clanMembers.Removed += OnClanMemberRemoved;
        }

        // PORTED_RVA: 0x899aff0
        private void RemoveClanListeners()
        {
            _clanMembers.Added -= OnClanMemberAdded;
            _clanMembers.Removed -= OnClanMemberRemoved;
        }

        // PORTED_RVA: 0x899c090
        private void AddDormitoryListeners()
        {
            _dormitoryMembers.Added += OnDormitoryMemberAdded;
            _dormitoryMembers.Removed += OnDormitoryMemberRemoved;
        }

        // PORTED_RVA: 0x899b184
        private void RemoveDormitoryListeners()
        {
            _dormitoryMembers.Added -= OnDormitoryMemberAdded;
            _dormitoryMembers.Removed -= OnDormitoryMemberRemoved;
        }

        // PORTED_RVA: 0x899c824
        public void AddListener()
        {
            _homeModel.Changed += OnHomeChanged;
            _clanMembers.Inited += OnClanInited;
            _dormitoryMembers.Inited += OnDormitoryInited;
            _tickModel.Tick += OnTicked;
            _playerRoad = AddUserRoad(_globalMapPlayer, MapMarkerType.Player);
        }

        // PORTED_RVA: 0x899ca94
        public void RemoveListener()
        {
            _homeModel.Changed -= OnHomeChanged;
            _clanMembers.Inited -= OnClanInited;
            _dormitoryMembers.Inited -= OnDormitoryInited;
            _tickModel.Tick -= OnTicked;
            RemoveUserRoad(_globalMapPlayer);
            Clear();
        }
    }
}
