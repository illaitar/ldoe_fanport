// PORTED_CLASS: Assets.Core.Game.Battle.Builder.CatHouseCatsSpawner
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class CatHouseCatsSpawner
    {
        private enum SlotState
        {
            None = 0,
            Queued = 1,
            WalkingToExit = 2,
            Leaving = 3,
            Free = 4,
        }

        private readonly global::Assets.Core.Game.Battle.Builder.MultiCatHouseStructureContainer _container;
        private readonly global::Assets.Core.Game.Battle.BattleController _battleController;
        private readonly global::Assets.Core.Manager.GameManager _manager;
        private readonly global::Assets.Core.Models.Users.LocationModel _location;
        private readonly global::Assets.Core.Models.Characters.CharacterModel[] _cats;
        private readonly global::System.Collections.Generic.List<global::Assets.Core.Models.Builder.Workbench.MultiCatHouseWorkbench> _workbenches;
        private readonly string _avatarId;
        private readonly string _behaviourAfterExit;
        private readonly global::Assets.Core.Game.Battle.Builder.CatHouseCatsSpawner.SlotState[] _slotStates;
        private global::UnityEngine.Coroutine _moveCurrentCatToExitCoroutine;
        private bool _onTickAttached;

        // PORTED_RVA: 0x4c21248
        private bool IsBuilderMode => _location != null && _location.Context.ModelView.BuilderModeModelView.IsBuilderMode;

        // PORTED_RVA: 0x4c20f90
        public bool HasLeftHouse(int slot)
        {
            return _slotStates[slot] == global::Assets.Core.Game.Battle.Builder.CatHouseCatsSpawner.SlotState.Free;
        }

        // PORTED_RVA: 0x4c1fe60
        public CatHouseCatsSpawner(global::Assets.Core.Game.Battle.Builder.MultiCatHouseStructureContainer container, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Models.Users.LocationModel location, global::Assets.Core.Models.Characters.CharacterModel[] cats, global::System.Collections.Generic.List<global::Assets.Core.Models.Builder.Workbench.MultiCatHouseWorkbench> workbenches, string avatarId, string behaviourAfterExit)
        {
            _container = container;
            _battleController = battleController;
            _manager = manager;
            _location = location;
            _cats = cats;
            _workbenches = workbenches;
            _avatarId = avatarId;
            _behaviourAfterExit = behaviourAfterExit;
            _slotStates = new global::Assets.Core.Game.Battle.Builder.CatHouseCatsSpawner.SlotState[_cats.Length];
        }

        // PORTED_RVA: 0x4c20fc8
        public global::Assets.Core.Models.Characters.CharacterModel SpawnCat(int slot, global::Assets.Core.Models.InventoryModels.InventoryStack.ICatInventoryStack stack, global::UnityEngine.Vector3 position, float rotation, string behaviour)
        {
            var cat = CreateCat(slot, stack, position, rotation, behaviour);
            _slotStates[slot] = global::Assets.Core.Game.Battle.Builder.CatHouseCatsSpawner.SlotState.Free;
            return cat;
        }

        // PORTED_RVA: 0x4c2128c
        private global::Assets.Core.Models.Characters.CharacterModel CreateCat(int slot, global::Assets.Core.Models.InventoryModels.InventoryStack.ICatInventoryStack stack, global::UnityEngine.Vector3 position, float rotation, string behaviour)
        {
            var cat = global::Assets.Core.Game.Battle.Cats.CatViewHelper.SpawnCat(_manager, _location, stack, _avatarId, position, rotation, behaviour);
            var characters = _location.Get<global::Assets.Core.Models.Characters.Characters>("characters");
            characters.TryGetIndex(cat, out string catId);
            _workbenches[slot].SetCatCharacterId(catId);
            return cat;
        }

        // PORTED_RVA: 0x4c20f5c
        public void QueueSpawn(int slot)
        {
            _slotStates[slot] = global::Assets.Core.Game.Battle.Builder.CatHouseCatsSpawner.SlotState.Queued;
            TryStartNext();
        }

        // PORTED_RVA: 0x4c20680
        public void Reset(int slot)
        {
            _slotStates[slot] = global::Assets.Core.Game.Battle.Builder.CatHouseCatsSpawner.SlotState.None;
        }

        // PORTED_RVA: 0x4c203d8
        public void ResetAll()
        {
            for (int i = 0; i < _slotStates.Length; i++)
            {
                _slotStates[i] = global::Assets.Core.Game.Battle.Builder.CatHouseCatsSpawner.SlotState.None;
            }
        }

        // PORTED_RVA: 0x4c213cc
        private void TryStartNext()
        {
            if (IsExitAreaBusy() || IsBuilderMode)
            {
                return;
            }

            for (int i = 0; i < _slotStates.Length; i++)
            {
                if (_slotStates[i] == global::Assets.Core.Game.Battle.Builder.CatHouseCatsSpawner.SlotState.Queued && _cats[i] == null)
                {
                    if (TrySpawnSlot(i))
                    {
                        return;
                    }
                }
            }
        }

        // PORTED_RVA: 0x4c2146c
        private bool IsExitAreaBusy()
        {
            for (int i = 0; i < _slotStates.Length; i++)
            {
                var state = _slotStates[i];
                if (state == global::Assets.Core.Game.Battle.Builder.CatHouseCatsSpawner.SlotState.WalkingToExit || state == global::Assets.Core.Game.Battle.Builder.CatHouseCatsSpawner.SlotState.Leaving)
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x4c217ac
        private int FindCurrentSpawn()
        {
            for (int i = 0; i < _slotStates.Length; i++)
            {
                if (_slotStates[i] == global::Assets.Core.Game.Battle.Builder.CatHouseCatsSpawner.SlotState.WalkingToExit)
                {
                    return i;
                }
            }

            return -1;
        }

        // PORTED_RVA: 0x4c214d4
        private bool TrySpawnSlot(int slot)
        {
            if (!_workbenches[slot].TryGetCatStack(out var stack))
            {
                _slotStates[slot] = global::Assets.Core.Game.Battle.Builder.CatHouseCatsSpawner.SlotState.None;
                return false;
            }

            var spawnPoint = _container.SpawnPoint;
            var cat = CreateCat(slot, stack, spawnPoint.position, spawnPoint.rotation.eulerAngles.y, string.Empty);
            _cats[slot] = cat;
            cat.States["busy"].Deactivate(cat);
            _slotStates[slot] = global::Assets.Core.Game.Battle.Builder.CatHouseCatsSpawner.SlotState.WalkingToExit;
            StartMoveCoroutine();
            return true;
        }

        // PORTED_RVA: 0x4c21804
        private void StartMoveCoroutine()
        {
            if (_moveCurrentCatToExitCoroutine != null)
            {
                return;
            }

            _moveCurrentCatToExitCoroutine = _container.StartCoroutine(MoveCurrentCatToExitRoutine());
        }

        // PORTED_RVA: 0x4c218c8
        private void OnSecondsTick()
        {
            CheckExitAreaCleared();
        }

        // PORTED_RVA: 0x4c218cc
        private void CheckExitAreaCleared()
        {
            if (_container == null || _container.ExitPoint == null)
            {
                return;
            }

            float releaseDistance = global::UnityEngine.Mathf.Max(_container.CatReleaseDistance, 0.01f);
            float sqrReleaseDistance = releaseDistance * releaseDistance;
            global::UnityEngine.Vector3 exitPosition = _container.ExitPoint.position;
            bool anyLeaving = false;

            for (int i = 0; i < _slotStates.Length; i++)
            {
                if (_slotStates[i] != global::Assets.Core.Game.Battle.Builder.CatHouseCatsSpawner.SlotState.Leaving)
                {
                    continue;
                }

                var cat = _cats[i];
                if (cat == null)
                {
                    continue;
                }

                if ((cat.Position - exitPosition).sqrMagnitude >= sqrReleaseDistance)
                {
                    _slotStates[i] = global::Assets.Core.Game.Battle.Builder.CatHouseCatsSpawner.SlotState.Free;
                    TryStartNext();
                }
                else
                {
                    anyLeaving = true;
                }
            }

            if (!anyLeaving)
            {
                DetachOnTick();
            }
        }

        // PORTED_RVA: 0x4c2185c
        private global::System.Collections.IEnumerator MoveCurrentCatToExitRoutine()
        {
            while (true)
            {
                int slot = FindCurrentSpawn();
                if (slot < 0)
                {
                    break;
                }

                float deltaTime = global::UnityEngine.Time.deltaTime;
                if (deltaTime > 0f)
                {
                    MoveCurrentCatToExit(slot, deltaTime);
                }

                yield return null;
            }

            _moveCurrentCatToExitCoroutine = null;
        }

        // PORTED_RVA: 0x4c21b80
        private void MoveCurrentCatToExit(int slot, float deltaTime)
        {
            var cat = _cats[slot];
            global::UnityEngine.Vector3 target = _container.ExitPoint.position;
            RotateCatTowardExit(cat, target);
            if (StepCatTowardExit(cat, target, deltaTime))
            {
                OnReachedExit(slot, cat);
            }
        }

        // PORTED_RVA: 0x4c21c40
        private static void RotateCatTowardExit(global::Assets.Core.Models.Characters.CharacterModel cat, global::UnityEngine.Vector3 target)
        {
            global::UnityEngine.Vector3 currentPosition = cat.Position;
            global::UnityEngine.Vector3 direction = new global::UnityEngine.Vector3(target.x - currentPosition.x, 0f, target.z - currentPosition.z);
            if (direction.sqrMagnitude > 0.0001f)
            {
                float yAngle = global::UnityEngine.Quaternion.LookRotation(direction).eulerAngles.y;
                cat.SetRotation(new global::UnityEngine.Vector3(0f, yAngle, 0f), true);
            }
        }

        // PORTED_RVA: 0x4c21df4
        private bool StepCatTowardExit(global::Assets.Core.Models.Characters.CharacterModel cat, global::UnityEngine.Vector3 target, float deltaTime)
        {
            cat.SetDpadSpeed(1f);
            TryUpdateCatViewSpeed(cat);
            float speed = global::UnityEngine.Mathf.Max(cat.GetSpeed(), 0.01f);
            global::UnityEngine.Vector3 nextPosition = global::UnityEngine.Vector3.MoveTowards(cat.Position, target, speed * deltaTime);
            cat.SetPosition(nextPosition, true, false, true);
            return global::UnityEngine.Vector3.Distance(nextPosition, target) <= 0.05f;
        }

        // PORTED_RVA: 0x4c2201c
        private void OnReachedExit(int slot, global::Assets.Core.Models.Characters.CharacterModel cat)
        {
            cat.ClearDpadSpeed();
            TryUpdateCatViewSpeed(cat);
            if (!string.IsNullOrEmpty(_behaviourAfterExit))
            {
                cat.SetBehaviour(_behaviourAfterExit);
            }

            _slotStates[slot] = global::Assets.Core.Game.Battle.Builder.CatHouseCatsSpawner.SlotState.Leaving;
            AttachOnTick();
        }

        // PORTED_RVA: 0x4c221c4
        private void AttachOnTick()
        {
            if (_onTickAttached)
            {
                return;
            }

            _location.Context.ModelView.SecondsRate.OnTick += OnSecondsTick;
            _onTickAttached = true;
        }

        // PORTED_RVA: 0x4c21aa8
        private void DetachOnTick()
        {
            if (!_onTickAttached)
            {
                return;
            }

            _location.Context.ModelView.SecondsRate.OnTick -= OnSecondsTick;
            _onTickAttached = false;
        }

        // PORTED_RVA: 0x4c220a4
        private void TryUpdateCatViewSpeed(global::Assets.Core.Models.Characters.CharacterModel cat)
        {
            if (_battleController == null)
            {
                return;
            }

            if (_battleController.Characters.TryGetValue(cat, out var characterController))
            {
                characterController.UpdateSpeed();
            }
        }

        // PORTED_RVA: 0x4c211e4
        public void Dispose()
        {
            if (_moveCurrentCatToExitCoroutine != null)
            {
                _container.StopCoroutine(_moveCurrentCatToExitCoroutine);
                _moveCurrentCatToExitCoroutine = null;
            }

            DetachOnTick();
        }
    }
}
