// PORTED_CLASS: Assets.Core.Models.Companions.CompanionSpawner
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Builder;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Assets.Core.Models.NPC.SupportModel;
using Assets.Core.Models.State;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.Companions
{
    public sealed class CompanionSpawner
    {
        private const float CampSpawnInset = 0.5f;
        private const float CampFacingY = 180f;

        // PORTED_RVA: 0x44f2074
        private static readonly Vector3 LocationCampSpawnOffset = new Vector3(0f, 0f, -3f);

        private readonly EntityContext _context;
        private readonly CompanionService _service;
        private readonly Dictionary<string, CompanionBody> _bodies = new Dictionary<string, CompanionBody>();
        private LocationModel _location;
        private IState _playerStealth;

        // PORTED_RVA: 0x44ef6d8
        // PORTED_RVA: 0x44ef788
        public event Action<string> BodyChanged;

        // PORTED_RVA: 0x44ef838
        // PORTED_RVA: 0x44ef8e8
        public event Action<string> RoleChanged;

        // PORTED_RVA: 0x44ef998
        // PORTED_RVA: 0x44efa48
        public event Action<string> CampMoved;

        // PORTED_RVA: 0x44efaf8
        // PORTED_RVA: 0x44efb94
        public event Action LocationEntered;

        // PORTED_RVA: 0x44efc30
        public CompanionSpawner(EntityContext context, CompanionService service)
        {
            _context = context;
            _service = service;
            _service.Changed += OnCompanionChanged;
        }

        // PORTED_RVA: 0x44efd54
        public bool TryGetBody(string companionId, out CharacterModel body)
        {
            body = _bodies.TryGetValue(companionId, out CompanionBody entry) ? entry.Character : null;
            return body != null && !body.IsDisposed && !body.IsDead;
        }

        // PORTED_RVA: 0x44efe18
        public bool TryGetCampCenter(string companionId, out Vector3 center)
        {
            if (TryGetLocationCampPoint(companionId, out center, out _))
            {
                return true;
            }
            if (_location != null
                && _service.TryGetDescription(companionId, out CompanionDescription description)
                && TryGetCampBuilding(description.Camp, out IFurnitureBuilding building))
            {
                center = GetFootprint(building).center;
                center.y = 0f;
                return true;
            }
            return false;
        }

        // PORTED_RVA: 0x44f0684
        public void OnEnterLocation(LocationModel location)
        {
            if (_location != null && _location != location)
            {
                OnLeaveLocation(_location);
            }
            DetachBuilder();
            _service.ReleaseByRequirement();
            _location = location;
            BindPlayerStealth();
            LocationEntered?.Invoke();
            AttachBuilder();
            foreach (CompanionDescription description in _service.All)
            {
                if (ShouldHaveBody(description))
                {
                    Spawn(description);
                }
            }
        }

        // PORTED_RVA: 0x44f0844
        public void OnLeaveLocation(LocationModel location)
        {
            foreach (CompanionDescription description in _service.All)
            {
                Despawn(description.Id, location);
            }
            DetachBuilder();
            _location = null;
        }

        // PORTED_RVA: 0x44f1640
        private void OnCompanionChanged(string companionId)
        {
            if (!_service.TryGetDescription(companionId, out CompanionDescription description))
            {
                return;
            }
            if (!SyncBody(description, out CompanionBody keptBody))
            {
                return;
            }
            keptBody.ApplyLevel(_service.GetLevel(companionId), _service.GetRank(companionId));
            bool inParty = _service.IsInParty(companionId);
            if (inParty != keptBody.InParty)
            {
                keptBody.InParty = inParty;
                keptBody.SyncStealth(_context.Player.Character);
                RoleChanged?.Invoke(companionId);
            }
        }

        // PORTED_RVA: 0x44f0bf0
        private void BindPlayerStealth()
        {
            IState state = _context.Player.Character.States["player_stealth"];
            if (state == _playerStealth)
            {
                return;
            }
            if (_playerStealth != null)
            {
                _playerStealth.Changed -= OnPlayerStealthChanged;
            }
            _playerStealth = state;
            _playerStealth.Changed += OnPlayerStealthChanged;
        }

        // PORTED_RVA: 0x44f1830
        private void OnPlayerStealthChanged(IState state)
        {
            CharacterModel player = _context.Player.Character;
            foreach (CompanionBody body in _bodies.Values)
            {
                body.SyncStealth(player);
            }
        }

        // PORTED_RVA: 0x44f19b8
        private void OnFurnitureChanged(IFurnitureBuilding building)
        {
            foreach (CompanionDescription description in _service.All)
            {
                if (description.Camp.FurnitureId == building.Description.Id
                    && !_service.IsInParty(description.Id)
                    && SyncBody(description, out _))
                {
                    CampMoved?.Invoke(description.Id);
                }
            }
        }

        // PORTED_RVA: 0x44f1c9c
        private void OnFurnitureTranslated(IFurnitureBuilding building, int oldX, int oldY, int newX, int newY)
        {
            OnFurnitureChanged(building);
        }

        // PORTED_RVA: 0x44f1764
        private bool SyncBody(CompanionDescription description, out CompanionBody keptBody)
        {
            keptBody = null;
            if (_location == null)
            {
                return false;
            }
            if (!ShouldHaveBody(description))
            {
                Despawn(description.Id, _location);
                return false;
            }
            if (_bodies.TryGetValue(description.Id, out keptBody))
            {
                return true;
            }
            Spawn(description);
            return false;
        }

        // PORTED_RVA: 0x44f1088
        private bool ShouldHaveBody(CompanionDescription description)
        {
            if (!_location.Description.CanSpawnCompanions)
            {
                return false;
            }
            if (_service.IsInParty(description.Id))
            {
                return true;
            }
            if (_service.TryGetLocationCamp(description.Id, _location, out _))
            {
                return !_service.GetOccupation(description.Id).IsBusy;
            }
            return _context.Player.GlobalMapMovement.InsideHomeLocation
                && _service.IsUnlocked(description.Id)
                && !_service.GetOccupation(description.Id).IsBusy
                && TryGetCampBuilding(description.Camp, out _);
        }

        // PORTED_RVA: 0x44f121c
        private void Spawn(CompanionDescription description)
        {
            if (!TryGetSpawnPoint(description, out Vector3 position, out float rotationY))
            {
                return;
            }
            Characters.Characters characters = _location.Get<Characters.Characters>("characters");
            _bodies.Remove(description.Id, out CompanionBody oldBody);
            characters.TryRemoveAllCharactersWithAvatar(description.AvatarId);
            CharacterModel character = CompanionBody.CreateCharacter(
                _context,
                description,
                _service.GetPartyWeapon(description.Id),
                _context.Player);
            character.SetRotation(new Vector3(0f, rotationY, 0f), true);
            Vector3? spawnPos = oldBody?.Character.SpawnPosition;
            character.SpawnPosition = spawnPos ?? position;
            characters.AddCreatedAvatar(character, position);
            character.InitPosition();

            CompanionBody body = new CompanionBody(
                character,
                _service.IsInParty(description.Id),
                _service.GetLevel(description.Id),
                _service.GetRank(description.Id));
            body.SyncStealth(_context.Player.Character);
            _bodies[description.Id] = body;
            BodyChanged?.Invoke(description.Id);
        }

        // PORTED_RVA: 0x44f154c
        private void Despawn(string companionId, LocationModel location)
        {
            if (!_bodies.Remove(companionId, out CompanionBody body))
            {
                return;
            }
            if (location != null)
            {
                Characters.Characters characters = location.Get<Characters.Characters>("characters");
                characters.TryRemoveAllCharactersWithAvatar(body.Character.AvatarDescription.Id);
            }
            BodyChanged?.Invoke(companionId);
        }

        // PORTED_RVA: 0x44f1ca0
        private bool TryGetSpawnPoint(CompanionDescription description, out Vector3 position, out float rotationY)
        {
            if (_service.IsInParty(description.Id))
            {
                CharacterModel player = _context.Player.Character;
                float dist = (float)_service.GetLevelStat(description.Id, CompanionService.SpawnDistanceStat);
                position = SpawnNpcNearPlayerPoint.GetSpawnPoint(player.Position, dist);
                rotationY = player.Rotation.y;
                return true;
            }
            if (TryGetLocationCampPoint(description.Id, out position, out rotationY))
            {
                return true;
            }
            return TryGetCampPoint(description.Camp, out position, out rotationY);
        }

        // PORTED_RVA: 0x44f1dd4
        private bool TryGetCampPoint(CompanionCampDescription camp, out Vector3 position, out float rotationY)
        {
            position = Vector3.zero;
            rotationY = 0f;
            if (!TryGetCampBuilding(camp, out IFurnitureBuilding building))
            {
                return false;
            }
            rotationY = building.RotationIndex * 90f + CampFacingY;
            Bounds bounds = GetFootprint(building);
            position = InFrontOf(bounds, rotationY);
            position.y = 0f;
            return true;
        }

        // PORTED_RVA: 0x44efecc
        private bool TryGetLocationCampPoint(string companionId, out Vector3 position, out float rotationY)
        {
            position = Vector3.zero;
            rotationY = 0f;
            if (!_service.TryGetLocationCamp(companionId, _location, out LocationObjectModel camp))
            {
                return false;
            }
            position = camp.Position + Quaternion.Euler(camp.Rotation) * LocationCampSpawnOffset;
            rotationY = camp.Rotation.y + CampFacingY;
            return true;
        }

        // PORTED_RVA: 0x44f00b0
        private bool TryGetCampBuilding(CompanionCampDescription camp, out IFurnitureBuilding building)
        {
            if (string.IsNullOrEmpty(camp.FurnitureId))
            {
                building = null;
                return false;
            }
            building = _location.BuilderModel.Furnitures.GetById(camp.FurnitureId).FirstOrDefault();
            return building != null;
        }

        // PORTED_RVA: 0x44f0250
        private Bounds GetFootprint(IFurnitureBuilding building)
        {
            RectInt rect = building.FurnitureDescription.CalcNecessaryPlace(building.X, building.Y, building.RotationIndex);
            Vector3 zero = _location.Description.GridPointToReal(0, 0);
            Vector3 one = _location.Description.GridPointToReal(1, 1);
            Vector3 cellSize = one - zero;
            Vector3 pMin = _location.Description.GridPointToReal(rect.xMin, rect.yMin);
            Vector3 pMax = _location.Description.GridPointToReal(rect.xMax - 1, rect.yMax - 1);
            Bounds bounds = new Bounds(pMin, cellSize);
            bounds.Encapsulate(new Bounds(pMax, cellSize));
            return bounds;
        }

        // PORTED_RVA: 0x44f1f74
        private static Vector3 InFrontOf(Bounds bounds, float rotationY)
        {
            Vector3 forward = Quaternion.Euler(0f, rotationY, 0f) * Vector3.forward;
            float dist = Mathf.Max(0f, Mathf.Abs(forward.x) * bounds.extents.x + Mathf.Abs(forward.z) * bounds.extents.z - CampSpawnInset);
            return bounds.center + forward * dist;
        }

        // PORTED_RVA: 0x44f0e5c
        private void AttachBuilder()
        {
            if (_location == null)
            {
                return;
            }
            IBuilderModel builder = _location.BuilderModel;
            builder.OnAddFurnitureBuilding += OnFurnitureChanged;
            builder.OnRemoveFurnitureBuilding += OnFurnitureChanged;
            builder.OnTranslateFurnitureBuilding += OnFurnitureTranslated;
        }

        // PORTED_RVA: 0x44f09ac
        private void DetachBuilder()
        {
            if (_location == null)
            {
                return;
            }
            IBuilderModel builder = _location.BuilderModel;
            builder.OnAddFurnitureBuilding -= OnFurnitureChanged;
            builder.OnRemoveFurnitureBuilding -= OnFurnitureChanged;
            builder.OnTranslateFurnitureBuilding -= OnFurnitureTranslated;
        }
    }
}
