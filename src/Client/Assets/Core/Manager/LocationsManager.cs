using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Exceptions;
using Assets.Core.Extensions;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Game.GlobalMap.Models.GlobalMapEvent;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.GlobalMapMovementModel;
using Assets.Core.Models.Horde;
using Assets.Core.Models.Location;
using Assets.Core.Models.Resources;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Users;
using Framework.Legacy.Core.Awaiter;
using Unit = global::Models.Unit.Unit;

namespace Assets.Core.Manager
{
    public class LocationsManager : ManagerBase, ISaveManager, ISerializableObject
    {
        private GlobalMapMovement _globalMapMovement;
        private GlobalMapModel _globalMapModel;
        private LocationModel _current;
        private LocationModel _lastVisitedLocation;

        public event Action OnLocationChanged;
        public event Action<LocationModel, LocationModel> OnNewLocationEnter;

        public bool IsSerializable => true;
        public LocationModel Current => _current;
        public GlobalMapModel GlobalMap => _globalMapModel;
        public LocationModel LastVisitedLocation => _lastVisitedLocation;

        public LocationsManager()
        {
        }

        protected override IAwaiter<Unit> OnInit(GameManager manager, IDictionary<string, object> data)
        {
            GlobalMapDescription globalMapDescription = Manager.References.GlobalMaps["0"];
            _globalMapModel = new GlobalMapModel(
                globalMapDescription.Id,
                Manager.EntityContext,
                globalMapDescription,
                Manager.TsNow,
                data,
                Manager.Player);
            _globalMapMovement = Manager.Player.GlobalMapMovement;
            _globalMapMovement.EventSpawned += OnEventSpawned;

            if (_globalMapMovement.IsInsideLocation)
            {
                string locationId = _globalMapMovement.LastInsideLocation.Id;
                int level = _globalMapMovement.LastInsideLocationLevel;
                if (globalMapDescription.Locations.TryGetValue(locationId, out GlobalMapLocationDescription mapLocationDescription)
                    && level < mapLocationDescription.Levels.Count)
                {
                    SetCurrentLocation(_globalMapModel.GetOrCreateLocation(Manager.Player, locationId, level));
                }
                else
                {
                    string message = string.Format(
                        "[LocationsManager] Invalid location on init: location_id={0}, level={1}. Fallback to home location.",
                        locationId,
                        level);
                    CrashlyticsManager.LogException(new FirstCustomException(message, Environment.StackTrace));
                    _globalMapMovement.SetLocationToHome();
                    SetCurrentLocation(_globalMapModel.GetOrCreateLocation(Manager.Player, _globalMapMovement.HomeLocationId, 0));
                }

                _lastVisitedLocation = _current;
            }

            IReward resetReward = Manager.References.Rewards["reset_location_character"].Reward;
            foreach (LocationModel location in _globalMapModel.ExistLocations)
            {
                foreach (CharacterModel character in location.Characters)
                {
                    resetReward.Award(character);
                }

                location.Actions.DisposeActions();
                location.ControlActions.DisposeActions();
            }

            RemoveEndedEventLocations();
            return CompletedAwaiter.Default<Unit>();
        }

        protected override void OnUpdate()
        {
        }

        private LocationModel SetCurrentLocation(LocationModel location)
        {
            if (_current != null && _current != location)
            {
                Manager.ProducerService.EndLocationVisit();
            }

            if (location != null)
            {
                Manager.ProducerService.Scopes.BeginLocationVisit(location);
            }

            _current = location;
            OnLocationChanged?.Invoke();
            return _current;
        }

        private void RemoveEndedEventLocations()
        {
            if (_globalMapMovement.CurrentLevel >= _globalMapMovement.GlobalMapLocationDescription.Levels.Count)
            {
                return;
            }

            string currentMapLocationId = _globalMapMovement.GlobalMapLocationDescription.Id;
            LocationDescription currentLocationDescription = _globalMapMovement.GetLocation();
            HashSet<string> visibleLevelIds = new HashSet<string>();

            foreach (KeyValuePair<string, IGlobalMapEvent> pair in Manager.PlayersManager.Self.GlobalMapMovement.Events)
            {
                if (!pair.Value.IsVisible)
                {
                    continue;
                }

                foreach (string locationId in pair.Value.Description.Locations)
                {
                    IReadOnlyList<string> levelIds = _globalMapModel.Description.Locations[locationId].LevelIds;
                    for (int i = 0; i < levelIds.Count; i++)
                    {
                        visibleLevelIds.Add(levelIds[i]);
                    }
                }
            }

            foreach (KeyValuePair<string, IGlobalMapEvent> pair in Manager.PlayersManager.Self.GlobalMapMovement.Events)
            {
                if (pair.Value.IsVisible)
                {
                    continue;
                }

                foreach (string locationId in pair.Value.Description.Locations)
                {
                    if (locationId == currentMapLocationId)
                    {
                        continue;
                    }

                    IReadOnlyList<string> levelIds = _globalMapModel.Description.Locations[locationId].LevelIds;
                    for (int i = 0; i < levelIds.Count; i++)
                    {
                        string levelId = levelIds[i];
                        if (currentLocationDescription.Id != levelId && !visibleLevelIds.Contains(levelId))
                        {
                            _globalMapModel.TryToFreeLocation(locationId, i, true, true);
                        }
                    }
                }
            }
        }

        private void OnEventSpawned(GlobalMapMovement globalMapMovement, IGlobalMapEvent eventModel)
        {
            GlobalMapLocationDescription mapLocation = eventModel.MapLocation;
            if (!mapLocation.ReloadLevelsOnEventSpawn)
            {
                return;
            }

            for (int i = 0; i < mapLocation.LevelIds.Count; i++)
            {
                _globalMapModel.ReloadLocation(Manager.Player, mapLocation.Id, i, null, false);
            }
        }

