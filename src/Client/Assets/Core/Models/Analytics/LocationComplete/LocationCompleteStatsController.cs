// PORTED_CLASS: Assets.Core.Models.Analytics.LocationComplete.LocationCompleteStatsController
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Manager;
using Assets.Core.Models.Analytics.Event.Model;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Companions;
using Assets.Core.Models.GlobalMapMovementModel;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users;
using Assets.Core.Models.Weapon;
using UnityEngine;

namespace Assets.Core.Models.Analytics.LocationComplete
{
    public sealed class LocationCompleteStatsController : BaseCoreController
    {
        private const string LocationField = "location";
        private const string TransportField = "transport";
        private const string CompanionField = "companion";
        private const string DroneField = "drone";
        private const string DogField = "dog";
        private const string DamageDealCompanionField = "damage_deal_companion";
        private const string DamageDealDroneField = "damage_deal_drone";
        private const string DamageDealDogField = "damage_deal_dog";
        private const string CompanionEnergyAttackField = "companion_energy_attack";
        private const string CompanionAbilityAttackField = "companion_ability_attack";

        private static readonly HashSet<string> AggregatedFields;
        private static readonly string[] OwnFields;

        private readonly GameManager _manager;
        private readonly LocationCompleteAnalyticsDescription _description;
        private readonly LocationCompleteStatsModel _stats;
        private readonly HashSet<CharacterModel> _observedCharacters = new HashSet<CharacterModel>();
        private LocationModel _location;

        private GlobalMapMovement Movement
        {
            // PORTED_RVA: 0x5f5cadc
            get => _manager.Player.GlobalMapMovement;
        }

        // PORTED_RVA: 0x5f5ea7c
        static LocationCompleteStatsController()
        {
            AggregatedFields = new HashSet<string>
            {
                "damage_deal",
                "damage_get",
                "melee_weapon",
                "range_weapon",
                "throwing_weapon",
                "land_mine_weapon",
                "armor",
                "gasoline"
            };
            OwnFields = new string[]
            {
                DamageDealCompanionField,
                DamageDealDroneField,
                DamageDealDogField,
                CompanionEnergyAttackField,
                CompanionAbilityAttackField
            };
        }

        // PORTED_RVA: 0x5f5cb04
        public LocationCompleteStatsController(GameManager manager, LocationCompleteAnalyticsDescription description, LocationCompleteStatsModel stats)
        {
            _manager = manager;
            _description = description;
            _stats = stats;
        }

        // PORTED_RVA: 0x5f5cbd0
        public void Track(string label, float value)
        {
            if (!_stats.IsActive || !AggregatedFields.Contains(label))
            {
                return;
            }

            _stats.Add(label, value);
        }

        // PORTED_RVA: 0x5f5cdbc
        public void AddCompanionEnergy(string companionId, double amount, bool onAbility)
        {
            if (amount <= 0.0 || !_stats.IsActive)
            {
                return;
            }

            _stats.SetCompanion(companionId);
            _stats.Add(onAbility ? CompanionAbilityAttackField : CompanionEnergyAttackField, (float)amount);
        }

        // PORTED_RVA: 0x5f5ce88
        protected override void OnActivate()
        {
            Movement.MoveStarted += OnMoveStarted;
            Movement.ReturnedHome += OnReturnedHome;
            _manager.LocationsManager.OnLocationChanged += OnLocationChanged;

            if (_stats.IsActive && !IsSessionLocation())
            {
                Finish();
            }

            OnLocationChanged();
        }

        // PORTED_RVA: 0x5f5d1bc
        protected override void OnDeactivate()
        {
            Movement.MoveStarted -= OnMoveStarted;
            Movement.ReturnedHome -= OnReturnedHome;
            _manager.LocationsManager.OnLocationChanged -= OnLocationChanged;
            ObserveLocation(null);
        }

        // PORTED_RVA: 0x5f5d900
        private void OnMoveStarted(GlobalMapMovement movement, double timeToEnd)
        {
            Finish();
        }

        // PORTED_RVA: 0x5f5d904
        private void OnReturnedHome(GlobalMapMovement movement, GlobalMapLocationDescription lastLocation)
        {
            Finish();
        }

        // PORTED_RVA: 0x5f5d108
        private void OnLocationChanged()
        {
            LocationModel location = _manager.LocationsManager.Current;
            if (location != null)
            {
                if (Movement.IsOnAnyHomeLocation)
                {
                    Finish();
                    return;
                }

                if (_stats.IsActive && !IsSessionLocation())
                {
                    Finish();
                }

                if (!_stats.IsActive)
                {
                    Begin();
                }

                UpdateTransport();
            }

            ObserveLocation(location);
        }

        // PORTED_RVA: 0x5f5d01c
        private bool IsSessionLocation()
        {
            if (Movement.IsOnAnyHomeLocation)
            {
                return false;
            }

            return Movement.GlobalMapLocationDescription.Id == _stats.LocationId;
        }

        // PORTED_RVA: 0x5f5d908
        private void Begin()
        {
            _stats.Begin(Movement.GlobalMapLocationDescription.Id);
            MarkSaveDirty();
        }

        // PORTED_RVA: 0x5f5d078
        private void Finish()
        {
            ObserveLocation(null);

            if (!_stats.IsActive)
            {
                return;
            }

            Send();
            _stats.Reset();
            MarkSaveDirty();
        }

