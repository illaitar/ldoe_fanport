// PORTED_CLASS: Assets.Core.Game.Battle.CharactersCullingScheduler
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using Assets.Core.Game.Battle.Character;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.Location;
using Assets.Core.Manager;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Game.Battle
{
    public sealed class CharactersCullingScheduler : IDisposable
    {
        public enum Result
        {
            Restored = 0,
            Culled = 1,
        }

        public enum Mode
        {
            None = 0,
            OnlyVisual = 1,
            VisualAndBehaviour = 2,
        }

        public sealed class CharacterState
        {
            private Vector3? _spawnPosition;

            public Mode DepthMode { get; }
            public CharacterModel Model { get; }
            public bool Scheduled { get; private set; }
            public bool Culled { get; private set; }
            public bool BehaviourRegistered { get; private set; }

            // PORTED_RVA: 0x4a33364
            public Vector3 SpawnPosition
            {
                get
                {
                    if (!_spawnPosition.HasValue)
                    {
                        _spawnPosition = Model.Position;
                    }

                    return _spawnPosition.Value;
                }
            }

            // PORTED_RVA: 0x4a32368
            public CharacterState(Mode mode, CharacterModel model)
            {
                DepthMode = mode;
                Model = model;
            }

            // PORTED_RVA: 0x4a323a4
            public void Set(bool scheduled, bool culled)
            {
                Scheduled = scheduled;
                Culled = culled;
            }

            // PORTED_RVA: 0x4a3248c
            public void TryRegisterBehaviour(BattleController battleController, LocationCharactersController locationCharactersController = null)
            {
                if (BehaviourRegistered)
                {
                    return;
                }

                locationCharactersController?.CreateBattleContextForCharacter(Model);
                battleController.RegisterInSystems(Model);
                BehaviourRegistered = true;
            }

            // PORTED_RVA: 0x4a32eb0
            public void TryUnregisterBehaviour(BattleController battleController)
            {
                if (DepthMode == Mode.OnlyVisual)
                {
                    return;
                }

                battleController.UnregisterFromSystems(Model);
                if (battleController.BattleContexts.Remove(Model, out BattleContext battleContext))
                {
                    battleContext.ManagerModelView.Dispose();
                }

                RestoreSpawnPosition();
                BehaviourRegistered = false;
            }

            // PORTED_RVA: 0x4a33264
            public void RestoreSpawnPosition()
            {
                if (!Model.IsDead)
                {
                    Model.SetPosition(SpawnPosition, true, false, true);
                }
            }
        }

        private readonly GameManager _manager;
        private readonly BattleController _battleController;
        private readonly LocationCharactersController _locationCharactersController;
        private readonly CharactersCullingDescription _description;
        private readonly Dictionary<CharacterModel, CharacterState> _registeredCharacterStates;
        private readonly List<(CharacterModel, Result)> _preparedCharacters;
        private readonly Queue<CharacterModel> _restoreScheduledCharacters;
        private readonly Queue<CharacterModel> _cullScheduledCharacters;

        // PORTED_RVA: 0x4a31bc4
        public IReadOnlyDictionary<CharacterModel, CharacterState> RegisteredCharacterStates => _registeredCharacterStates;

        // PORTED_RVA: 0x4a31bcc
        public CharactersCullingScheduler(GameManager manager, BattleController battleController, LocationCharactersController locationCharactersController, CharactersCullingDescription description)
        {
            _manager = manager;
            _battleController = battleController;
            _locationCharactersController = locationCharactersController;
            _description = description;

            int count = battleController.Location.Characters.Count;
            _registeredCharacterStates = new Dictionary<CharacterModel, CharacterState>(count);
            int quarter = count / 4;
            _preparedCharacters = new List<(CharacterModel, Result)>(quarter);
            _restoreScheduledCharacters = new Queue<CharacterModel>(quarter);
            _cullScheduledCharacters = new Queue<CharacterModel>(quarter);
        }

        // PORTED_RVA: 0x4a31dcc
        public bool IsScheduledOrCulled(CharacterModel characterModel)
        {
            return _registeredCharacterStates.TryGetValue(characterModel, out CharacterState state) && (state.Scheduled || state.Culled);
        }

        // PORTED_RVA: 0x4a31e68
        public bool RegisterPredefinedCharacter(CharacterModel character)
        {
            if (_registeredCharacterStates.ContainsKey(character))
            {
                return true;
            }

            Mode mode = GetCharacterDepthModeByFilters(character);
            bool culled = mode != Mode.None && !IsCharacterInsidePlayerVisibleRadius(character);
            CharacterState state = new CharacterState(mode, character);
            state.Set(false, culled);

            if (culled)
            {
                character.InitPosition();
                if (mode == Mode.OnlyVisual)
                {
                    state.TryRegisterBehaviour(_battleController, _locationCharactersController);
                }
            }

            _registeredCharacterStates.Add(character, state);
            character.Died += OnCharacterDied;
            return !culled;
        }

        // PORTED_RVA: 0x4a32048
        private Mode GetCharacterDepthModeByFilters(CharacterModel character)
        {
            Mode mode = (Mode)_description.DepthMode;
            foreach (CharactersCullingFilterDescription filter in _description.Filters)
            {
                if (character.AvatarDescription.Tags.Overlaps(filter.AvatarTags) || filter.AvatarIds.Contains(character.AvatarDescription.Id))
                {
                    return (Mode)filter.OverridenDepthMode;
                }
            }

            return mode;
        }

        // PORTED_RVA: 0x4a323b0
        private bool IsCharacterInsidePlayerVisibleRadius(CharacterModel character)
        {
            float radius = character.IsDead ? _description.CorpseRadius : _description.Radius;
            return (character.Position - _manager.Player.Character.Position).sqrMagnitude < radius * radius;
        }

        // PORTED_RVA: 0x4a3250c
        public IEnumerable<(CharacterModel, Result)> ScheduleAndGetPrepared()
        {
            ScheduleCharacters();
            _preparedCharacters.Clear();
            if (!TrySetPreparedCharacters(_restoreScheduledCharacters, Result.Restored, _description.RestoreRatePercentPerFrame))
            {
                TrySetPreparedCharacters(_cullScheduledCharacters, Result.Culled, _description.CullRatePercentPerFrame);
            }

            return _preparedCharacters;
        }

        // PORTED_RVA: 0x4a32610
        private void ScheduleCharacters()
        {
            foreach (KeyValuePair<CharacterModel, CharacterState> kvp in _registeredCharacterStates)
            {
                CharacterModel character = kvp.Key;
                CharacterState state = kvp.Value;
                if (state.Scheduled || state.DepthMode == Mode.None)
                {
                    continue;
                }

                bool inside = IsCharacterInsidePlayerVisibleRadius(character);
                if (inside && state.Culled)
                {
                    state.Set(true, false);
                    _restoreScheduledCharacters.Enqueue(character);
                }
                else if (!inside && !state.Culled)
                {
                    state.Set(true, false);
                    _cullScheduledCharacters.Enqueue(character);
                }
            }
        }

        // PORTED_RVA: 0x4a32854
        private bool TrySetPreparedCharacters(Queue<CharacterModel> scheduledCharacters, Result scheduleResult, float getRatePercentPerFrame)
        {
            if (scheduledCharacters.Count == 0)
            {
                return false;
            }

            int maxCount = Math.Max(1, (int)Math.Round(getRatePercentPerFrame * 0.01f * scheduledCharacters.Count));
            while (scheduledCharacters.Count > 0 && _preparedCharacters.Count < maxCount)
            {
                CharacterModel character = scheduledCharacters.Dequeue();
                if (scheduleResult == Result.Culled)
                {
                    if (_registeredCharacterStates[character].DepthMode == Mode.OnlyVisual)
                    {
                        _battleController.LocationController.ActionControllers.TryDisposeView(character);
                    }
                    else
                    {
                        _battleController.Location.Actions.ForceDisposeActionsByOwnerTarget(character);
                    }
                }

                _preparedCharacters.Add((character, scheduleResult));
            }

            return _preparedCharacters.Count > 0;
        }

        // PORTED_RVA: 0x4a32b70
        // PORTED_RVA: 0x4a32c30
        // PORTED_RVA: 0x4a33318
        public void RegisterCharacter(CharacterModel character, CharacterController avatarCharacterController)
        {
            CharacterState state = TryRegister();
            state.TryRegisterBehaviour(_battleController);
            bool updatePosition = character.IsDead || !state.Scheduled || state.DepthMode == Mode.OnlyVisual;
            avatarCharacterController.DelayedSetStartPosition(updatePosition);

            CharacterState TryRegister()
            {
                if (_registeredCharacterStates.TryGetValue(character, out CharacterState existing))
                {
                    MarkAsRestored(existing);
                    return existing;
                }

                CharacterState created = new CharacterState(GetCharacterDepthModeByFilters(character), character);
                _registeredCharacterStates.Add(character, created);
                character.Died += OnCharacterDied;
                MarkAsRestored(created);
                return created;
            }

            void MarkAsRestored(CharacterState targetState)
            {
                targetState.Set(false, false);
                if (targetState.DepthMode == Mode.OnlyVisual)
                {
                    _battleController.LocationController.ActionControllers.TryCreateView(character);
                }
            }
        }

        // PORTED_RVA: 0x4a32d9c
        public void TryUnregister(CharacterModel character, bool temporary)
        {
            if (!_registeredCharacterStates.TryGetValue(character, out CharacterState state))
            {
                return;
            }

            state.TryUnregisterBehaviour(_battleController);
            if (temporary)
            {
                state.Set(false, true);
            }
            else
            {
                character.Died -= OnCharacterDied;
                _registeredCharacterStates.Remove(character);
            }
        }

        // PORTED_RVA: 0x4a32fd4
        private void OnCharacterDied(CharacterModel character)
        {
            if (_registeredCharacterStates.TryGetValue(character, out CharacterState state) && state.Culled && state.DepthMode == Mode.OnlyVisual)
            {
                _battleController.Location.Actions.ForceDisposeActionsByOwnerTarget(character);
                _battleController.UnregisterFromSystems(character);
            }
        }

        // PORTED_RVA: 0x4a330a0
        public void Dispose()
        {
            foreach (KeyValuePair<CharacterModel, CharacterState> kvp in _registeredCharacterStates)
            {
                kvp.Key.Died -= OnCharacterDied;
                kvp.Value.RestoreSpawnPosition();
            }

            _registeredCharacterStates.Clear();
            _preparedCharacters.Clear();
            _restoreScheduledCharacters.Clear();
            _cullScheduledCharacters.Clear();
        }
    }
}
