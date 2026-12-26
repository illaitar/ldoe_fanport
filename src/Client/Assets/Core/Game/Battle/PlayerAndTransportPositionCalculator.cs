using System.Collections.Generic;
using System.Linq;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle.Location.Generation;
using Assets.Core.Game.Battle.Location.Generation.LocationTerrain;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Content;
using Assets.Core.Models.GlobalMapMovementModel;
using Assets.Core.Models.Location;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Client.Helpers;
using Client.Models.References;
using Extensions;
using UnityEngine;
using UnityEngine.Pool;
using Utils;

namespace Assets.Core.Game.Battle
{
    public sealed class PlayerAndTransportPositionCalculator
    {
        public sealed class Data
        {
            public sealed class TransportPositionData
            {
                public readonly string Id;
                public readonly Vector3 Position;
                public readonly Vector3 Rotation;
                public readonly bool Arrived;

                public TransportPositionData(string id, Vector3 position, Vector3 rotation, bool arrived)
                {
                    Id = id;
                    Position = position;
                    Rotation = rotation;
                    Arrived = arrived;
                }
            }

            public Vector3 PlayerPosition { get; private set; }
            public Vector3 PlayerRotation { get; private set; }
            public Dictionary<string, TransportPositionData> TransportData { get; } = new Dictionary<string, TransportPositionData>();

            public void SetPlayerData(Vector3 position, Vector3 rotation)
            {
                PlayerPosition = position;
                PlayerRotation = rotation;
            }

            public void AddTransport(string id, Vector3 position, Vector3 rotation, bool arrived)
            {
                TransportData[id] = new TransportPositionData(id, position, rotation, arrived);
            }
        }

        private readonly Player _player;
        private readonly CharacterModel _character;
        private readonly LocationModel _location;
        private readonly LocationViewDescription _locationViewDescription;
        private readonly GlobalMapMovement _globalMapMovement;
        private readonly LocationController _locationController;
        private readonly GameManager _gameManager;
        private static readonly Vector3 RotationVector = new Vector3(0f, 90f, 0f);

        public PlayerAndTransportPositionCalculator(
            Player player,
            LocationModel location,
            LocationViewDescription locationViewDescription,
            LocationController locationController,
            GameManager gameManager)
        {
            _player = player;
            _character = player.Character;
            _location = location;
            _locationViewDescription = locationViewDescription;
            _globalMapMovement = player.GlobalMapMovement;
            _locationController = locationController;
            _gameManager = gameManager;
        }

        public Data CalculatePositions()
        {
            Data resultData = new Data();
            using (CollectionPool<Dictionary<string, string>, KeyValuePair<string, string>>.Get(out Dictionary<string, string> occupiedTransportSlots))
            {
                if (_globalMapMovement.InsideHomeLocation)
                {
                    CalculatePlayerAtHome(resultData);
                    CalculateBikeAtHome(resultData);
                    CalculateAtvAtHome(resultData);
                }
                else
                {
                    CalculatePlayerOnLocation(resultData);
                    if (_locationViewDescription.CanArrive)
                    {
                        CalculateTransportAtLocation("motorcycle", resultData, occupiedTransportSlots);
                        CalculateAtvAtLocation(resultData, occupiedTransportSlots);
                        CalculateBoatPosition(resultData);
                    }
                }
            }

            return resultData;
        }

        private void CalculatePlayerAtHome(Data resultData)
        {
            Vector3 position;
            Vector3 rotation;
            if (ArrivedHomeOnBike(_player, _character))
            {
                if (TryGetBikeGarage(_player.References, _location, out IFurnitureBuilding bikeGarage))
                {
                    position = _location.Description.GridPointToReal(bikeGarage.X, bikeGarage.Y) + new Vector3(2f, 0.2f, 3f);
                    rotation = Vector3.zero;
                }
                else
                {
                    GetEntranceSlotPose(_player.Transport.GetGlobalMapTransport(), out position, out rotation);
                }
            }
            else if (ArrivedHomeOnAtv(_player, _character))
            {
                if (TryGetAtvGarage(_gameManager.References, _location, out IFurnitureBuilding atvGarage))
                {
                    position = _location.Description.GridPointToReal(atvGarage.X, atvGarage.Y) + new Vector3(2f, 0.2f, 3f);
                    rotation = Vector3.zero;
                }
                else
                {
                    GetEntranceSlotPose(_player.Transport.GetGlobalMapTransport(), out position, out rotation);
                }
            }
            else
            {
                IFurnitureBuilding[] carpets = GetCarpets(_location).ToArray();
                if (carpets.Any())
                {
                    IFurnitureBuilding carpet = carpets[UnityEngine.Random.Range(0, carpets.Length)];
                    position = _location.Description.GridPointToReal(carpet.X, carpet.Y);
                    rotation = new Vector3(0f, UnityEngine.Random.Range(0f, 360f), 0f);
                }
                else
                {
                    position = _locationViewDescription.FoundamentTutorialStartPosition;
                    rotation = _locationViewDescription.FoundamentTutorialStartRotation;
                }
            }

            resultData.SetPlayerData(position, rotation);

            static bool ArrivedHomeOnBike(Player player, CharacterModel characterModel)
            {
                TransportModel transport = player.Transport.GetGlobalMapTransport();
                return transport != null && transport.TransportDescription.PlaceToGarage && RideOnTransport(characterModel);
            }

            static bool ArrivedHomeOnAtv(Player player, CharacterModel character)
            {
                TransportModel transport = player.Transport.GetGlobalMapTransport();
                return transport != null && transport.TransportDescription.HeavyTransport && RideOnTransport(character);
            }
        }

