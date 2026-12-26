// PORTED_CLASS: Assets.Core.Models.GlobalMapMovementModel.GlobalMapMovement
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Game.GlobalMap.Models.GlobalMapEvent;
using Assets.Core.Manager;
using Assets.Core.Models.CodeLocations;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Location;
using Assets.Core.Models.Model;
using Assets.Core.Models.Randoms;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users;
using Client.Models.References;
using Extensions;
using Framework.Legacy.Resource.Renewable;
using UnityEngine;
using Utils;

namespace Assets.Core.Models.GlobalMapMovementModel
{
    public class GlobalMapMovement : IModel, ISerializableObject
    {
        public readonly struct PossibleEvent
        {
            public readonly IGlobalMapEventDescription Description;
            public readonly double Time;
            public readonly int Level;
            public readonly int Point;

            // PORTED_RVA: 0x5dd1060
            public PossibleEvent(IGlobalMapEventDescription description, double time, int level, int point)
            {
                Description = description;
                Time = time;
                Level = level;
                Point = point;
            }
        }

        private readonly Player _player;
        private readonly RenewableResource _energyResource;
        private readonly string _homeGlobalMapLocationId;
        private readonly string _currentGlobalMapId;
        private readonly GlobalMapDescription _globalMapDescription;
        private GlobalMapLocationDescription _globalMapLocationDescription;
        private int _globalMapPointId;
        private GlobalMapLocationDescription _lastGlobalMapLocationDescription;
        private int _lastGlobalMapPointId;
        private readonly List<IGlobalMapEvent> _eventsUpdate = new List<IGlobalMapEvent>();
        private readonly IDictionary<string, IGlobalMapEvent> _events = new Dictionary<string, IGlobalMapEvent>();
        private readonly IDictionary<string, IGlobalMapEvent> _locationEvents = new Dictionary<string, IGlobalMapEvent>();
        private readonly Dictionary<GlobalMapLocationDescription, bool> _regionalEncountersPointers = new Dictionary<GlobalMapLocationDescription, bool>();
        private readonly IRandomModel _globalMapRandomModel;
        private readonly List<RoadPart> _road = new List<RoadPart>();
        private bool _insideLocation;
        private float _position;
        private double _startTs;
        private int _currentWayIndex;
        private float _distance;
        private bool _isMoving;
        private bool _isFirstLocationEnter;
        private bool _wasEntered;
        private bool _markChangesFreezed;

        // PORTED_RVA: 0x5dc83c4
        // PORTED_RVA: 0x5dc8460
        public event GlobalMapLocationLevelChanged LocationLevelChanged;

        // PORTED_RVA: 0x5dc84fc
        // PORTED_RVA: 0x5dc8598
        public event GlobalMapMovementHandler MoveStarted;

        // PORTED_RVA: 0x5dc8634
        // PORTED_RVA: 0x5dc86d0
        public event GlobalMapMovementArrivedHandler Arrived;

        // PORTED_RVA: 0x5dc876c
        // PORTED_RVA: 0x5dc8808
        public event GlobalMapEventHandler EventSpawned;

        // PORTED_RVA: 0x5dc88a4
        // PORTED_RVA: 0x5dc8940
        public event GlobalMapEventEndHandler EventEnded;

        // PORTED_RVA: 0x5dc89dc
        // PORTED_RVA: 0x5dc8a78
        public event GlobalMapEventResumeHandler EventResumed;

        // PORTED_RVA: 0x5dc8b14
        // PORTED_RVA: 0x5dc8bb0
        public event GlobalMapReturnedHomeHandler ReturnedHome;

        // PORTED_RVA: 0x5dc8c4c
        // PORTED_RVA: 0x5dc8ce8
        public event Action LeftLocation;

        // PORTED_RVA: 0x5dc8d84
        // PORTED_RVA: 0x5dc8e20
        public event Action EnteredLocation;

        // PORTED_RVA: 0x5dc8ebc
        // PORTED_RVA: 0x5dc8f58
        public event GlobalMapMovementBoostedHandler ChangeSpeed;

        // PORTED_RVA: 0x5dc8ff4
        // PORTED_RVA: 0x5dc9090
        public event Action AutoPassingComplete;

        // PORTED_RVA: 0x5dc912c
        // PORTED_RVA: 0x5dc91c8
        public event Action Changed;

        // PORTED_RVA: 0x5dc83bc
        public GlobalMapPointsModel MapPoints { get; }

        // PORTED_RVA: 0x5dc9264
        // PORTED_RVA: 0x5dc926c
        public bool IsLocked { get; private set; }

        // PORTED_RVA: 0x5dc9274
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5dc927c
        public float Position => GetCurrentPos();

        // PORTED_RVA: 0x5dc93a4
        // PORTED_RVA: 0x5dc93ac
        public float SignA { get; private set; }

        // PORTED_RVA: 0x5dc93b4
        // PORTED_RVA: 0x5dc93bc
        public float SignB { get; private set; }

        // PORTED_RVA: 0x5dc93c4
        // PORTED_RVA: 0x5dc93cc
        public int CurrentLevel { get; private set; }

        // PORTED_RVA: 0x5dc93d4
        // PORTED_RVA: 0x5dc93dc
        public int PrevLevel { get; private set; }

