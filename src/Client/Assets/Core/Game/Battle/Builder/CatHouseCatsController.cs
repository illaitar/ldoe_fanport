// PORTED_CLASS: Assets.Core.Game.Battle.Builder.CatHouseCatsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class CatHouseCatsController : global::Assets.Core.Any.BaseCoreController
    {
        public enum CatStates
        {
            Default = 0,
            Eating = 1,
            Workbench = 2,
        }

        private readonly global::Assets.Core.Manager.GameManager _manager;
        private readonly global::Assets.Core.Models.Users.LocationModel _location;
        private readonly global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Builder.CatHouseTransformSet> _slots;
        private readonly global::System.Collections.Generic.List<global::Assets.Core.Models.Builder.Workbench.MultiCatHouseWorkbench> _workbenches;
        private const string _avatarId = "cat_home_avatar";
        private const string _homeBehaviour = "cat_home_behaviour";
        private const string _workbenchBehaviour = "cat_workbench_behaviour";
        private readonly global::Assets.Core.Models.Characters.CharacterModel[] _cats;
        private readonly global::Assets.Core.Game.Battle.Builder.CatHouseCatsController.CatStates[] _states;
        private readonly global::Assets.Core.Models.InventoryModels.IInventories _catsAtHomeInventory;
        private readonly global::Assets.Core.Game.Battle.Builder.CatHouseCatsSpawner _spawner;

        // PORTED_RVA: 0x4c1fc4c
        public CatHouseCatsController(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Models.Users.LocationModel location, global::Assets.Core.Game.Battle.Builder.MultiCatHouseStructureContainer container, global::System.Collections.Generic.List<global::Assets.Core.Models.Builder.Workbench.MultiCatHouseWorkbench> workbenches)
        {
            _manager = manager;
            _location = location;
            _slots = container.CatSlots;
            _workbenches = workbenches;
            _cats = new global::Assets.Core.Models.Characters.CharacterModel[_workbenches.Count];
            _states = new global::Assets.Core.Game.Battle.Builder.CatHouseCatsController.CatStates[_workbenches.Count];
            _catsAtHomeInventory = _manager.Player.PlayerInventories.Get("cats_at_home");
            _spawner = new global::Assets.Core.Game.Battle.Builder.CatHouseCatsSpawner(
                container,
                battleController,
                _manager,
                _location,
                _cats,
                _workbenches,
                _avatarId,
                _homeBehaviour);
        }

        // PORTED_RVA: 0x4c1ff8c
        protected override void OnActivate()
        {
            Attach();
        }

        // PORTED_RVA: 0x4c1ff90
        private void Attach()
        {
            _location.Context.ModelView.BuilderModeModelView.OnOpenBuilderMode += DisableAllCats;
            _location.Context.ModelView.BuilderModeModelView.OnCloseBuilderMode += EnableAllCats;
            _catsAtHomeInventory.StackRemoved += OnCatStackRemoved;
        }

        // PORTED_RVA: 0x4c20158
        private void EnableAllCats()
        {
            for (int i = 0; i < _cats.Length; i++)
            {
                RespawnCatByState(i, _states[i]);
            }
        }

        // PORTED_RVA: 0x4c202ac
        private void DisableAllCats()
        {
            for (int i = 0; i < _cats.Length; i++)
            {
                if (_cats[i] != null)
                {
                    ClearCatByIndex(i);
                }
            }

            _spawner.ResetAll();
        }

        // PORTED_RVA: 0x4c20420
        public void ClearAllCatsOnStart()
        {
            var characters = _location.Get<global::Assets.Core.Models.Characters.Characters>("characters");
            for (int i = 0; i < _workbenches.Count; i++)
            {
                if (_workbenches[i].CatCharacterId != string.Empty)
                {
                    var cat = characters.GetItem(_workbenches[i].CatCharacterId);
                    if (cat != null)
                    {
                        characters.TryRemoveAvatar(cat);
                    }
                }

                _cats[i] = null;
            }

            _spawner.ResetAll();
        }

        // PORTED_RVA: 0x4c20318
        private void ClearCatByIndex(int workbenchIndex)
        {
            var characters = _location.Get<global::Assets.Core.Models.Characters.Characters>("characters");
            characters.TryRemoveAvatar(_cats[workbenchIndex]);
            _cats[workbenchIndex] = null;
        }

        // PORTED_RVA: 0x4c205ac
        private void TryClearStaleCat(int workbenchIndex)
        {
            if (_cats[workbenchIndex] != null)
            {
                ClearCatByIndex(workbenchIndex);
            }

            _spawner.Reset(workbenchIndex);
            var workbench = _workbenches[workbenchIndex];
            if (workbench.CatIndex < 0)
            {
                return;
            }

            workbench.SetCatIndex(-1);
        }

        // PORTED_RVA: 0x4c206b0
        private void OnCatStackRemoved(global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell, global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack)
        {
            for (int i = 0; i < _workbenches.Count; i++)
            {
                if (_workbenches[i].CatIndex == cell.CellIndex)
                {
                    TryClearStaleCat(i);
                }
            }
        }

        // PORTED_RVA: 0x4c201c4
        public void RespawnCatByState(int workbenchIndex, global::Assets.Core.Game.Battle.Builder.CatHouseCatsController.CatStates state)
        {
            if (_location.Context.ModelView.BuilderModeModelView.IsBuilderMode)
            {
                return;
            }

            if (!_workbenches[workbenchIndex].TryGetCatStack(out var stack))
            {
                TryClearStaleCat(workbenchIndex);
                return;
            }

            switch (state)
            {
                case global::Assets.Core.Game.Battle.Builder.CatHouseCatsController.CatStates.Workbench:
                    RespawnCatOnWorkbench(workbenchIndex, stack);
                    break;
                case global::Assets.Core.Game.Battle.Builder.CatHouseCatsController.CatStates.Eating:
                    RespawnCatEating(workbenchIndex, stack);
                    break;
                default:
                    RespawnCatDefault(workbenchIndex, stack);
                    break;
            }
        }

        // PORTED_RVA: 0x4c20e98
        private void RespawnCatDefault(int workbenchIndex, global::Assets.Core.Models.InventoryModels.InventoryStack.ICatInventoryStack stack)
        {
            if (_cats[workbenchIndex] == null)
            {
                _states[workbenchIndex] = global::Assets.Core.Game.Battle.Builder.CatHouseCatsController.CatStates.Default;
            }
            else
            {
                if (_states[workbenchIndex] < global::Assets.Core.Game.Battle.Builder.CatHouseCatsController.CatStates.Workbench)
                {
                    _states[workbenchIndex] = global::Assets.Core.Game.Battle.Builder.CatHouseCatsController.CatStates.Default;
                    return;
                }

                _states[workbenchIndex] = global::Assets.Core.Game.Battle.Builder.CatHouseCatsController.CatStates.Default;
                ClearCatByIndex(workbenchIndex);
            }

            _spawner.QueueSpawn(workbenchIndex);
        }

        // PORTED_RVA: 0x4c207d4
        private void RespawnCatEating(int workbenchIndex, global::Assets.Core.Models.InventoryModels.InventoryStack.ICatInventoryStack stack)
        {
            if (_cats[workbenchIndex] != null && _states[workbenchIndex] == global::Assets.Core.Game.Battle.Builder.CatHouseCatsController.CatStates.Eating)
            {
                return;
            }

            if (!_spawner.HasLeftHouse(workbenchIndex))
            {
                if (_cats[workbenchIndex] != null)
                {
                    return;
                }

                _spawner.QueueSpawn(workbenchIndex);
                return;
            }

            _states[workbenchIndex] = global::Assets.Core.Game.Battle.Builder.CatHouseCatsController.CatStates.Eating;
            if (_cats[workbenchIndex] != null)
            {
                ClearCatByIndex(workbenchIndex);
            }

            var transform = _slots[workbenchIndex].EatingTranform;
            var cat = _spawner.SpawnCat(workbenchIndex, stack, transform.position, transform.rotation.eulerAngles.y, _homeBehaviour);
            _cats[workbenchIndex] = cat;
            cat.States["busy"].Activate(cat);
        }

        // PORTED_RVA: 0x4c20b6c
        private void RespawnCatOnWorkbench(int workbenchIndex, global::Assets.Core.Models.InventoryModels.InventoryStack.ICatInventoryStack stack)
        {
            if (_cats[workbenchIndex] == null)
            {
                _states[workbenchIndex] = global::Assets.Core.Game.Battle.Builder.CatHouseCatsController.CatStates.Workbench;
            }
            else
            {
                if (_states[workbenchIndex] == global::Assets.Core.Game.Battle.Builder.CatHouseCatsController.CatStates.Workbench)
                {
                    return;
                }

                _states[workbenchIndex] = global::Assets.Core.Game.Battle.Builder.CatHouseCatsController.CatStates.Workbench;
                ClearCatByIndex(workbenchIndex);
            }

            var transform = _slots[workbenchIndex].LyingTransform;
            var cat = _spawner.SpawnCat(workbenchIndex, stack, transform.position, transform.rotation.eulerAngles.y, _workbenchBehaviour);
            _cats[workbenchIndex] = cat;
            cat.States["busy"].Deactivate(cat);
        }

        // PORTED_RVA: 0x4c21010
        private void Detach()
        {
            _location.Context.ModelView.BuilderModeModelView.OnOpenBuilderMode -= DisableAllCats;
            _location.Context.ModelView.BuilderModeModelView.OnCloseBuilderMode -= EnableAllCats;
            if (_catsAtHomeInventory != null)
            {
                _catsAtHomeInventory.StackRemoved -= OnCatStackRemoved;
            }

            _spawner.Dispose();
        }

        // PORTED_RVA: 0x4c21230
        protected override void OnDeactivate()
        {
            Detach();
            DisableAllCats();
        }
    }
}