        private void CalculateBikeAtHome(Data resultData)
        {
            Vector3 position = resultData.PlayerPosition;
            Vector3 rotation = resultData.PlayerRotation;
            TransportModel transport = GetTransport("motorcycle", _gameManager, _locationController);
            if (transport == null)
            {
                return;
            }

            bool arrived = RideOnTransport(_character);
            if (TryGetBikeGarage(_gameManager.References, _location, out IFurnitureBuilding garage))
            {
                int rotationIndex = garage.RotationIndex;
                ContentView contentView = _gameManager.References.ContentViews["home_garage_offset"];
                Vector3 realPos = _location.Description.GridPointToReal(garage.X, garage.Y);
                Vector3 offset = contentView.ParamsNode.GetVector3("position", Vector3.zero).RotateVector(rotationIndex * 90f);
                Vector3 baseRotation = contentView.ParamsNode.GetVector3(arrived ? "arrived_rotation" : "rotation", Vector3.zero);
                position = realPos + offset;
                rotation = baseRotation + RotationVector * rotationIndex;
            }
            else if (!arrived || !transport.ComeWithTransport())
            {
                Vector3 slot = _locationController.LocationModel.EntranceSlots[transport.Description.Id];
                position = new Vector3(slot.x, 0f, slot.z);
                rotation = new Vector3(0f, slot.y, 0f);
            }

            resultData.AddTransport(transport.Id, position, rotation, arrived);
        }

        private void CalculateAtvAtHome(Data resultData)
        {
            foreach (TransportModel transport in _player.Transport.GetAllTransport())
            {
                if (transport.TransportType == "atv")
                {
                    CalculateAtvAtHome(transport.Id, resultData);
                }
            }
        }

        private void CalculateAtvAtLocation(Data resultData, Dictionary<string, string> occupiedTransportSlots)
        {
            foreach (TransportModel transport in _player.Transport.GetAllTransport())
            {
                if (transport.TransportType != "atv")
                {
                    continue;
                }

                if (GetEnterSlot(transport.Id, true).HasValue || IsActiveRideTransport(transport))
                {
                    CalculateTransportAtLocation(transport.Id, resultData, occupiedTransportSlots);
                }
            }
        }

        private static bool IsActiveRideTransport(TransportModel transport)
        {
            return transport.Resources.TryGetValue("motorcycle_ride", out IResource resource) && resource.GetAmount() >= 1.0;
        }

        private void CalculateAtvAtHome(string id, Data resultData)
        {
            Vector3 position = resultData.PlayerPosition;
            Vector3 rotation = resultData.PlayerRotation;
            TransportModel transport = GetTransport(id, _gameManager, _locationController);
            if (transport == null)
            {
                return;
            }

            TransportModel globalMapTransport = _player.Transport.GetGlobalMapTransport();
            bool arrived = globalMapTransport != null && globalMapTransport.Description.Id == transport.Id && RideOnTransport(_character);
            if (TryGetAtvGarage(_gameManager.References, _location, out IFurnitureBuilding garage))
            {
                int rotationIndex = garage.RotationIndex;
                ContentView contentView = _gameManager.References.ContentViews["home_atv_garage_offset"];
                Vector3 realPos = _location.Description.GridPointToReal(garage.X, garage.Y);
                Vector3 offset = contentView.ParamsNode.GetVector3("position", Vector3.zero);
                Vector3 pivot = contentView.ParamsNode.GetVector3("pivot", Vector3.zero);
                Vector3 rotatedOffset = (offset - pivot).RotateVector(rotationIndex * 90f);
                Vector3 baseRotation = contentView.ParamsNode.GetVector3(arrived ? "arrived_rotation" : "rotation", Vector3.zero);
                position = realPos + pivot + rotatedOffset;
                rotation = baseRotation + RotationVector * rotationIndex;
            }
            else if (!arrived)
            {
                Vector3 slot = _locationController.LocationModel.EntranceSlots[transport.Description.Id];
                position = new Vector3(slot.x, 0f, slot.z);
                rotation = new Vector3(0f, slot.y, 0f);
            }

            resultData.AddTransport(transport.Id, position, rotation, arrived);
        }