        // PORTED_RVA: 0x5dc93e4
        // PORTED_RVA: 0x5dc93ec
        public string EntranceSlot { get; private set; }

        // PORTED_RVA: 0x5dc93fc
        // PORTED_RVA: 0x5dc9404
        public NextLocation NextLocation { get; private set; } = NextLocation.Location;

        // PORTED_RVA: 0x5dc940c
        public GlobalMapLocationDescription LastInsideLocation =>
            !_insideLocation || _wasEntered ? _globalMapLocationDescription : _lastGlobalMapLocationDescription;

        // PORTED_RVA: 0x5dc9430
        public int LastInsideLocationLevel =>
            !_insideLocation || _wasEntered ? CurrentLevel : PrevLevel;

        // PORTED_RVA: 0x5dc9454
        public CodeLocationsCollection CodeLocationsCollection { get; }

        // PORTED_RVA: 0x5dc945c
        public string HomeLocationId => _homeGlobalMapLocationId;

        // PORTED_RVA: 0x5dc9464
        public GlobalMapDescription GlobalMapDescription => _globalMapDescription;

        // PORTED_RVA: 0x5dc946c
        public GlobalMapLocationDescription GlobalMapLocationDescription => _globalMapLocationDescription;

        // PORTED_RVA: 0x5dc9474
        public int GlobalMapPointId => _globalMapPointId;

        // PORTED_RVA: 0x5dc947c
        public LocationAutoPassingModel LocationAutopassingModel { get; }

        // PORTED_RVA: 0x5dc9484
        public GlobalMapLocationDescription LastGlobalMapLocationDescription => _lastGlobalMapLocationDescription;

        // PORTED_RVA: 0x5dc948c
        public int LastGlobalMapPointId => _lastGlobalMapPointId;

        // PORTED_RVA: 0x5dc9494
        public IDictionary<string, IGlobalMapEvent> Events => _events;

        // PORTED_RVA: 0x5dc949c
        public IDictionary<string, IGlobalMapEvent> LocationEvents => _locationEvents;

        // PORTED_RVA: 0x5dc94a4
        public IReadOnlyDictionary<GlobalMapLocationDescription, bool> RegionalEncountersPointers => _regionalEncountersPointers;

        // PORTED_RVA: 0x5dc94ac
        public bool InsideHomeLocation => _insideLocation && !_isMoving && _globalMapLocationDescription.Id == _homeGlobalMapLocationId;

        // PORTED_RVA: 0x5dc94c8
        public bool IsHomeLocation => _globalMapLocationDescription.Id == _homeGlobalMapLocationId;

        // PORTED_RVA: 0x5dc94ec
        public bool IsOnAnyHomeLocation => IsHomeLocation || _globalMapLocationDescription.Id == "NewBase";

        // PORTED_RVA: 0x5dc9560
        public bool IsInsideLocation => _insideLocation;

        // PORTED_RVA: 0x5dc9568
        public bool IsFirstLocationEnter => _isFirstLocationEnter;

        // PORTED_RVA: 0x5dc9570
        public bool IsMoving => _isMoving;

        // PORTED_RVA: 0x5dc9578
        public bool IsBoosted
        {
            get
            {
                double minSpeed = _globalMapDescription.MinSpeed.Generate(_player);
                double currentSpeed = _road.Count < 1 ? minSpeed : _road[_currentWayIndex].Speed;
                return currentSpeed - minSpeed > 0.001;
            }
        }

        // PORTED_RVA: 0x5dc96a4
        public bool IsRide
        {
            get
            {
                if (_road.Count >= 1)
                {
                    return _road[_currentWayIndex].IsRide;
                }
                TransportModel transport = _player.Transport.GetGlobalMapTransport();
                if (transport == null)
                {
                    return false;
                }
                return transport.FuelCached > 0.0 && transport.Fuel.GetAmount() > 0.0;
            }
        }

        // PORTED_RVA: 0x5dc9750
        public int BoostEnergyPrice
        {
            get
            {
                double waitTime = CalcWaitTime(_globalMapDescription.MaxSpeed, _distance);
                double secondsPerEnergy = _globalMapDescription.SecondsPerEnergy.Generate(_player);
                int price = (int)Math.Ceiling(waitTime / secondsPerEnergy);
                return (int)Math.Min(price, _energyResource.Description.Maximum);
            }
        }

        // PORTED_RVA: 0x5dcb638
        public double TsEnd => _road.Count == 0 ? 0.0 : _road[_road.Count - 1].TsEnd;

        // PORTED_RVA: 0x5dcb08c
        public double TsLast
        {
            get
            {
                if (_road.Count == 0)
                {
                    return 0.0;
                }
                double tsEnd = _road[_road.Count - 1].TsEnd;
                return _player.TimeNow < tsEnd ? tsEnd - _player.TimeNow : 0.0;
            }
        }

        // PORTED_RVA: 0x5dcb6b4
        public double TimeLast
        {
            get
            {
                if (_road.Count == 0)
                {
                    return 0.0;
                }
                double tsEnd = _road[_currentWayIndex].TsEnd;
                return _player.TimeNow < tsEnd ? tsEnd - _player.TimeNow : 0.0;
            }
        }

