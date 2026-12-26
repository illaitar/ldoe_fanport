// PORTED_CLASS: Assets.Core.Models.Analytics.RadioDefence.RadioDefenceStatsController
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.BoolFlags;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Resources;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Users;
using Assets.Core.Models.Weapon;
using LocalPackages.Producer.Runtime;
using UnityEngine;

namespace Assets.Core.Models.Analytics.RadioDefence
{
    public class RadioDefenceStatsController : BaseCoreController
    {
        public const string FailCauseNone = "none";
        public const string FailCauseDeath = "death";
        public const string FailCauseRadio = "radio";
        public const string FailCauseLeave = "leave";
        public const string FailCauseError = "error";
        public const string FailCauseDisconnect = "disconnect";
        private const string StatusFinish = "finish";
        private const string StatusFail = "fail";
        private const string BuffSeparator = "_";

        private readonly GameManager _manager;
        private readonly RadioDefenceStatsAnalyticsDescription _description;
        private readonly RadioDefenceRunStatsModel _stats;
        private readonly HashSet<CharacterModel> _runEnemies = new HashSet<CharacterModel>();
        private readonly Dictionary<CharacterModel, RadioDefenceDamageSource> _lastKnownSources = new Dictionary<CharacterModel, RadioDefenceDamageSource>();
        private LocationModel _location;
        private CharacterModel _playerCharacter;
        private ProducerHandle _runHandle;
        private bool _isRunObserved;

        // PORTED_RVA: 0x5f4def8
        public RadioDefenceStatsController(GameManager manager, RadioDefenceStatsAnalyticsDescription description, RadioDefenceRunStatsModel stats)
        {
            _manager = manager;
            _description = description;
            _stats = stats;
        }

        // PORTED_RVA: 0x5f4e018
        public string GetFailCause(bool isVictory)
        {
            if (isVictory)
            {
                return FailCauseNone;
            }

            if (!_stats.IsActive || string.IsNullOrEmpty(_stats.EndReason))
            {
                return FailCauseDisconnect;
            }

            return _stats.EndReason;
        }

        // PORTED_RVA: 0x5f4e0b0
        public void OnBuildingBroken(IBuilding building, LocationModel location)
        {
            if (location == null || !_stats.IsActive || location.BuilderModel == null)
            {
                return;
            }

            if (location.BuilderModel.Walls.ContainsBuilding(building))
            {
                _stats.AddDestroyedWall();
            }
            else if (location.BuilderModel.Furnitures.ContainsBuilding(building))
            {
                if (RadioDefenceDamageSourceClassifier.IsDefensiveStructure(building.Description.Type))
                {
                    _stats.AddDestroyedTrap();
                }
                else
                {
                    _stats.AddDestroyedWorkbench();
                }
            }
            else if (location.BuilderModel.WallDecors.ContainsBuilding(building))
            {
                _stats.AddDestroyedWorkbench();
            }
            else
            {
                return;
            }

            MarkSaveDirty();
        }

        // PORTED_RVA: 0x5f4e5a0
        public void SendRunSummary(bool isVictory, int difficultyLevel, int currency1, int currency2)
        {
            if (!_stats.IsActive)
            {
                return;
            }

            float completion = 1f;
            if (!isVictory)
            {
                float progress = (float)ReadResource(_description.ProgressResourceId);
                completion = Math.Clamp(progress, 0f, 1f);
            }

            float durationSeconds = (float)ReadResource(_description.ElapsedResourceId);
            int duration = Math.Max(0, (int)Math.Round(durationSeconds));

            Dictionary<string, object> fields = new Dictionary<string, object>
            {
                ["difficulty"] = difficultyLevel,
                ["base_power"] = _stats.BasePower,
                ["status"] = isVictory ? StatusFinish : StatusFail,
                ["fail_cause"] = GetFailCause(isVictory),
                ["completion"] = (int)Math.Round(completion * 100f),
                ["destroyed_walls"] = _stats.DestroyedWalls,
                ["destroyed_traps"] = _stats.DestroyedTraps,
                ["destroyed_workbenches"] = _stats.DestroyedWorkbenches,
                ["currency_1"] = currency1,
                ["currency_2"] = currency2,
                ["buff_id"] = string.Join(BuffSeparator, _stats.Buffs),
                ["duration"] = duration
            };

            foreach (RadioDefenceDamageSource source in RadioDefenceDamageSources.All)
            {
                string key = RadioDefenceDamageSources.GetKey(source);
                fields[key + "_kills"] = _stats.GetKills(source);
                fields[key + "_damage"] = _stats.GetDamage(source);
            }

            _manager.AnalyticsManager.CustomTrack(true, true, _description.Category, string.Empty, string.Empty, 1, string.Empty, fields);
            _stats.Reset();
            MarkSaveDirty();
        }