        public void SetLocation(GlobalMapLocationDescription description, int levelIndex, string entrancePointId)
        {
            _globalMapMovement.SetLocation(description, levelIndex, entrancePointId);
        }

        public void SetLocation(GlobalMapLocationDescription description, string level, string entrancePointId)
        {
            _globalMapMovement.SetLocation(description, level, entrancePointId);
        }

        public void EnterLocation(LocationModel location, GlobalMapLocationDescription globalMapLocationDescription)
        {
            if (_current != location)
            {
                Player player = Manager.Player;
                LocationModel prevLocation = _lastVisitedLocation;
                _lastVisitedLocation = SetCurrentLocation(location);
                _globalMapMovement.EnterCurrentLocation();

                Arguments args = new Arguments();
                args.AddEntity("player", player);
                args.AddEntity("character", player.Character);
                args.AddEntity("current_location", _current);
                args.AddEntity("last_visited_location", prevLocation);
                globalMapLocationDescription.EnterLocationReward.Award(_current, args);

                if (_globalMapMovement.InsideHomeLocation && player.PlayerBuilderModel.HordeAttacked)
                {
                    CalcHordeDamage(player);
                }

                OnNewLocationEnter?.Invoke(prevLocation, _lastVisitedLocation);
            }

            if (_current != null)
            {
                Player player = Manager.Player;
                Arguments args = new Arguments();
                args.AddEntity("player", player);
                args.AddEntity("character", player.Character);
                args.AddEntity("location", _current);
                _current.Description.LoadLocationReward.Award(player, args);
            }

            MarkChanged();
        }

        public void LeaveLocation(GlobalMapLocationDescription globalMapLocationDescription)
        {
            if (!_globalMapMovement.IsInsideLocation || _current == null)
            {
                return;
            }

            Manager.ProducerService.EndLocationVisit();
            Player player = Manager.Player;
            CharacterModel character = player.Character;
            if (!character.DragBox.IsEmpty())
            {
                character.DragBoxDrop(player, _current, character.Position, character.Rotation);
            }

            _globalMapMovement.LeaveCurrentLocation();

            Arguments args = new Arguments();
            args.AddEntity("player", player);
            args.AddEntity("character", character);
            globalMapLocationDescription.LeaveLocationReward.Award(_current, args);
            args.AddEntity("location", _current);
            _current.Description.UnloadLocationReward.Award(player, args);

            player.RobodogModel.OnLeaveLocation(_current);
            player.Companions.Spawner.OnLeaveLocation(_current);
            SetCurrentLocation(null);
            MarkChanged();
        }

        public LocationModel GetLocation(string globalMapLocationId, int level)
        {
            if (_globalMapModel == null)
            {
                return null;
            }

            return _globalMapModel.GetOrCreateLocation(Manager.Player, globalMapLocationId, level);
        }

        public void FreeMapLocations(GlobalMapLocationDescription mapLocation)
        {
            for (int i = 0; i < mapLocation.LevelIds.Count; i++)
            {
                _globalMapModel.TryToFreeLocation(mapLocation.Id, i, false, true);
            }
        }

        public void FreeNonSerializableLocations()
        {
            using (_globalMapModel.ExistLocations
                .Where(location => !location.Description.Serializable && !location.IsOnItsGlobalPoint())
                .ToListFromPool(out List<LocationModel> locations))
            {
                foreach (LocationModel location in locations)
                {
                    _globalMapModel.TryToFreeLocation(location.Description, false, true);
                }
            }
        }

        public void Serialize(ISerializeWriter writer)
        {
            _globalMapModel.Serialize(writer);
        }

        public void SetPvpLocation(string locationId, IDictionary<string, object> locationNode, string eventId, string enemyName)
        {
            _globalMapModel.ReloadLocation(Manager.Player, locationId, 0, locationNode, true);
            _globalMapMovement.SetEventName(eventId, enemyName);
            Manager.Player.OpponentNames[locationId] = enemyName;
        }

        public void LeaveLocations()
        {
            _globalMapMovement.LeaveLocations(Manager.Player);
        }

        public string GetCurrentLocationId()
        {
            if (_current == null)
            {
                return string.Empty;
            }

            if (Manager.References.Analytics.GlobalMapLocationAliases.TryGetValue(_current.Id, out string alias))
            {
                return alias;
            }

            return _current.Id;
        }

        public override void Dispose()
        {
            _globalMapMovement.EventSpawned -= OnEventSpawned;
        }

        private void CalcHordeDamage(Player player)
        {
            IPlayerBuilderModel builder = player.PlayerBuilderModel;
            if (builder.Horde.DestroyBaseRequirement.Check(player, null))
            {
                IResource hordeModifier = player.Resources["horde_modifier"];
                double amount = hordeModifier.GetAmount();
                int maxAvatarCount = builder.Horde.MaxAvatarCount;
                double diff = Math.Max(0.0, (double)builder.Horde.MaxAvatarCount - hordeModifier.GetAmount());
                float powerMultiplier = (float)amount / (float)maxAvatarCount;
                if ((float)diff >= (float)builder.Horde.MaxAvatarCount * 0.1f)
                {
                    powerMultiplier = 0f;
                }

                if (powerMultiplier > 0f)
                {
                    HordeDestroyLogic.HordeDestroyBase(_current, builder.Horde, powerMultiplier, player);
                }
            }

            builder.ConfirmHordeAttack();
        }

        private void MarkChanged()
        {
            CryptoManager.LastChangeTs++;
            CryptoManager.SetDirty();
        }
    }
}