        // PORTED_RVA: 0x5dc9914
        public GlobalMapMovement(Player player, IDictionary<string, object> initNode)
        {
            _player = player;
            _energyResource = _player.Context.SyncModels.UserModel.Resources.Get<RenewableResource>("energy");

            _currentGlobalMapId = initNode.GetString("global_map_id", "0");
            if (!player.References.GlobalMaps.ContainsKey(_currentGlobalMapId))
            {
                _currentGlobalMapId = "0";
            }
            _homeGlobalMapLocationId = initNode.GetString("home_global_map_id", "home");
            _insideLocation = initNode.GetBool("inside_location", true);
            _isFirstLocationEnter = initNode.GetBool("is_first_location_enter", true);
            _wasEntered = initNode.GetBool("was_entered", false);

            _globalMapDescription = player.References.GlobalMaps[_currentGlobalMapId];
            _globalMapRandomModel = player.Get<RandomModels>("randoms")[_globalMapDescription.Random];

            IDictionary<string, GlobalMapLocationDescription> locations = _globalMapDescription.Locations;
            string locId = initNode.GetString("global_map_location_id", _homeGlobalMapLocationId);
            if (!locations.ContainsKey(locId))
            {
                locId = _homeGlobalMapLocationId;
            }
            string lastLocId = initNode.GetString("last_global_map_location_id", locId);
            if (!locations.ContainsKey(lastLocId))
            {
                lastLocId = locId;
            }

            _startTs = initNode.GetDouble("ts");
            CurrentLevel = initNode.GetInt("current_level", 0);
            EntranceSlot = initNode.GetString("spawn_point", "");
            PrevLevel = initNode.GetInt("prev_level", 0);

            MapPoints = new GlobalMapPointsModel(_currentGlobalMapId, _globalMapDescription.MapPoints, initNode.TryGetNode("map_points"));
            MapPoints.Changed += EventPointsOnChanged;
            LocationAutopassingModel = new LocationAutoPassingModel(initNode.TryGetNode("auto_passing"));

            double partStartTs = _startTs;
            foreach (IDictionary<string, object> roadNode in initNode.GetNodeList("road"))
            {
                RoadPart part = new RoadPart(roadNode, partStartTs);
                _road.Add(part);
                partStartTs = part.TsEnd;
            }

            SignA = initNode.GetFloat("sign_a");
            SignB = initNode.GetFloat("sign_b");
            _globalMapLocationDescription = locations[locId];
            _lastGlobalMapLocationDescription = locations[lastLocId];
            _globalMapPointId = initNode.GetInt("global_map_point_id", MapPoints.GetAssociatedPointId(_globalMapLocationDescription));
            _lastGlobalMapPointId = initNode.GetInt("last_global_map_point_id", MapPoints.GetAssociatedPointId(_lastGlobalMapLocationDescription));
            _distance = (float)Math.Round(GetDistance(), 2);
            _isMoving = TsLast > 0.0;

            IDictionary<string, object> eventsNode = initNode.TryGetNode("events");
            foreach (KeyValuePair<string, IGlobalMapEventDescription> pair in _globalMapDescription.Events)
            {
                string eventId = pair.Key;
                IGlobalMapEventDescription descr = pair.Value;
                GlobalMapEvent eventModel = new GlobalMapEvent(eventId, _globalMapDescription, descr, eventsNode.TryGetNode(eventId));
                _events.Add(eventId, eventModel);
                _eventsUpdate.Add(eventModel);
                eventModel.Changed += OnEventChanged;
                eventModel.Ended += OnEventEnded;
                eventModel.Resumed += OnEventResumed;

                foreach (string eventLocation in descr.Locations)
                {
                    _locationEvents.Add(eventLocation, eventModel);
                }

                if (eventModel.IsPaused && _globalMapLocationDescription != eventModel.MapLocation && !eventModel.Description.IsPreset)
                {
                    eventModel.Resume();
                }
            }

            if (!_isMoving)
            {
                _road.Clear();
                EventPauseBehaviour(_startTs);
            }

            CodeLocationsCollection = new CodeLocationsCollection(_globalMapDescription.CodeLocations, initNode.TryGetNode("code_locations"));
        }

        // PORTED_RVA: 0x5dcb300
        private void EventPointsOnChanged(GlobalMapPointsModel globalMapEventPointsModel)
        {
            MarkChanged();
        }

        // PORTED_RVA: 0x5dcb320
        public void SetEntranceSlot(string entranceSlot)
        {
            EntranceSlot = entranceSlot;
        }

        // PORTED_RVA: 0x5dcb330
        public void ClearCurrentEntrance()
        {
            EntranceSlot = string.Empty;
        }

        // PORTED_RVA: 0x5dcb354
        public void SetCurrentLevelAsPrev()
        {
            PrevLevel = CurrentLevel;
        }

        // PORTED_RVA: 0x5dcb360
        public void Init()
        {
            Update();
        }

        // PORTED_RVA: 0x5dcb588
        public LocationDescription GetLocation()
        {
            return _globalMapLocationDescription.Levels[CurrentLevel];
        }

        // PORTED_RVA: 0x5dcb76c
        public void SetToGlobalMap()
        {
            EntranceSlot = string.Empty;
            NextLocation = NextLocation.GlobalMap;
        }

        // PORTED_RVA: 0x5dcb7a0
        public void SetToSyncLocation()
        {
            EntranceSlot = string.Empty;
            NextLocation = NextLocation.SyncLocation;
        }