        // PORTED_RVA: 0x5f4eeb8
        protected override void OnActivate()
        {
            ProducerManager producerManager = _manager.ProducerService.Manager;
            producerManager.OnStarted += OnProducerStarted;
            producerManager.OnCompleted += OnProducerCompleted;
            producerManager.OnStopped += OnProducerStopped;
            producerManager.OnFailed += OnProducerFailed;
            _manager.LocationsManager.OnLocationChanged += OnLocationChanged;
            ObserveLocation(_manager.LocationsManager.Current);
        }

        // PORTED_RVA: 0x5f4f340
        protected override void OnDeactivate()
        {
            ProducerManager producerManager = _manager.ProducerService.Manager;
            if (producerManager != null)
            {
                producerManager.OnStarted -= OnProducerStarted;
                producerManager.OnCompleted -= OnProducerCompleted;
                producerManager.OnStopped -= OnProducerStopped;
                producerManager.OnFailed -= OnProducerFailed;
            }

            _manager.LocationsManager.OnLocationChanged -= OnLocationChanged;
            StopObservingRun();
            ObserveLocation(null);
        }

        // PORTED_RVA: 0x5f4f82c
        private void OnLocationChanged()
        {
            ObserveLocation(_manager.LocationsManager.Current);
        }

        // PORTED_RVA: 0x5f4f0b4
        private void ObserveLocation(LocationModel location)
        {
            if (_location == location)
            {
                return;
            }

            if (_location != null)
            {
                _location.TriggerChanged -= OnTriggerChanged;
                _location.Characters.Created -= OnCharacterCreated;
                _location.Characters.Removed -= OnCharacterRemoved;
            }

            _location = location;

            if (_location != null)
            {
                _location.TriggerChanged += OnTriggerChanged;
                _location.Characters.Created += OnCharacterCreated;
                _location.Characters.Removed += OnCharacterRemoved;
            }
        }

        // PORTED_RVA: 0x5f4f850
        private void OnProducerStarted(ProducerHandle handle, Producer producer)
        {
            if (producer.Id != _description.ProducerId)
            {
                return;
            }

            _runHandle = handle;
            _isRunObserved = true;
        }

        // PORTED_RVA: 0x5f4f8a4
        private void OnProducerCompleted(ProducerOutcomeEvent evt)
        {
            FinishRun(evt, FailCauseNone);
        }

        // PORTED_RVA: 0x5f4f990
        private void OnProducerStopped(ProducerOutcomeEvent evt)
        {
            FinishRun(evt, FailCauseLeave);
        }

        // PORTED_RVA: 0x5f4fa04
        private void OnProducerFailed(ProducerOutcomeEvent evt)
        {
            FinishRun(evt, FailCauseError);
        }

        // PORTED_RVA: 0x5f4f918
        private void FinishRun(ProducerOutcomeEvent evt, string endReason)
        {
            if (!_isRunObserved || !evt.Handle.Equals(_runHandle))
            {
                return;
            }

            _isRunObserved = false;
            _runHandle = default;
            StopObservingRun();

            if (_stats.IsActive && _stats.TrySetEndReason(endReason))
            {
                MarkSaveDirty();
            }
        }

        // PORTED_RVA: 0x5f4fa78
        private void OnTriggerChanged(string triggerId, bool value)
        {
            if (!value)
            {
                return;
            }

            if (triggerId == _description.ActiveTrigger)
            {
                BeginRun();
            }
            else if (triggerId == _description.FailedTrigger)
            {
                if (_stats.IsActive && _stats.TrySetEndReason(FailCauseRadio))
                {
                    MarkSaveDirty();
                }
            }
        }