        private static TransportModel GetTransport(string requiredTransportId, GameManager gameManager, LocationController locationController)
        {
            Arguments args = Arguments.GetFromPool();
            args.AddEntity("player", gameManager.Player);
            args.AddEntity("location", locationController.LocationModel);
            TransportModel transport = gameManager.Player.Transport.Get<TransportModel>(requiredTransportId);
            if (!transport.TransportDescription.AvailableRequirement.Check(transport, args))
            {
                transport = null;
            }

            args.ReturnToPool();
            return transport;
        }

        private void CalculatePlayerOnLocation(Data resultData)
        {
            TransportModel globalMapTransport = _player.Transport.GetGlobalMapTransport();
            Vector3 position;
            Vector3 rotation;
            if (globalMapTransport != null && RideOnTransport(_character) && !IsAtvBroken(globalMapTransport))
            {
                LocationSlot? transportSlot = GetTransportSlot(globalMapTransport.Id);
                if (transportSlot.HasValue)
                {
                    position = transportSlot.Value.Position;
                    rotation = transportSlot.Value.Rotation;
                }
                else
                {
                    LocationSlot? enterSlot = GetEnterSlot(_globalMapMovement.EntranceSlot, false);
                    position = enterSlot.Value.Position;
                    rotation = enterSlot.Value.Rotation;
                }
            }
            else
            {
                LocationSlot? enterSlot = GetEnterSlot(_globalMapMovement.EntranceSlot, false);
                position = enterSlot.Value.Position;
                rotation = enterSlot.Value.Rotation;
            }

            if (ArrivedOnBoat(_player, _character))
            {
                LocationSlot? boatSlot = GetEnterSlot("speedboat_spawn", true);
                if (CheckBoatCheckers(_player))
                {
                    position = boatSlot.Value.Position;
                    rotation = boatSlot.Value.Rotation;
                }
            }

            resultData.SetPlayerData(position, rotation);
        }

        private bool CheckBoatCheckers(Player player)
        {
            TransportModel boat = player.Transport.Get<TransportModel>("speedboat");
            BattleContext battleContext = _locationController.BattleController.BattleContext;
            foreach (string resolverId in boat.TransportDescription.IncomingResolvers)
            {
                ILocationActionResolver resolver = player.References.LocationActionResolversDescriptions[resolverId];
                if (resolver.Check(battleContext, player.Character, boat, null))
                {
                    return true;
                }
            }

            return false;
        }

        private bool IsAtvBroken(TransportModel transport)
        {
            if (transport != null && transport.TransportType == "atv")
            {
                return transport.Health.GetAmount() <= transport.Resources["hp_broken_limit"].GetAmount();
            }

            return false;
        }

        private void CalculateTransportAtLocation(string transportId, Data resultData, Dictionary<string, string> occupiedTransportSlots)
        {
            Vector3 position = resultData.PlayerPosition;
            Vector3 rotation = resultData.PlayerRotation;
            TransportModel transport = GetTransport(transportId, _gameManager, _locationController);
            if (transport == null || !transport.ComeWithTransport())
            {
                return;
            }

            bool arrivedOnTransport = _player.Transport.Current == transport.Id && RideOnTransport(_character) && !IsAtvBroken(transport);
            LocationSlot? slot = GetTransportSlot(transport.Id);
            if (slot.HasValue)
            {
                occupiedTransportSlots.TryAdd(slot.Value.Id, transport.Id);
                if (!arrivedOnTransport || ArrivedOnBoat(_player, _character))
                {
                    position = slot.Value.Position;
                    rotation = slot.Value.Rotation;
                }
            }

            Vector3 resultPosition = position;
            Vector3 resultRotation = rotation;
            if (!slot.HasValue)
            {
                CalculateTransportShiftAtLocation(transport, position, rotation, arrivedOnTransport, out resultPosition, out resultRotation, true);
            }

            resultData.AddTransport(transport.Id, resultPosition, resultRotation, arrivedOnTransport);
        }

        private LocationSlot? GetTransportSlot(string transportId)
        {
            if (_player.Transport.Current == transportId &&
                (!_location.IsEntranceSlotForLastCheckpoint(transportId) || RideOnTransport(_character)))
            {
                return GetEnterSlot("transport_spawn", true);
            }

            LocationSlot? slot = GetEnterSlot(transportId, true);
            if (!slot.HasValue)
            {
                slot = GetEnterSlot("transport_spawn", true);
            }

            return slot;
        }

