// PORTED_CLASS: Assets.Core.Game.Battle.LocationCharactersController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Assets.Core.Any;
using Assets.Core.Ecs.Engine;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Game.Battle.Character.CharacterControllerGenerators;
using Assets.Core.Game.Battle.Location.Generation;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Avatar.View;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Location;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Client.Models.References;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Models.Extensions;
using Models.Unit;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Game.Battle
{
    public sealed class LocationCharactersController
    {
        private readonly WaitForEndOfFrame _waitForEndOfFrame = new WaitForEndOfFrame();
        private readonly Dictionary<CharacterModel, CharacterController> _characters = new Dictionary<CharacterModel, CharacterController>();
        private readonly Dictionary<CharacterModel, SimpleCancellationToken> _bunkerSpawningCharacters = new Dictionary<CharacterModel, SimpleCancellationToken>();
        private Dictionary<CharacterModel, (CharacterModel, bool, SimpleCancellationToken)> _charactersQueue = new Dictionary<CharacterModel, (CharacterModel, bool, SimpleCancellationToken)>();
        private Dictionary<CharacterModel, (CharacterModel, bool, SimpleCancellationToken)> _spawningCharacters = new Dictionary<CharacterModel, (CharacterModel, bool, SimpleCancellationToken)>();
        private BattleController _battleController;
        private Dictionary<CharacterModel, BattleContext> _battleContexts;
        private GameManager _manager;
        private LocationModel _location;
        private References _references;
        private IEngine _engine;
        private BattleContext _battleContext;
        private Characters _locationCharacters;
        private Coroutine _updateRoutine;
        private SimpleCancellationToken _playerCancellationToken;
        private readonly Queue<(Awaiter<bool>, SimpleCancellationToken)> _spawnFrameQueue = new Queue<(Awaiter<bool>, SimpleCancellationToken)>();
        private Coroutine _spawnFrameRoutine;
        private bool _disposed;

        // PORTED_RVA: 0x4a373c4
        // PORTED_RVA: 0x4a37474
        public event Action<CharacterController> CharacterAdded;

        // PORTED_RVA: 0x4a37524
        // PORTED_RVA: 0x4a375d4
        public event Action<CharacterController> CharacterRemoved;

        // PORTED_RVA: 0x4a37684
        // PORTED_RVA: 0x4a395a4
        public IAwaiter<Unit> AllCharactersSpawnedTask => AsyncExtensions.WaitForConditionAsync(() => _charactersQueue.Count == 0 && _spawningCharacters.Count == 0);

        // PORTED_RVA: 0x4a37704
        public IReadOnlyDictionary<CharacterModel, CharacterController> Characters => _characters;

        // PORTED_RVA: 0x4a3770c
        // PORTED_RVA: 0x4a37714
        public CharactersCullingScheduler CharactersCullingScheduler { get; private set; }

        // PORTED_RVA: 0x4a3771c
        // PORTED_RVA: 0x4a39af0
        // PORTED_RVA: 0x4a3a564
        public async IAwaiter<Unit> Init(BattleController battleController)
        {
            _battleController = battleController;
            _disposed = false;
            _battleContext = _battleController.BattleContext;
            _battleContexts = _battleController.BattleContexts;
            _engine = _battleController.Engine;
            _location = _battleController.Location;
            _manager = _battleController.Manager;
            _references = _manager.References;
            _locationCharacters = _location.Characters;
            _updateRoutine = _manager.StartCoroutine(UpdateRoutine());
            _playerCancellationToken = new SimpleCancellationToken();
            CharactersCullingScheduler = _location.Description.CharactersCulling?.CreateResolver(_manager, _battleController, this);

            IEither<Unit, CharacterController> either = await GenerateAvatarViewAsync(_manager.Player.Character, _playerCancellationToken, true);
            if (either.IsRight)
            {
                CharacterController controller = either.AsRight;
                controller.SetStartPosition(true);
                controller.OnDead += OnCharacterDead;
                InnerAddCharacter(_manager.Player.Character, controller);
            }

            await AllCharactersSpawnedTask;

            _locationCharacters.Created += OnCharacterModelAdded;
            _locationCharacters.Removed += OnCharacterRemove;
            return Unit.unit;
        }

        // PORTED_RVA: 0x4a37804
        public bool IsCharacterScheduledOrAlreadyCulled(CharacterModel characterModel)
        {
            return CharactersCullingScheduler != null && CharactersCullingScheduler.IsScheduledOrCulled(characterModel);
        }

        // PORTED_RVA: 0x4a37814
        // PORTED_RVA: 0x4a3966c
        // PORTED_RVA: 0x4a39674
        // PORTED_RVA: 0x4a3bb60
        // PORTED_RVA: 0x4a3c180
        public async IAwaiter<(bool, CharacterController)> TryGetCharacterControllerAsync(CharacterModel characterModel)
        {
            if (_characters.TryGetValue(characterModel, out CharacterController existing))
            {
                return (true, existing);
            }

            if (!_charactersQueue.TryGetValue(characterModel, out (CharacterModel, bool, SimpleCancellationToken) entry) &&
                !_spawningCharacters.TryGetValue(characterModel, out entry))
            {
                return (false, null);
            }

            await AsyncExtensions.WaitForConditionAsync(() => _characters.ContainsKey(characterModel) || entry.Item3.IsCancelled);

            if (_characters.TryGetValue(characterModel, out CharacterController spawned))
            {
                return (true, spawned);
            }

            return (false, null);
        }

        // PORTED_RVA: 0x4a378fc
        // PORTED_RVA: 0x4a37968
        // PORTED_RVA: 0x4a3c1d8
        // PORTED_RVA: 0x4a3c1dc
        // PORTED_RVA: 0x4a3c3b0
        // PORTED_RVA: 0x4a3c3b8
        // PORTED_RVA: 0x4a3c3f0
        private IEnumerator UpdateRoutine()
        {
            while (true)
            {
                yield return Application.isBatchMode ? null : _waitForEndOfFrame;
                yield return Application.isBatchMode ? null : _waitForEndOfFrame;

                if (_charactersQueue.Count > 0)
                {
                    Dictionary<CharacterModel, (CharacterModel, bool, SimpleCancellationToken)> temp = _spawningCharacters;
                    _spawningCharacters = _charactersQueue;
                    _charactersQueue = temp;
                    _charactersQueue.Clear();

                    yield return PlaceCharactersRoutine(_spawningCharacters.Values.ToArray());

                    _spawningCharacters.Clear();
                }

                CullCharacters();
            }
        }

        // PORTED_RVA: 0x4a37990
        private void OnCharacterRemove(IndexedCollection<CharacterModel, CharactersContext> collection, CharacterModel characterModel)
        {
            ScheduleCharacterRemoving(characterModel, false);
        }

        // PORTED_RVA: 0x4a3799c
        private void ScheduleCharacterRemoving(CharacterModel characterModel, bool temporary)
        {
            if (_charactersQueue.TryGetValue(characterModel, out (CharacterModel, bool, SimpleCancellationToken) queued))
            {
                queued.Item3.Cancel();
                _charactersQueue.Remove(characterModel);
                return;
            }

            if (_spawningCharacters.TryGetValue(characterModel, out (CharacterModel, bool, SimpleCancellationToken) spawning))
            {
                spawning.Item3.Cancel();
                _spawningCharacters.Remove(characterModel);
                return;
            }

            DelayedRemoveCharacterFromScene(characterModel, temporary);
        }

        // PORTED_RVA: 0x4a37b78
        private void OnCharacterModelAdded(Characters characters, CharacterModel characterModel)
        {
            ScheduleCharacterSpawning(characterModel, false);
        }

        // PORTED_RVA: 0x4a37c90
        private void CullCharacters()
        {
            if (CharactersCullingScheduler == null)
            {
                return;
            }

            foreach ((CharacterModel character, CharactersCullingScheduler.Result result) in CharactersCullingScheduler.ScheduleAndGetPrepared())
            {
                if (result == CharactersCullingScheduler.Result.Restored)
                {
                    ScheduleCharacterSpawning(character, false);
                }
                else if (result == CharactersCullingScheduler.Result.Culled)
                {
                    ScheduleCharacterRemoving(character, true);
                }
            }
        }

        // PORTED_RVA: 0x4a37b84
        private void ScheduleCharacterSpawning(CharacterModel characterModel, bool savePosition = false)
        {
            if ((CharactersCullingScheduler == null || CharactersCullingScheduler.RegisterPredefinedCharacter(characterModel)) &&
                CheckToSpawn(characterModel))
            {
                _charactersQueue[characterModel] = (characterModel, savePosition, new SimpleCancellationToken());
            }
        }

        // PORTED_RVA: 0x4a37f6c
        private bool CheckToSpawn(CharacterModel character)
        {
            return !_characters.ContainsKey(character) &&
                   !_charactersQueue.ContainsKey(character) &&
                   !_spawningCharacters.ContainsKey(character);
        }

        // PORTED_RVA: 0x4a3801c
        // PORTED_RVA: 0x4a380a4
        // PORTED_RVA: 0x4a3b670
        // PORTED_RVA: 0x4a3b674
        // PORTED_RVA: 0x4a3b930
        // PORTED_RVA: 0x4a3b938
        // PORTED_RVA: 0x4a3b970
        private IEnumerator PlaceCharactersRoutine((CharacterModel, bool, SimpleCancellationToken)[] characterModels)
        {
            List<IAwaiter<Unit>> tasks = new List<IAwaiter<Unit>>(characterModels.Length);
            for (int i = 0; i < characterModels.Length; i++)
            {
                (CharacterModel model, bool savePosition, SimpleCancellationToken token) = characterModels[i];
                if (!token.IsCancelled)
                {
                    tasks.Add(InnerCharacterSpawn(model, savePosition, token));
                }
            }

            IAwaiter<Unit[]> allTask = tasks.WhenAll();
            while (!allTask.IsCompleted)
            {
                CullCharacters();
                yield return null;
            }

            allTask.GetResult();
        }

        // PORTED_RVA: 0x4a380cc
        internal IAwaiter<bool> WaitForSpawnFrameAsync(SimpleCancellationToken cancellationToken)
        {
            Awaiter<bool> awaiter = new Awaiter<bool>();
            if (_disposed || cancellationToken.IsCancelled || _manager == null || _manager.IsQuitting)
            {
                awaiter.Complete(false);
                return awaiter;
            }

            _spawnFrameQueue.Enqueue((awaiter, cancellationToken));
            if (_spawnFrameRoutine == null)
            {
                _spawnFrameRoutine = _manager.StartCoroutine(ProcessSpawnFrameQueue());
            }

            return awaiter;
        }

        // PORTED_RVA: 0x4a38270
        // PORTED_RVA: 0x4a382dc
        // PORTED_RVA: 0x4a3b978
        // PORTED_RVA: 0x4a3b97c
        // PORTED_RVA: 0x4a3bb18
        // PORTED_RVA: 0x4a3bb20
        // PORTED_RVA: 0x4a3bb58
        private IEnumerator ProcessSpawnFrameQueue()
        {
            while (_spawnFrameQueue.Count > 0)
            {
                yield return null;

                while (_spawnFrameQueue.Count > 0)
                {
                    (Awaiter<bool> awaiter, SimpleCancellationToken token) = _spawnFrameQueue.Dequeue();
                    if (_disposed || token.IsCancelled || _manager == null)
                    {
                        awaiter.Complete(false);
                    }
                    else
                    {
                        bool canContinue = !_manager.IsQuitting;
                        awaiter.Complete(canContinue);
                        if (canContinue)
                        {
                            break;
                        }
                    }
                }
            }

            _spawnFrameRoutine = null;
        }

        // PORTED_RVA: 0x4a38304
        public void SpawnCharacter(CharacterModel character, LocationSlot characterSlot, bool savePosition)
        {
            SpawnCharacter(character, characterSlot.Position, characterSlot.Rotation, savePosition);
        }

        // PORTED_RVA: 0x4a3831c
        public void SpawnCharacter(CharacterModel character, Vector3 position, Vector3 rotation, bool savePosition)
        {
            if (!character.InitedPosition && character.Stats["health"].GetAmount() > 0.0)
            {
                character.SetPosition(position, true, false, true);
                character.SetRotation(rotation, true);
            }

            ScheduleCharacterSpawning(character, savePosition);
        }

        // PORTED_RVA: 0x4a384f4
        public void RemoveCharacter(CharacterModel character)
        {
            ScheduleCharacterRemoving(character, false);
        }

        // PORTED_RVA: 0x4a384fc
        // PORTED_RVA: 0x4a3961c
        // PORTED_RVA: 0x4a3a5bc
        // PORTED_RVA: 0x4a3abe0
        private async IAwaiter<Unit> InnerCharacterSpawn(CharacterModel character, bool savePosition, SimpleCancellationToken cancellationToken)
        {
            if (_disposed || cancellationToken.IsCancelled)
            {
                return Unit.unit;
            }

            try
            {
                if (savePosition)
                {
                    character.InitPosition();
                }

                IEither<Unit, CharacterController> either = await GenerateAvatarViewAsync(character, cancellationToken, false);
                if (either.IsLeft)
                {
                    cancellationToken.Cancel();
                    _spawningCharacters.Remove(character);
                    return Unit.unit;
                }

                CharacterController controller = either.AsRight;
                controller.OnDead += OnCharacterDead;
                CreateBattleContextForCharacter(character);
                InnerAddCharacter(character, controller);
                RegisterCharacterInSystems(controller);
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
                cancellationToken.Cancel();
                _spawningCharacters.Remove(character);
            }

            return Unit.unit;

            void RegisterCharacterInSystems(CharacterController controller)
            {
                if (CharactersCullingScheduler != null)
                {
                    CharactersCullingScheduler.RegisterCharacter(character, controller);
                }
                else
                {
                    _battleController.RegisterInSystems(character);
                    controller.DelayedSetStartPosition(true);
                }
            }
        }

        // PORTED_RVA: 0x4a3349c
        public void CreateBattleContextForCharacter(CharacterModel character)
        {
            GameManagerModelView modelView = new GameManagerModelView(_manager, _battleContext.ManagerModelView);
            modelView.Init(_manager);
            _battleContexts[character] = new BattleContext(
                _manager.Player,
                _manager.SyncContext,
                _location,
                _references,
                _manager.AnalyticsManager,
                _manager.Player.TsNow,
                modelView,
                _engine,
                _manager.SyncGameManager.UserNow,
                _manager.LocationsManager);
        }

        // PORTED_RVA: 0x4a38610
        // PORTED_RVA: 0x4a3ac38
        // PORTED_RVA: 0x4a3b618
        public async IAwaiter<Unit> PlaceBunkerCharacter(CharacterModel locationCharacter, Dictionary<string, Dictionary<string, Queue<CharacterController>>> charactersControllers)
        {
            string avatarId = locationCharacter.AvatarDescription.Id;
            string locationCharacterId = locationCharacter.LocationCharacterId;
            CharacterController controller;

            if (charactersControllers.TryGetValue(avatarId, out Dictionary<string, Queue<CharacterController>> _))
            {
                controller = charactersControllers[avatarId][locationCharacterId].Dequeue();
                Transform transform = controller.transform;
                locationCharacter.SetPosition(transform.position, true, false, true);
                locationCharacter.SetRotation(transform.rotation.eulerAngles, true);
                controller.Init(_manager, _battleController, locationCharacter);
                controller.SetStartPosition(true);
            }
            else
            {
                SimpleCancellationToken token = new SimpleCancellationToken();
                _bunkerSpawningCharacters[locationCharacter] = token;
                IEither<Unit, CharacterController> either = await GenerateAvatarViewAsync(locationCharacter, token, false);
                if (either.IsLeft)
                {
                    return Unit.unit;
                }

                _bunkerSpawningCharacters.Remove(locationCharacter);
                controller = either.AsRight;
                controller.SetStartPosition(true);
            }

            controller.OnDead += OnCharacterDead;
            GameManagerModelView modelView = new GameManagerModelView(_manager, _battleContext.ManagerModelView);
            modelView.Init(_manager);
            _battleContexts[locationCharacter] = new BattleContext(
                _manager.Player,
                null,
                _location,
                _manager.References,
                _manager.AnalyticsManager,
                _manager.Player.TsNow,
                modelView,
                _engine,
                _manager.SyncGameManager.UserNow,
                _manager.LocationsManager);

            InnerAddCharacter(locationCharacter, controller);
            _battleController.RegisterInSystems(locationCharacter);
            return Unit.unit;
        }

        // PORTED_RVA: 0x4a3870c
        private IAwaiter<IEither<Unit, CharacterController>> GenerateAvatarViewAsync(CharacterModel character, SimpleCancellationToken cancellationToken, bool isPlayer = false)
        {
            AvatarViewDescription avatarView = _manager.References.AvatarsView[character.AvatarDescription.Id];
            ICharacterControllerGenerator generator = _manager.References.CharacterControllerGenerators[avatarView.CharacterControllerGeneratorId];
            return generator.GenerateAsync(_battleController, avatarView, character, cancellationToken, isPlayer);
        }

        // PORTED_RVA: 0x4a38870
        private void OnCharacterDead(CharacterController characterController)
        {
            CharacterModel model = characterController.Model;
            if (model == _battleController.Character)
            {
                _battleController.OnPlayerDead(model);
            }
            else
            {
                _battleController.OnCharacterDead(model);
            }
        }

        // PORTED_RVA: 0x4a388ac
        private void InnerAddCharacter(CharacterModel model, CharacterController controller)
        {
            _spawningCharacters.Remove(model);
            _characters.Add(model, controller);
            ApplyAnimatorCulling(controller);
            CallCharactersAdded(controller);
        }

        // PORTED_RVA: 0x4a37aa8
        // PORTED_RVA: 0x4a396f4
        // PORTED_RVA: 0x4a39ae4
        private async void DelayedRemoveCharacterFromScene(CharacterModel item, bool temporary)
        {
            double delay = item.GetVar("despawn_delay");
            if (delay != 0.0)
            {
                await Task.Delay((int)delay * 1000).ContinueInMainThread();
            }

            RemoveAvatarView(item, temporary);
        }

        // PORTED_RVA: 0x4a38a6c
        // PORTED_RVA: 0x4a38c00
        private void RemoveAvatarView(CharacterModel character, bool temporary)
        {
            if (!_characters.Remove(character, out CharacterController controller))
            {
                return;
            }

            UnregisterCharacterFromSystems();
            controller.OnDead -= OnCharacterDead;
            controller.Dispose();
            CallCharactersRemoved(controller);
            UnityEngine.Object.Destroy(controller.CharacterContainer.gameObject);

            void UnregisterCharacterFromSystems()
            {
                if (CharactersCullingScheduler != null)
                {
                    CharactersCullingScheduler.TryUnregister(character, temporary);
                    return;
                }

                _battleController.UnregisterFromSystems(character);
                if (_battleContexts.Remove(character, out BattleContext battleContext))
                {
                    battleContext.ManagerModelView.Dispose();
                }
            }
        }

        // PORTED_RVA: 0x4a38974
        private void ApplyAnimatorCulling(CharacterController controller)
        {
            CharactersAnimatorCullingDescription culling = _location.Description.CharactersAnimatorCulling;
            if (culling == null || !culling.Enabled)
            {
                return;
            }

            if (controller.CharacterContainer == null || controller.CharacterContainer.AnimatorController == null)
            {
                return;
            }

            controller.CharacterContainer.AnimatorController.EnableOutOfCameraCulling(culling.BoundsPadding);
        }

        // PORTED_RVA: 0x4a38a50
        private void CallCharactersAdded(CharacterController controller)
        {
            CharacterAdded?.Invoke(controller);
        }

        // PORTED_RVA: 0x4a38cbc
        private void CallCharactersRemoved(CharacterController controller)
        {
            CharacterRemoved?.Invoke(controller);
        }

        // PORTED_RVA: 0x4a38cd8
        public void Dispose()
        {
            _disposed = true;
            if (_updateRoutine != null)
            {
                _manager.StopCoroutine(_updateRoutine);
            }

            _playerCancellationToken.Cancel();

            foreach ((CharacterModel, bool, SimpleCancellationToken) entry in _spawningCharacters.Values)
            {
                entry.Item3.Cancel();
            }

            _spawningCharacters.Clear();

            foreach ((CharacterModel, bool, SimpleCancellationToken) entry in _charactersQueue.Values)
            {
                entry.Item3.Cancel();
            }

            _charactersQueue.Clear();

            if (_spawnFrameRoutine != null)
            {
                _manager.StopCoroutine(_spawnFrameRoutine);
                _spawnFrameRoutine = null;
            }

            while (_spawnFrameQueue.Count > 0)
            {
                (Awaiter<bool> awaiter, SimpleCancellationToken _) = _spawnFrameQueue.Dequeue();
                awaiter.Complete(false);
            }

            foreach (SimpleCancellationToken token in _bunkerSpawningCharacters.Values)
            {
                token.Cancel();
            }

            _bunkerSpawningCharacters.Clear();

            foreach (CharacterController controller in _characters.Values)
            {
                controller.OnDead -= OnCharacterDead;
                controller.Dispose();
            }

            _characters.Clear();
            CharactersCullingScheduler?.Dispose();
            _locationCharacters.Created -= OnCharacterModelAdded;
            _locationCharacters.Removed -= OnCharacterRemove;
        }

        // PORTED_RVA: 0x4a393c4
        public LocationCharactersController()
        {
        }
    }
}