        // PORTED_RVA: 0x5f4fb48
        private void BeginRun()
        {
            StopObservingRun();
            _stats.Begin(_location.CalcBasePower(), CollectActiveBuffs());
            _playerCharacter = _manager.Player.Character;
            if (_playerCharacter != null)
            {
                _playerCharacter.Died += OnPlayerDied;
            }

            MarkSaveDirty();
        }

        // PORTED_RVA: 0x5f4fc38
        private IEnumerable<string> CollectActiveBuffs()
        {
            foreach (string buffFlag in _description.BuffFlags)
            {
                if (_manager.Player.BoolFlags.TryGetValue(buffFlag, out BoolFlag flag) && flag.IsActive)
                {
                    yield return buffFlag;
                }
            }
        }

        // PORTED_RVA: 0x5f4fcec
        private void OnPlayerDied(CharacterModel character)
        {
            if (_stats.IsActive && _stats.TrySetEndReason(FailCauseDeath))
            {
                MarkSaveDirty();
            }
        }

        // PORTED_RVA: 0x5f4fd58
        private void OnCharacterCreated(Characters.Characters characters, CharacterModel character)
        {
            if (!_stats.IsActive || !_isRunObserved || !RadioDefenceDamageSourceClassifier.IsRunEnemy(character))
            {
                return;
            }

            if (!_runEnemies.Add(character))
            {
                return;
            }

            character.OnHit += OnEnemyHit;
            character.Died += OnEnemyDied;
        }

        // PORTED_RVA: 0x5f4fee0
        private void OnCharacterRemoved(IndexedCollection<CharacterModel, CharactersContext> characters, CharacterModel character)
        {
            if (!_runEnemies.Remove(character))
            {
                return;
            }

            character.OnHit -= OnEnemyHit;
            character.Died -= OnEnemyDied;
            _lastKnownSources.Remove(character);
        }

        // PORTED_RVA: 0x5f5006c
        private void OnEnemyHit(CharacterModel victim, int damage, Vector3 sourcePosition, WeaponDescription weaponDescription, int hitState, string avatarId)
        {
            if (damage <= 0 || !_stats.IsActive)
            {
                return;
            }

            if (TryResolveSource(victim, out RadioDefenceDamageSource source))
            {
                _stats.AddDamage(source, damage);
                MarkSaveDirty();
            }
        }

        // PORTED_RVA: 0x5f501bc
        private void OnEnemyDied(CharacterModel victim)
        {
            if (!_stats.IsActive)
            {
                return;
            }

            if (TryResolveSource(victim, out RadioDefenceDamageSource source))
            {
                _stats.AddKill(source);
                MarkSaveDirty();
            }
        }

        // PORTED_RVA: 0x5f500d0
        private bool TryResolveSource(CharacterModel victim, out RadioDefenceDamageSource source)
        {
            RadioDefenceSourceClassification result = RadioDefenceDamageSourceClassifier.Classify(
                victim,
                _runEnemies,
                _description,
                _manager.References,
                out source);

            if (result == RadioDefenceSourceClassification.Unknown)
            {
                return _lastKnownSources.TryGetValue(victim, out source);
            }

            if (result == RadioDefenceSourceClassification.Known)
            {
                _lastKnownSources[victim] = source;
                return true;
            }

            return false;
        }

        // PORTED_RVA: 0x5f4f534
        private void StopObservingRun()
        {
            foreach (CharacterModel enemy in _runEnemies)
            {
                enemy.OnHit -= OnEnemyHit;
                enemy.Died -= OnEnemyDied;
            }

            _runEnemies.Clear();
            _lastKnownSources.Clear();

            if (_playerCharacter != null)
            {
                _playerCharacter.Died -= OnPlayerDied;
                _playerCharacter = null;
            }
        }

        // PORTED_RVA: 0x5f4ed4c
        private double ReadResource(string resourceId)
        {
            if (string.IsNullOrEmpty(resourceId))
            {
                return 0.0;
            }

            if (_manager.Player.Resources.TryGetValue(resourceId, out IResource resource))
            {
                return resource.GetAmount();
            }

            return 0.0;
        }

        // PORTED_RVA: 0x5f4e4d8
        private static void MarkSaveDirty()
        {
            CryptoManager.LastChangeTs++;
            CryptoManager.SetDirty();
        }
    }
}