        private void CalculateBoatPosition(Data resultData)
        {
            TransportModel boat = GetTransport("speedboat", _gameManager, _locationController);
            if (boat == null)
            {
                return;
            }

            LocationSlot? slot = GetEnterSlot("speedboat_spawn", true);
            if (!slot.HasValue)
            {
                return;
            }

            Vector3 startPosition = slot.Value.Position;
            Vector3 startRotation = slot.Value.Rotation;
            bool arrivedOnBoat = ArrivedOnBoat(_player, _character);
            if (!arrivedOnBoat)
            {
                startRotation.y -= 90f;
            }

            CalculateTransportShiftAtLocation(boat, startPosition, startRotation, arrivedOnBoat, out Vector3 resultPosition, out Vector3 resultRotation, false);
            resultData.AddTransport(boat.Id, resultPosition, resultRotation, arrivedOnBoat);
        }

        private static bool RideOnTransport(CharacterModel character)
        {
            return character.States["drive"].Activated || LdoePlayerPrefs.GetInt("drive_transport", 0) > 0;
        }

        private static void CalculateTransportShiftAtLocation(
            TransportModel transport,
            Vector3 startPosition,
            Vector3 startRotation,
            bool arrivedOnTransport,
            out Vector3 resultPosition,
            out Vector3 resultRotation,
            bool rayCastAtGround = true)
        {
            resultPosition = startPosition;
            resultRotation = startRotation;
            if (arrivedOnTransport)
            {
                if (rayCastAtGround)
                {
                    if (Physics.Raycast(startPosition + Vector3.up, Vector3.down, out RaycastHit hit, 1.2f, 1 << LayerMask.NameToLayer("Ground")))
                    {
                        startPosition.y = hit.point.y;
                    }
                }

                resultPosition = startPosition;
                if (transport.TransportDescription.HeavyTransport)
                {
                    resultPosition = resultPosition.normalized * (startPosition.magnitude + transport.TransportDescription.ArriveOffset * 1.5f);
                }
            }
            else
            {
                resultPosition = startPosition - Quaternion.Euler(startRotation) * (Vector3.forward * transport.TransportDescription.ArriveOffset);
                resultRotation.y += 90f;
            }
        }

        private static IEnumerable<IFurnitureBuilding> GetCarpets(LocationModel location)
        {
            return location.BuilderModel.Furnitures.GetByType("spawn_point");
        }

        private static bool ArrivedOnBoat(Player player, CharacterModel characterModel)
        {
            return player.Resources.Get<IResource>("speedboat").GetAmount() >= 1.0 &&
                   player.Transport.Get<TransportModel>("speedboat").ComeWithTransport() &&
                   RideOnTransport(characterModel);
        }

        private void GetEntranceSlotPose(TransportModel transport, out Vector3 position, out Vector3 rotation)
        {
            Vector3 slot = _locationController.LocationModel.EntranceSlots[transport.Description.Id];
            position = new Vector3(slot.x, 0.2f, slot.z);
            rotation = new Vector3(0f, slot.y, 0f);
        }

        private static bool TryGetBikeGarage(References references, LocationModel location, out IFurnitureBuilding building)
        {
            return TryGetGarage(references, location, "furniture_bike_garage", out building);
        }

        private static bool TryGetAtvGarage(References references, LocationModel location, out IFurnitureBuilding building)
        {
            return TryGetGarage(references, location, "furniture_atv_garage", out building);
        }

        private static bool TryGetGarage(References references, LocationModel location, string garageBuildingId, out IFurnitureBuilding building)
        {
            bool result = UpgradeBuildingHelper.TryGetBuildingsOrNextGrade(references, location, garageBuildingId, out IEnumerable<IFurnitureBuilding> buildings);
            building = buildings?.FirstOrDefault();
            return result;
        }

        public LocationSlot? GetEnterSlot(string entranceSlot, bool entranceOnly = false)
        {
            if (!string.IsNullOrEmpty(entranceSlot))
            {
                foreach (LocationSlot slot in _locationController.FixedEntranceSlots)
                {
                    if (slot.Id == entranceSlot)
                    {
                        return slot;
                    }
                }
            }

            if (entranceOnly)
            {
                return null;
            }

            if (_locationController.PlayerSpawnSlot.HasValue)
            {
                return _locationController.PlayerSpawnSlot.Value;
            }

            return _locationController.RandomEntranceSlots[UnityEngine.Random.Range(0, _locationController.RandomEntranceSlots.Count)];
        }
    }
}
