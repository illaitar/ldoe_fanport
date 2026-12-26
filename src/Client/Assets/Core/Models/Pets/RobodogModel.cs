// PORTED_CLASS: Assets.Core.Models.Pets.RobodogModel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Avatar.View;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Model;
using Assets.Core.Models.Property;
using Assets.Core.Models.Resources;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users;
using Extensions;
using fastJSON;
using UnityEngine;

namespace Assets.Core.Models.Pets
{
    public sealed class RobodogModel : IModel, ISerializableObject
    {
        private const string SpawnPointKey = "robodog_spawn_point";
        private const int EnergyChangeIntervalSeconds = 10;
        private readonly EntityContext _context;
        private readonly RobodogModelDescription _description;
        private readonly RobodogSpawnDescription _spawnDescription;
        private readonly double _energyLossPerInterval;
        private readonly double _energyChargePerSec;
        private readonly RobodogModulesController _modules;
        private readonly LimitedResource _energyResource;
        private readonly IDictionary<string, object> _savedCharacterNode;
        private CharacterModel _characterModel;
        private bool _onAttached;
        private bool _isActive;
        private bool _followMode;
        private int _energyTickCounter;
        private double _chargeTs;
        private bool _isCompactingDragBox;

        // PORTED_RVA: 0x5cb3cb0
        // PORTED_RVA: 0x5cb3d4c
        public event Action ModeChanged;

        // PORTED_RVA: 0x5cb3de8
        // PORTED_RVA: 0x5cb3e84
        public event Action DockChanged;

        // PORTED_RVA: 0x5cb3afc
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5cb3b04
        public bool IsActive => _isActive;

        // PORTED_RVA: 0x5cb3b0c
        public bool IsFollowMode => _followMode;

        // PORTED_RVA: 0x5cb3b14
        public bool IsDockedAtStation =>
            !_isActive && _context.Player.GlobalMapMovement.InsideHomeLocation && HasChargingStation();

        // PORTED_RVA: 0x5cb3b94
        public CharacterModel CharacterModel => _characterModel;

        // PORTED_RVA: 0x5cb3b9c
        public LimitedResource EnergyResource => _energyResource;

        // PORTED_RVA: 0x5cb3ba4
        public bool IsOutOfEnergy => _energyResource.GetAmount() <= 0.0;

        // PORTED_RVA: 0x5cb3bd4
        public double MaxEnergy => _energyResource.Maximum - _energyResource.DecreaseAmount;

        // PORTED_RVA: 0x5cb3c98
        public string OutOfEnergySound => _description.OutOfEnergySound;

        // PORTED_RVA: 0x5cb3c1c
        public string GetRandomDragSound()
        {
            return _description.DragSounds[UnityEngine.Random.Range(0, _description.DragSounds.Count)];
        }

        // PORTED_RVA: 0x5cb3f20
        public RobodogModel(EntityContext context, IDictionary<string, object> initNode)
        {
            _isActive = initNode.GetBool("active", false);
            _followMode = initNode.GetBool("follow_mode", true);
            _chargeTs = initNode.GetDouble("charge_ts", 0.0);
            _savedCharacterNode = initNode.TryGetNode("character");
            _context = context;
            _description = _context.References.RobodogModelDescription;
            _spawnDescription = _description.SpawnDescription;
            _energyLossPerInterval = _description.EnergyLossPerInterval.Generate(_context.Player, null);
            _energyChargePerSec = _description.EnergyChargePerSec.Generate(_context.Player, null);
            _energyResource = _context.Player.Resources.Get<LimitedResource>("robodog_energy");
            double dragBoxDurabilityLossPerSec = _description.DragBoxDurabilityLossPerSec.Generate(_context.Player, null);
            double inventoryDurabilityLossPerSec = _description.InventoryDurabilityLossPerSec.Generate(_context.Player, null);
            _modules = new RobodogModulesController(
                _energyResource,
                _context,
                _energyLossPerInterval,
                dragBoxDurabilityLossPerSec,
                inventoryDurabilityLossPerSec);
        }