        // PORTED_RVA: 0x5dc990c
        public double CalcWaitTime(float speed)
        {
            return CalcWaitTime(speed, _distance);
        }

        // PORTED_RVA: 0x5dcb7d8
        private double CalcWaitTime(float speed, float distance)
        {
            return Math.Min(Mathf.Ceil((distance - _position) / speed), 86400.0);
        }

        // PORTED_RVA: 0x5dcb860
        public double TimeBetweenLocations(GlobalMapLocationDescription from, GlobalMapLocationDescription to, float speed)
        {
            Vector2 pTo = MapPoints.GetPosition(_player.References, to);
            Vector2 pFrom = MapPoints.GetPosition(_player.References, from);
            float distance = Mathf.Sqrt((pTo.x - pFrom.x) * (pTo.x - pFrom.x) + (pTo.y - pFrom.y) * (pTo.y - pFrom.y));
            return CalcWaitTime(speed, distance);
        }

        // PORTED_RVA: 0x5dcb940
        public void SetLocationToHome()
        {
            if (_globalMapLocationDescription.Id != _homeGlobalMapLocationId)
            {
                _globalMapLocationDescription.EscapePlayerReward.Award(_player);
            }
            _lastGlobalMapLocationDescription = _globalMapLocationDescription;
            _lastGlobalMapPointId = _globalMapPointId;
            _globalMapLocationDescription = _globalMapDescription.Locations[_homeGlobalMapLocationId];
            _globalMapPointId = MapPoints.GetAssociatedPointId(_globalMapLocationDescription);
            ResetLocation();
            CallReturnedHome(_lastGlobalMapLocationDescription);
        }

        // PORTED_RVA: 0x5dcbaa8
        private void ResetLocation()
        {
            NextLocation = NextLocation.Location;
            _position = 0f;
            _distance = 0f;
            _startTs = _player.TimeNow;
            CurrentLevel = 0;
            _isMoving = false;
            _insideLocation = true;
            EntranceSlot = string.Empty;
            if (_locationEvents.TryGetValue(_lastGlobalMapLocationDescription.Id, out IGlobalMapEvent eventModel) && !eventModel.IsPaused)
            {
                eventModel.Resume();
            }
        }

        // PORTED_RVA: 0x5dcbca8
        public bool CheckMoveToPoint(GlobalMapLocationDescription destination)
        {
            return !_isMoving;
        }

        // PORTED_RVA: 0x5dcbcb8
        public bool IsFreeRun(GlobalMapLocationDescription destination)
        {
            return destination.UseFreeRunRequirement.Check(_player);
        }

        // PORTED_RVA: 0x5dcbd6c
        public int GetBoostPrice(GlobalMapLocationDescription destination)
        {
            float distance = GetStartDistance(destination);
            float maxSpeed = _globalMapDescription.MaxSpeed;
            if (IsFreeRun(destination))
            {
                return 0;
            }
            double secondsPerEnergy = _globalMapDescription.SecondsPerEnergy.Generate(_player);
            int price = (int)Math.Ceiling(Mathf.Ceil(distance / maxSpeed) / secondsPerEnergy);
            return (int)Math.Min(price, _energyResource.Description.Maximum);
        }

        // PORTED_RVA: 0x5dcc02c
        public int GetFuelPrice(TransportModel transport)
        {
            int price = GetFuelPriceByDistance(transport, _distance);
            return Math.Min(price, (int)transport.Fuel.GetAmount());
        }

        // PORTED_RVA: 0x5dcc1c8
        public int GetFuelPrice(GlobalMapLocationDescription locationDescription, TransportModel transport)
        {
            float distance = GetStartDistance(locationDescription);
            return GetFuelPriceByDistance(transport, distance);
        }

        // PORTED_RVA: 0x5dcc090
        private int GetFuelPriceByDistance(TransportModel transport, float distance)
        {
            double secondsPerFuel = transport.TransportDescription.SecondsPerFuel.Generate(_player);
            float rideSpeed = transport.TransportDescription.RideSpeed;
            return (int)Math.Ceiling(distance / rideSpeed / secondsPerFuel);
        }

        // PORTED_RVA: 0x5dcbf68
        public float GetStartDistance(GlobalMapLocationDescription destination)
        {
            Vector2 p1 = MapPoints.GetPosition(_player.References, destination);
            Vector2 p2 = MapPoints.GetPosition(_player.References, _globalMapLocationDescription);
            return Mathf.Sqrt((p1.x - p2.x) * (p1.x - p2.x) + (p1.y - p2.y) * (p1.y - p2.y));
        }

        // PORTED_RVA: 0x5dcc1f0
        public bool CheckStartBoostPrice(GlobalMapLocationDescription destination)
        {
            return GetBoostPrice(destination) <= _energyResource.Amount;
        }