        // PORTED_RVA: 0x5f5db2c
        private void Send()
        {
            Dictionary<string, object> fields = new Dictionary<string, object>
            {
                [LocationField] = _stats.LocationId,
                [TransportField] = _stats.Transport,
                [CompanionField] = _stats.CompanionId,
                [DroneField] = _stats.HasDrone,
                [DogField] = _stats.HasDog,
                [LocationsAnalyticsAggregatorModel.MinutesOnLocationKey] = (int)Math.Round((float)_stats.Seconds / 60f)
            };

            foreach (string field in AggregatedFields)
            {
                fields[field] = LocationsAnalyticsAggregatorModel.GetAnalyticsValue(field, _stats.GetCounter(field));
            }

            foreach (string field in OwnFields)
            {
                fields[field] = LocationsAnalyticsAggregatorModel.GetAnalyticsValue(field, _stats.GetCounter(field));
            }

            _manager.AnalyticsManager.CustomTrack(_description.SendToFluent, _description.SendToDevToDev, _description.Category, string.Empty, string.Empty, 1, string.Empty, fields);
        }

        // PORTED_RVA: 0x5f5d99c
        private void UpdateTransport()
        {
            if (!string.IsNullOrEmpty(_stats.Transport))
            {
                return;
            }

            TransportModel transport = _manager.Player.Transport.GetGlobalMapTransport();
            if (transport == null)
            {
                return;
            }

            _stats.SetTransport(_description.GetTransportLabel(transport.TransportType));
        }

        // PORTED_RVA: 0x5f5d330
        private void ObserveLocation(LocationModel location)
        {
            if (_location == location)
            {
                return;
            }

            if (_location != null)
            {
                _location.Characters.Created -= OnCharacterCreated;
                _location.Characters.Removed -= OnCharacterRemoved;
            }

            foreach (CharacterModel character in _observedCharacters)
            {
                character.OnHit -= OnCharacterHit;
            }

            _observedCharacters.Clear();
            _location = location;

            if (_location == null)
            {
                return;
            }

            _location.Characters.Created += OnCharacterCreated;
            _location.Characters.Removed += OnCharacterRemoved;

            foreach (CharacterModel character in _location.Characters)
            {
                Observe(character);
            }
        }

        // PORTED_RVA: 0x5f5e4f0
        private void OnCharacterCreated(Characters.Characters characters, CharacterModel character)
        {
            Observe(character);
        }

        // PORTED_RVA: 0x5f5e4f8
        private void OnCharacterRemoved(IndexedCollection<CharacterModel, CharactersContext> characters, CharacterModel character)
        {
            if (!_observedCharacters.Remove(character))
            {
                return;
            }

            character.OnHit -= OnCharacterHit;
        }

        // PORTED_RVA: 0x5f5e3cc
        private void Observe(CharacterModel character)
        {
            if (!_observedCharacters.Add(character))
            {
                return;
            }

            character.OnHit += OnCharacterHit;
            MarkPresence(character.AvatarDescription.Id);
        }

        // PORTED_RVA: 0x5f5e608
        private void MarkPresence(string avatarId)
        {
            if (_manager.References.Companions.TryGetByAvatar(avatarId, out CompanionDescription companionDescription)
                && _manager.Player.Companions.IsInParty(companionDescription.Id))
            {
                _stats.SetCompanion(companionDescription.Id);
                return;
            }

            if (_description.DroneAvatars.Contains(avatarId))
            {
                _stats.MarkDrone();
            }
            else if (_description.DogAvatars.Contains(avatarId))
            {
                _stats.MarkDog();
            }
        }

        // PORTED_RVA: 0x5f5e75c
        private void OnCharacterHit(CharacterModel victim, int damage, Vector3 sourcePosition, WeaponDescription weaponDescription, int hitState, string avatarId)
        {
            if (damage <= 0 || !_stats.IsActive || string.IsNullOrEmpty(avatarId))
            {
                return;
            }

            if (TryGetCompanionBody(victim.LastHitCharacter, out string companionId))
            {
                _stats.SetCompanion(companionId);
                _stats.Add(DamageDealCompanionField, damage);
                _manager.AnalyticsManager.LocationsAnalyticsAggregatorController?.TrackAllyDamageDeal(damage);
                return;
            }

            if (_description.DroneAvatars.Contains(avatarId))
            {
                _stats.MarkDrone();
                _stats.Add(DamageDealDroneField, damage);
            }
            else if (_description.DogAvatars.Contains(avatarId))
            {
                _stats.MarkDog();
                _stats.Add(DamageDealDogField, damage);
            }
        }

        // PORTED_RVA: 0x5f5e90c
        private bool TryGetCompanionBody(CharacterModel attacker, out string companionId)
        {
            companionId = string.Empty;
            if (attacker == null)
            {
                return false;
            }

            if (!_manager.References.Companions.TryGetByAvatar(attacker.AvatarDescription.Id, out CompanionDescription companionDescription))
            {
                return false;
            }

            if (!_manager.Player.Companions.Spawner.TryGetBody(companionDescription.Id, out CharacterModel body))
            {
                return false;
            }

            if (body != attacker)
            {
                return false;
            }

            companionId = companionDescription.Id;
            return true;
        }

        // PORTED_RVA: 0x5f5da64
        private static void MarkSaveDirty()
        {
            CryptoManager.LastChangeTs++;
            CryptoManager.SetDirty();
        }
    }
}