        // PORTED_RVA: 0x5cb4460
        public void SetActiveRobodog(bool isActive)
        {
            if (_isActive == isActive)
            {
                return;
            }
            if (!isActive)
            {
                _chargeTs = _context.Player.TimeNow;
            }
            else
            {
                ApplyCharge();
            }
            _isActive = isActive;
        }

        // PORTED_RVA: 0x5cb46f4
        public void ToggleBehaviourMode()
        {
            SetFollowMode(!_followMode);
        }

        // PORTED_RVA: 0x5cb4704
        public void SetFollowMode(bool followMode)
        {
            if (_followMode == followMode)
            {
                return;
            }
            _followMode = followMode;
            if (_isActive && _characterModel != null)
            {
                _characterModel.States.Deactivate("cancel_action");
                _characterModel.SetBehaviour(GetActiveBehaviourId());
            }
            ModeChanged?.Invoke();
        }

        // PORTED_RVA: 0x5cb482c
        private string GetActiveBehaviourId()
        {
            return _followMode ? _spawnDescription.FollowBehaviourId : _spawnDescription.BehaviourId;
        }

        // PORTED_RVA: 0x5cb4860
        public bool HasAtv()
        {
            foreach (TransportModel transport in _context.Player.Transport.GetAllTransport())
            {
                if (transport.TransportType == "atv" && transport.DragBoxInventories != null)
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x5cb4b80
        public bool HasMotorcycle()
        {
            foreach (TransportModel transport in _context.Player.Transport.GetAllTransport())
            {
                if (transport.TransportType == "motorcycle" && transport.DragBoxInventories != null)
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x5cb4ea0
        public bool HasTransportDragBoxSpace()
        {
            foreach (TransportModel transport in _context.Player.Transport.GetAllTransport())
            {
                if (transport.DragBoxInventories != null && transport.HasFreeDragBoxSlot())
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x5cb5194
        public void OnEnterLocation(LocationModel locationModel)
        {
            if (_context.Player.GlobalMapMovement.InsideHomeLocation)
            {
                SetActiveRobodog(false);
                ApplyCharge();
                if (HasChargingStation())
                {
                    SpawnAtStation(locationModel);
                }
                return;
            }

            if (_isActive)
            {
                TrySpawnActiveRobodog(locationModel);
                return;
            }

            ApplyCharge();
        }

        // PORTED_RVA: 0x5cb5354
        public void OnLeaveLocation(LocationModel locationModel)
        {
            RemoveFromLocation(locationModel);
        }

        // PORTED_RVA: 0x5cb5318
        public void TrySpawnActiveRobodog(LocationModel locationModel)
        {
            if (_isActive)
            {
                SpawnActive(locationModel);
            }
        }

        // PORTED_RVA: 0x5cb53e8
        private void SpawnActive(LocationModel locationModel)
        {
            if (!locationModel.Description.CanSpawnRobodog)
            {
                Detach();
                return;
            }

            if (!TryGetStationSpawnPoint(locationModel, out Vector3 position, out float rotationY))
            {
                position = _spawnDescription.Position.Generate(_context.Player, locationModel);
                rotationY = _spawnDescription.Rotation;
            }

            Spawn(locationModel, GetActiveBehaviourId(), position, rotationY, true);
            ModeChanged?.Invoke();
            DockChanged?.Invoke();
        }

        // PORTED_RVA: 0x5cb5688
        private bool TryGetStationSpawnPoint(LocationModel locationModel, out Vector3 position, out float rotationY)
        {
            position = Vector3.zero;
            rotationY = 0f;
            foreach (string furnitureId in _description.ChargingStationFurnitureIds)
            {
                foreach (IFurnitureBuilding building in locationModel.BuilderModel.Furnitures.GetById(furnitureId))
                {
                    if (building.TryGetStructurePoint(SpawnPointKey, out position))
                    {
                        position.y = 0f;
                        rotationY = building.Get<ActualProperty<Vector3>>("rotation_on_scene").Value.y;
                        return true;
                    }
                }
            }
            return false;
        }

        // PORTED_RVA: 0x5cb5224
        private void SpawnAtStation(LocationModel locationModel)
        {
            if (!HasChargingStation())
            {
                return;
            }

            Characters.Characters characters = locationModel.Get<Characters.Characters>("characters");
            characters.TryRemoveAllCharactersWithAvatar(_spawnDescription.AvatarId);
            GetOrCreateCharacterModel(_spawnDescription.AvatarId);
            SyncDragBoxState();
            _modules.ApplyBroken();
            CompactDragBoxCells();
            Detach();
            DockChanged?.Invoke();
        }

        // PORTED_RVA: 0x5cb6908
        public CharacterModel EnsureDockedCharacterModel()
        {
            if (!IsDockedAtStation)
            {
                return null;
            }

            GetOrCreateCharacterModel(_spawnDescription.AvatarId);
            SyncDragBoxState();
            _modules.ApplyBroken();
            CompactDragBoxCells();
            return _characterModel;
        }

        // PORTED_RVA: 0x5cb5d64
        private void Spawn(LocationModel locationModel, string behaviourId, Vector3 position, float rotationY, bool attachTick)
        {
            Characters.Characters characters = locationModel.Get<Characters.Characters>("characters");
            characters.TryRemoveAllCharactersWithAvatar(_spawnDescription.AvatarId);
            CharacterModel characterModel = GetOrCreateCharacterModel(_spawnDescription.AvatarId);
            characterModel.SetRotation(new Vector3(0f, rotationY, 0f), true);
            if (!string.IsNullOrEmpty(behaviourId))
            {
                characterModel.SetBehaviour(behaviourId);
            }
            characters.AddCreatedAvatar(characterModel, position);
            characterModel.InitPosition();
            SyncDragBoxState();
            _modules.ApplyBroken();
            CompactDragBoxCells();
            if (attachTick)
            {
                Attach();
            }
            else
            {
                Detach();
            }
        }

        // PORTED_RVA: 0x5cb6a7c
        public bool TryGetBuiltChargingStationId(out string furnitureId)
        {
            furnitureId = null;
            if (!_context.GlobalMap.TryGetLocation("home", out LocationModel home))
            {
                return false;
            }
            foreach (string id in _description.ChargingStationFurnitureIds)
            {
                IFurnitureBuildingDescription descr = _context.References.BuilderFurnitures[id];
                if (home.BuilderModel.Furnitures.CountFurniture(descr) > 0)
                {
                    furnitureId = id;
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x5cb3b7c
        private bool HasChargingStation()
        {
            return TryGetBuiltChargingStationId(out _);
        }

        // PORTED_RVA: 0x5cb6dc0
        public void TryDespawnRobodog(LocationModel locationModel)
        {
            SetActiveRobodog(false);
            if (_context.Player.GlobalMapMovement.InsideHomeLocation && HasChargingStation())
            {
                SpawnAtStation(locationModel);
                return;
            }

            Characters.Characters characters = locationModel.Get<Characters.Characters>("characters");
            characters.TryRemoveAllCharactersWithAvatar(_description.SpawnDescription.AvatarId);
            Detach();
        }

        // PORTED_RVA: 0x5cb5358
        private void RemoveFromLocation(LocationModel locationModel)
        {
            if (locationModel == null)
            {
                return;
            }
            Characters.Characters characters = locationModel.Get<Characters.Characters>("characters");
            characters.TryRemoveAllCharactersWithAvatar(_spawnDescription.AvatarId);
        }

        // PORTED_RVA: 0x5cb6eb8
        public double GetSecondsUntilFullCharge()
        {
            double remaining = MaxEnergy - _energyResource.GetAmount();
            if (remaining > 0.0 && _energyChargePerSec > 0.0)
            {
                return remaining / _energyChargePerSec;
            }
            return 0.0;
        }

        // PORTED_RVA: 0x5cb6f18
        public void SkipCharge()
        {
            if (_isActive)
            {
                return;
            }
            _chargeTs = _context.Player.TimeNow;
            _energyResource.SetAmount(MaxEnergy);
        }

        // PORTED_RVA: 0x5cb454c
        public void ApplyCharge()
        {
            if (_isActive)
            {
                return;
            }
            double now = _context.Player.TimeNow;
            if (!HasChargingStation() || _chargeTs <= 0.0)
            {
                _chargeTs = now;
                return;
            }
            double elapsed = now - _chargeTs;
            _chargeTs = now;
            if (elapsed > 0.0)
            {
                double current = _energyResource.GetAmount();
                if (current < MaxEnergy)
                {
                    _energyResource.SetAmount(Math.Min(MaxEnergy, current + elapsed * _energyChargePerSec));
                }
            }
        }

        // PORTED_RVA: 0x5cb5edc
        private CharacterModel GetOrCreateCharacterModel(string avatarId)
        {
            if (_characterModel != null && _characterModel.AvatarDescription.Id == avatarId && !_characterModel.IsDisposed)
            {
                return _characterModel;
            }

            IDictionary<string, object> node;
            if (_characterModel != null)
            {
                _characterModel.DragBox.StackAdded -= OnDragBoxChanged;
                _characterModel.DragBox.StackRemoved -= OnDragBoxChanged;
                if (_characterModel.AvatarDescription.Id == avatarId)
                {
                    node = SerializeCharacterToNode(_characterModel);
                }
                else
                {
                    node = _savedCharacterNode != null && _savedCharacterNode.Count > 0
                        ? _savedCharacterNode
                        : new Dictionary<string, object>();
                }
            }
            else
            {
                node = _savedCharacterNode != null && _savedCharacterNode.Count > 0
                    ? _savedCharacterNode
                    : new Dictionary<string, object>();
            }

            _characterModel = new CharacterModel(
                avatarId,
                _context.References.Avatars[avatarId],
                _context,
                node,
                false);

            AvatarViewDescription avatarView = _context.References.AvatarsView[avatarId];
            if (node.Count > 0)
            {
                _characterModel.RestoreDynamicStats();
                _characterModel.States.Activate("busy");
                _characterModel.SetName(avatarView.Name);
            }
            else
            {
                _characterModel.Init(
                    avatarView.Name,
                    _context.Player.TimeNow,
                    UnityEngine.Random.Range(0, avatarView.PrefabsLocation.Count),
                    null,
                    _context.Player,
                    "");
            }

            _characterModel.SetSerializable(false);
            _characterModel.DragBox.StackAdded += OnDragBoxChanged;
            _characterModel.DragBox.StackRemoved += OnDragBoxChanged;
            _modules.Attach(_characterModel);
            return _characterModel;
        }

        // PORTED_RVA: 0x5cb7014
        private static IDictionary<string, object> SerializeCharacterToNode(CharacterModel model)
        {
            CustomStringBuilder sb = new CustomStringBuilder(1024);
            JsonWriter writer = new JsonWriter(sb);
            writer.WriteValue(model);
            return JSON.Parse(writer.GetString()) as IDictionary<string, object>;
        }

        // PORTED_RVA: 0x5cb755c
        private void OnDragBoxChanged(IInventoryCell cell, IInventoryStack stack)
        {
            CompactDragBoxCells();
            SyncDragBoxState();
        }

        // PORTED_RVA: 0x5cb65fc
        private void SyncDragBoxState()
        {
            if (_characterModel == null)
            {
                return;
            }
            if (_characterModel.DragBox.IsEmpty())
            {
                _characterModel.States.Deactivate("drag_box");
            }
            else
            {
                _characterModel.States.Activate("drag_box");
            }
        }

        // PORTED_RVA: 0x5cb6888
        private void CompactDragBoxCells()
        {
            if (!_isCompactingDragBox && _characterModel != null)
            {
                _isCompactingDragBox = true;
                CompactCells(_characterModel.DragBox);
                _isCompactingDragBox = false;
            }
        }

        // PORTED_RVA: 0x5cb7574
        public static void CompactCells(IInventories dragBox)
        {
            List<IInventoryCell> cells = new List<IInventoryCell>(dragBox.Cells);
            int writeIndex = 0;
            for (int readIndex = 0; readIndex < cells.Count; readIndex++)
            {
                IInventoryCell sourceCell = cells[readIndex];
                if (!sourceCell.IsEmpty())
                {
                    while (writeIndex < readIndex)
                    {
                        IInventoryCell targetCell = cells[writeIndex];
                        if (targetCell.IsEmpty() && targetCell.IsAccessible)
                        {
                            targetCell.Add(sourceCell.Stack);
                            sourceCell.Clear();
                            writeIndex++;
                            break;
                        }
                        writeIndex++;
                    }
                }
            }
        }

        // PORTED_RVA: 0x5cb6960
        private void Attach()
        {
            if (_onAttached)
            {
                return;
            }
            _context.ModelView.SecondsRate.OnTick += OnSecondsTick;
            _energyResource.AmountChanged += OnEnergyAmountChanged;
            _onAttached = true;
        }

        // PORTED_RVA: 0x5cb5568
        private void Detach()
        {
            if (!_onAttached)
            {
                return;
            }
            _context.ModelView.SecondsRate.OnTick -= OnSecondsTick;
            _energyResource.AmountChanged -= OnEnergyAmountChanged;
            _onAttached = false;
        }

        // PORTED_RVA: 0x5cb7984
        private void OnEnergyAmountChanged(IResource resource, double oldValue, double newValue)
        {
            if (oldValue > 0.0 && newValue <= 0.0)
            {
                _context.AnalyticsManager.RobodogDisabled(_context.Location?.Id);
            }
        }

        // PORTED_RVA: 0x5cb79dc
        private void OnSecondsTick()
        {
            if (!_isActive)
            {
                Detach();
                return;
            }
            if (_characterModel == null)
            {
                return;
            }

            bool isSafe = !_context.Player.GlobalMapMovement.IsInsideLocation
                || _context.Player.GlobalMapMovement.IsOnAnyHomeLocation;

            _energyTickCounter++;
            if (_energyTickCounter >= EnergyChangeIntervalSeconds)
            {
                _energyTickCounter = 0;
                double amount = _energyResource.GetAmount();
                bool energySpent = false;
                if (!isSafe && amount > 0.0 && _characterModel.DragBox.IsEmpty())
                {
                    _energyResource.SetAmount(Math.Max(0.0, amount - _energyLossPerInterval));
                    energySpent = true;
                }
                _modules.SpendBatteryDurability(energySpent);
            }

            if (!isSafe)
            {
                _modules.UpdateExpansionDurability();
                _modules.ApplyBroken();
            }
            else
            {
                _modules.ResetAccumulationDurabilityLossForModules();
            }
        }

        // PORTED_RVA: 0x5cb7ef4
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("active", _isActive);
            writer.NextValue();
            writer.WriteKeyValue("follow_mode", _followMode);
            writer.NextValue();
            writer.WriteKeyValue("charge_ts", _chargeTs);
            writer.NextValue();
            if (_characterModel != null)
            {
                writer.WriteKeyValue("character", (ISerializableObject)_characterModel);
            }
            else
            {
                writer.WriteKeyValue("character", (object)_savedCharacterNode);
            }
            writer.WriteDictionaryEnd();
        }
    }
}