        // PORTED_RVA: 0x5dcc230
        public CheckRideResult CheckRideToPoint(GlobalMapLocationDescription locationDescription, TransportModel transport)
        {
            if (transport == null)
            {
                return CheckRideResult.NoTransport;
            }
            if (!transport.HasFuel())
            {
                return CheckRideResult.NotEnoughFuel;
            }

            float distance = GetStartDistance(locationDescription);
            double fuelAmount = transport.Fuel.GetAmount();
            int fuelPrice = GetFuelPriceByDistance(transport, distance);
            bool enoughFuel = fuelPrice <= fuelAmount;
            if (!enoughFuel && !locationDescription.WalkRequirement.Check(_player))
            {
                return CheckRideResult.NotEnoughFuel;
            }

            if (TryGetEventModel(out IGlobalMapEvent eventModel) && !eventModel.IsVisible)
            {
                if (!IsRemainingEventTimeEnough())
                {
                    return CheckRideResult.NotEnoughTime;
                }
            }

            return CheckRideResult.Available;

            bool TryGetEventModel(out IGlobalMapEvent result)
            {
                result = null;
                GlobalMapLocationViewDescription locView = References.Instance.GlobalMapsView[_player.GlobalMapMovement.GlobalMapDescription.Id].Locations[locationDescription.Id];
                string eventId = locView.Event;
                if (!string.IsNullOrEmpty(eventId))
                {
                    result = _events[eventId];
                    return true;
                }
                return false;
            }

            bool IsRemainingEventTimeEnough()
            {
                double totalSeconds;
                if (!enoughFuel)
                {
                    double secondsPerFuel = transport.TransportDescription.SecondsPerFuel.Generate(_player);
                    float rideSpeed = transport.TransportDescription.RideSpeed;
                    double minSpeed = _globalMapDescription.MinSpeed.Generate(_player);
                    double fuelSeconds = fuelAmount * secondsPerFuel;
                    totalSeconds = fuelSeconds + Math.Ceiling((distance - (float)(fuelSeconds * rideSpeed)) / minSpeed);
                }
                else
                {
                    totalSeconds = Mathf.Ceil(distance / transport.TransportDescription.RideSpeed);
                }
                return totalSeconds < eventModel.Ts - _player.TimeNow;
            }
        }

        // PORTED_RVA: 0x5dcc944
        internal void SetEventName(string eventId, string eventName)
        {
            _events[eventId].SetName(eventName);
        }

        // PORTED_RVA: 0x5dcca74
        public void SetLock(bool isLocked)
        {
            IsLocked = isLocked;
        }

        // PORTED_RVA: 0x5dcca7c
        public void MoveToPoint(GlobalMapLocationDescription destination)
        {
            if (IsLocked)
            {
                return;
            }
            _globalMapLocationDescription.EscapePlayerReward.Award(_player);
            TryLeaveFromEvent(_globalMapLocationDescription);
            _lastGlobalMapLocationDescription = _globalMapLocationDescription;
            _globalMapLocationDescription = destination;
            _lastGlobalMapPointId = _globalMapPointId;
            CurrentLevel = 0;
            _globalMapPointId = MapPoints.GetAssociatedPointId(destination);
            EntranceSlot = string.Empty;
            _position = 0f;
            _currentWayIndex = 0;
            _distance = (float)Math.Round(GetDistance(), 2);
            _isMoving = true;
            _startTs = _player.TimeNow;
            _isFirstLocationEnter = true;
            _wasEntered = false;
            _road.Clear();
            double minSpeed = _globalMapDescription.MinSpeed.Generate(_player);
            _road.Add(new RoadPart(_distance, (float)minSpeed, false, _startTs));
            SignA = UnityEngine.Random.Range(0, 100) < 51 ? 1f : -1f;
            SignB = UnityEngine.Random.Range(0, 100) < 51 ? 1f : -1f;
            _globalMapLocationDescription.StartWalkPlayerReward.Award(_player);
            _player.Character.DragBox.ClearCells();
            ClearCurrentTransport();
            CallMoveStarted(_startTs);
        }

        // PORTED_RVA: 0x5dcd198
        public bool CheckBoostMovement()
        {
            if (IsBoosted || !_isMoving)
            {
                return false;
            }
            return BoostEnergyPrice <= _energyResource.Amount;
        }

        // PORTED_RVA: 0x5dcafc8
        private float GetDistance()
        {
            Vector2 p1 = MapPoints.GetPosition(_player.References, _globalMapPointId);
            Vector2 p2 = MapPoints.GetPosition(_player.References, _lastGlobalMapPointId);
            return Mathf.Sqrt((p1.x - p2.x) * (p1.x - p2.x) + (p1.y - p2.y) * (p1.y - p2.y));
        }

        // PORTED_RVA: 0x5dc9280
        private float GetCurrentPos()
        {
            double now = _player.TimeNow;
            float pos = 0f;
            int lastFinishedIdx = -1;
            for (int i = 0; i < _road.Count; i++)
            {
                RoadPart part = _road[i];
                if (part.TsEnd < now)
                {
                    pos += part.Distanse;
                    lastFinishedIdx = i;
                }
            }
            if (lastFinishedIdx != _road.Count - 1)
            {
                int currentIdx = lastFinishedIdx + 1;
                RoadPart currentPart = _road[currentIdx];
                if (_currentWayIndex != currentIdx)
                {
                    _currentWayIndex = currentIdx;
                    CallChangeSpeed();
                }
                pos = (float)((now - currentPart.TsStart) * currentPart.Speed + pos);
            }
            return pos;
        }

        // PORTED_RVA: 0x5dcd1f8
        private void CallChangeSpeed()
        {
            ChangeSpeed?.Invoke(this, 0, 0.0);
            MarkChanged();
        }

        // PORTED_RVA: 0x5dcd240
        public void BoostMovement()
        {
            float currentPos = GetCurrentPos();
            _startTs = _player.TimeNow - currentPos / _globalMapDescription.MaxSpeed;
            _road.Clear();
            _road.Add(new RoadPart(_distance, _globalMapDescription.MaxSpeed, false, _startTs));
            _currentWayIndex = 0;
            _player.Transport.ClearCurrent();
            LdoePlayerPrefs.SetInt("drive_transport", 0);
            _player.Character.SitOnBike = false;
            CallChangeSpeed();
        }

        // PORTED_RVA: 0x5dcd430
        public void Ride(TransportModel transport)
        {
            _startTs = _player.TimeNow;
            _road.Clear();
            _currentWayIndex = 0;
            double secondsPerFuel = transport.TransportDescription.SecondsPerFuel.Generate(_player);
            float rideSpeed = transport.TransportDescription.RideSpeed;
            double neededFuel = _distance / rideSpeed / secondsPerFuel;
            double currentFuel = transport.Fuel.GetAmount();
            int fuelPrice = (int)Math.Ceiling(neededFuel);
            double fuelUsedSeconds;
            if (fuelPrice <= currentFuel)
            {
                _road.Add(new RoadPart(_distance, rideSpeed, true, _startTs));
                transport.Fuel.SetAmount(currentFuel - fuelPrice);
                _player.Transport.SetCurrent(transport);
                fuelUsedSeconds = secondsPerFuel * fuelPrice;
                LdoePlayerPrefs.SetInt("drive_transport", 1);
                if (transport.Id == "motorcycle")
                {
                    _player.Character.SitOnBike = true;
                    _player.Character.States.Activate("drive_motorcycle");
                }
                else if (transport.Id == "atv")
                {
                    _player.Character.States.Activate("drive_atv");
                }
            }
            else
            {
                fuelUsedSeconds = secondsPerFuel * currentFuel;
                float rideDistance = (float)(fuelUsedSeconds * _globalMapDescription.MaxSpeed);
                RoadPart ridePart = new RoadPart(rideDistance, rideSpeed, true, _startTs);
                _road.Add(ridePart);
                double minSpeed = _globalMapDescription.MinSpeed.Generate(_player);
                _road.Add(new RoadPart(_distance - rideDistance, (float)minSpeed, false, ridePart.TsEnd));
                transport.Fuel.SetAmount(0.0);
                ClearCurrentTransport();
            }
            transport.SetDirt((float)(fuelUsedSeconds * transport.TransportDescription.DefaultDirtPerSecond * 12.0 + transport.GetDirt()));
            CallChangeSpeed();
        }

        // PORTED_RVA: 0x5dccf74
        private void ClearCurrentTransport()
        {
            _player.Transport.ClearCurrent();
            LdoePlayerPrefs.SetInt("drive_transport", 0);
            _player.Character.SitOnBike = false;
            _player.Character.States.Deactivate("drive_motorcycle");
            _player.Character.States.Deactivate("drive_atv");
            _player.Character.ResetHitProxy();
        }

        // PORTED_RVA: 0x5dcb364
        public void Update()
        {
            if (_isMoving)
            {
                _position = GetCurrentPos();
                if (_position - _distance >= 0f)
                {
                    EventPauseBehaviour(_player.TimeNow);
                    _isMoving = false;
                    _currentWayIndex = 0;
                    _road.Clear();
                    _globalMapLocationDescription.ArrivedReward.Award(_player);
                    CallArrived();
                    _position = 0f;
                }
            }
            for (int i = 0; i < _eventsUpdate.Count; i++)
            {
                _eventsUpdate[i].Update(_player);
            }
        }

        // PORTED_RVA: 0x5dcdb48
        public void SetLocation(GlobalMapLocationDescription description, int levelIndex, string entrancePointId)
        {
            NextLocation = NextLocation.Location;
            if (_globalMapLocationDescription == description)
            {
                if (CurrentLevel != levelIndex)
                {
                    _isFirstLocationEnter = true;
                    _wasEntered = false;
                }
            }
            else
            {
                _isFirstLocationEnter = true;
                _wasEntered = false;
                _globalMapLocationDescription.EscapePlayerReward.Award(_player);
            }
            TryLeaveFromEvent(_globalMapLocationDescription);
            _lastGlobalMapLocationDescription = _globalMapLocationDescription;
            _globalMapLocationDescription = description;
            _lastGlobalMapPointId = _globalMapPointId;
            _globalMapPointId = MapPoints.GetAssociatedPointId(_globalMapLocationDescription);
            EventPauseBehaviour(_player.TimeNow);
            PrevLevel = CurrentLevel;
            CurrentLevel = levelIndex;
            EntranceSlot = entrancePointId;
            LocationLevelChanged?.Invoke(this, CurrentLevel);
        }

        // PORTED_RVA: 0x5dcdd14
        public void SetLocation(GlobalMapLocationDescription description, string level, string entrancePointId)
        {
            SetLocation(description, description.LevelAssociations[level], entrancePointId);
        }

        // PORTED_RVA: 0x5dcb144
        private void EventPauseBehaviour(double pauseTs)
        {
            if (_locationEvents.TryGetValue(_globalMapLocationDescription.Id, out IGlobalMapEvent eventModel) && !eventModel.IsPaused)
            {
                eventModel.Pause(pauseTs);
            }
        }

        // PORTED_RVA: 0x5dcdd94
        public void EnterCurrentLocation()
        {
            _globalMapDescription.EnterAnyLocationReward.Award(_player);
            _globalMapLocationDescription.EnterReward.Award(_player);
            _insideLocation = true;
            _wasEntered = true;
            MarkChanged();
        }

        // PORTED_RVA: 0x5dcdef8
        public void LeaveCurrentLocation()
        {
            _isFirstLocationEnter = false;
            _globalMapLocationDescription.LeaveReward.Award(_player);
            _insideLocation = false;
            MarkChanged();
        }

        // PORTED_RVA: 0x5dcdfd4
        public void SpawnEventsBehaviour()
        {
            foreach (string groupId in _globalMapDescription.EventGroups.Keys)
            {
                Dictionary<GlobalMapLocationDescription, PossibleEvent> candidates = new Dictionary<GlobalMapLocationDescription, PossibleEvent>();
                foreach (IGlobalMapEventDescription eventDescription in GetPossibleEvents(groupId))
                {
                    KeyValuePair<GlobalMapLocationDescription, PossibleEvent>? pair = TryGetEvent(eventDescription);
                    if (pair.HasValue)
                    {
                        candidates[pair.Value.Key] = pair.Value.Value;
                    }
                }
                if (candidates.Count != 0)
                {
                    List<GlobalMapLocationDescription> keys = new List<GlobalMapLocationDescription>(candidates.Keys);
                    int idx = _globalMapRandomModel.FromRange(0, keys.Count, true);
                    GlobalMapLocationDescription chosenLoc = keys[idx];
                    SpawnEventBehaviour(chosenLoc, candidates[chosenLoc]);
                }
            }
        }

        // PORTED_RVA: 0x5dce594
        private List<IGlobalMapEventDescription> GetPossibleEvents(string groupId)
        {
            HashSet<string> groupEvents = _globalMapDescription.EventGroups[groupId];
            List<IGlobalMapEventDescription> result = new List<IGlobalMapEventDescription>();
            foreach (KeyValuePair<string, IGlobalMapEventDescription> pair in _globalMapDescription.Events)
            {
                if (!groupEvents.Contains(pair.Key))
                {
                    continue;
                }
                IGlobalMapEvent eventModel = _events[pair.Key];
                if (eventModel.Check(_player))
                {
                    result.Add(eventModel.Description);
                }
            }
            return result;
        }

        // PORTED_RVA: 0x5dceccc
        public void SpawnEventBehaviour(GlobalMapLocationDescription resultMapLocationDescription, PossibleEvent possibleEvent)
        {
            MapPoints.AssociateLocation(resultMapLocationDescription, possibleEvent.Point);
            IGlobalMapEvent eventModel = _events[possibleEvent.Description.Id];
            eventModel.Set(_player, resultMapLocationDescription, possibleEvent.Time, possibleEvent.Level);
            if (eventModel.Description.IsPreset)
            {
                eventModel.Pause(_player.TimeNow);
            }
            CallEventSpawned(eventModel);
        }

        // PORTED_RVA: 0x5dcf04c
        public KeyValuePair<GlobalMapLocationDescription, PossibleEvent>? TryGetEvent(string eventDescriptionId)
        {
            IGlobalMapEventDescription eventDescription = _player.References.GlobalMaps[_currentGlobalMapId].Events[eventDescriptionId];
            return TryGetEvent(eventDescription);
        }

        // PORTED_RVA: 0x5dcf118
        public bool TryGetEvent(IGlobalMapEventDescription eventDescription, out PossibleEvent @event)
        {
            List<ValueTuple<int, double>> list = eventDescription
                .GetPossiblePoints(_player)
                .Select(point => new ValueTuple<int, double>(point, eventDescription.CalculateEventTime(_player, point)))
                .Where(pair => pair.Item2 > 0.0)
                .ToList();

            if (list.Count == 0)
            {
                @event = default;
                return false;
            }

            ValueTuple<int, double> chosen = list[_globalMapRandomModel.FromRange(0, list.Count, true)];
            @event = new PossibleEvent(eventDescription, chosen.Item2, eventDescription.Level, chosen.Item1);
            return true;
        }

        // PORTED_RVA: 0x5dce998
        private KeyValuePair<GlobalMapLocationDescription, PossibleEvent>? TryGetEvent(IGlobalMapEventDescription eventDescription)
        {
            IList<GlobalMapLocationDescription> possibleLocations = eventDescription.GetPossibleLocations(_player);
            if (possibleLocations.Count == 0 || !TryGetEvent(eventDescription, out PossibleEvent possibleEvent))
            {
                return null;
            }
            int idx = _globalMapRandomModel.FromRange(0, possibleLocations.Count, true);
            return new KeyValuePair<GlobalMapLocationDescription, PossibleEvent>(possibleLocations[idx], possibleEvent);
        }

        // PORTED_RVA: 0x5dcbb64
        private void TryLeaveFromEvent(GlobalMapLocationDescription globalMapEventLocation)
        {
            if (_locationEvents.TryGetValue(globalMapEventLocation.Id, out IGlobalMapEvent eventModel))
            {
                eventModel.Resume();
            }
        }

        // PORTED_RVA: 0x5dcf538
        public void LeaveLocations(IEntity player)
        {
            _globalMapDescription.LeaveLocationReward.Award(player);
            SpawnEventsBehaviour();
            LeftLocation?.Invoke();
        }

        // PORTED_RVA: 0x5dcf61c
        public void EnterLocation()
        {
            EnteredLocation?.Invoke();
        }

        // PORTED_RVA: 0x5dcf638
        private void OnEventChanged(IGlobalMapEvent eventModel)
        {
            MarkChanged();
        }

        // PORTED_RVA: 0x5dcf648
        private void OnEventEnded(IGlobalMapEvent eventModel, GlobalMapLocationDescription mapLocation)
        {
            EventEnded?.Invoke(eventModel, mapLocation);
            MarkChanged();
        }

        // PORTED_RVA: 0x5dcf684
        private void OnEventResumed(IGlobalMapEvent eventModel, GlobalMapLocationDescription mapLocation)
        {
            EventResumed?.Invoke(eventModel, mapLocation);
            MarkChanged();
        }

        // PORTED_RVA: 0x5dcd158
        private void CallMoveStarted(double timeToEnd)
        {
            MoveStarted?.Invoke(this, timeToEnd);
            MarkChanged();
        }

        // PORTED_RVA: 0x5dcdb08
        private void CallArrived()
        {
            Arrived?.Invoke(this);
            MarkChanged();
        }

        // PORTED_RVA: 0x5dcf008
        private void CallEventSpawned(IGlobalMapEvent eventModel)
        {
            EventSpawned?.Invoke(this, eventModel);
            MarkChanged();
        }

        // PORTED_RVA: 0x5dcbb20
        private void CallReturnedHome(GlobalMapLocationDescription lastLocation)
        {
            ReturnedHome?.Invoke(this, lastLocation);
            MarkChanged();
        }

        // PORTED_RVA: 0x5dcf6c0
        public void CallAutoPassingComplete()
        {
            AutoPassingComplete?.Invoke();
        }

        // PORTED_RVA: 0x5dcf6dc
        public void FreezeMarkChanges()
        {
            _markChangesFreezed = true;
        }

        // PORTED_RVA: 0x5dcb310
        private void MarkChanged()
        {
            if (!_markChangesFreezed)
            {
                MarkChanges();
            }
        }

        // PORTED_RVA: 0x5dcf7cc
        public void UnfreezeMarkChanges()
        {
            _markChangesFreezed = false;
            MarkChanges();
        }

        // PORTED_RVA: 0x5dcf6e8
        private void MarkChanges()
        {
            Changed?.Invoke();
            CryptoManager.LastChangeTs++;
            CryptoManager.SetDirty();
        }

        // PORTED_RVA: 0x5dcf7d4
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("global_map_id", _currentGlobalMapId);
            writer.NextValue();
            writer.WriteKeyValue("home_global_map_id", _homeGlobalMapLocationId);
            writer.NextValue();
            writer.WriteKeyValue("global_map_location_id", _globalMapLocationDescription.Id);
            writer.NextValue();
            writer.WriteKeyValue("global_map_point_id", _globalMapPointId);
            writer.NextValue();
            writer.WriteKeyValue("last_global_map_location_id", _lastGlobalMapLocationDescription.Id);
            writer.NextValue();
            writer.WriteKeyValue("last_global_map_point_id", _lastGlobalMapPointId);
            writer.NextValue();
            writer.WriteKeyValue("inside_location", _insideLocation);
            writer.NextValue();
            writer.WriteKeyValue("is_first_location_enter", _isFirstLocationEnter);
            writer.NextValue();
            writer.WriteKeyValue("was_entered", _wasEntered);
            writer.NextValue();
            writer.WriteKeyValue("ts", _startTs);
            writer.NextValue();
            writer.WriteKeyValue("sign_a", SignA);
            writer.NextValue();
            writer.WriteKeyValue("sign_b", SignB);
            writer.NextValue();
            writer.WriteKeyValue("current_level", CurrentLevel);
            writer.NextValue();
            writer.WriteKeyValue("spawn_point", EntranceSlot);
            writer.NextValue();
            writer.WriteKeyValue("prev_level", PrevLevel);
            writer.NextValue();
            writer.WriteKeyValue("code_locations", CodeLocationsCollection);
            writer.NextValue();
            writer.WriteKeyValue("map_points", MapPoints);
            writer.NextValue();
            writer.WriteKey("events");
            writer.WriteDictionaryStart();
            bool firstEvent = false;
            foreach (KeyValuePair<string, IGlobalMapEvent> pair in _events)
            {
                if (firstEvent)
                {
                    writer.NextValue();
                }
                writer.WriteKeyValue(pair.Key, pair.Value);
                firstEvent = true;
            }
            writer.WriteDictionaryEnd();
            writer.NextValue();
            writer.WriteKey("road");
            writer.WriteArrayStart();
            bool firstRoad = false;
            foreach (RoadPart part in _road)
            {
                if (firstRoad)
                {
                    writer.NextValue();
                }
                writer.WriteValue(part);
                firstRoad = true;
            }
            writer.WriteArrayEnd();
            writer.NextValue();
            writer.WriteKeyValue("auto_passing", LocationAutopassingModel);
            writer.WriteDictionaryEnd();
        }
    }
}
