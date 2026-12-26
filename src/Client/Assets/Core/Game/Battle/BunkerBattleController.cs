// PORTED_CLASS: Assets.Core.Game.Battle.BunkerBattleController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Game.Battle.Location;
using Assets.Core.Game.Battle.Location.Bunker;
using Assets.Core.Game.Battle.Location.Bunker.Traps;
using Assets.Core.Game.Battle.Location.ResearchDiscover;
using Assets.Core.Game.Battle.Location.Triggers;
using Assets.Core.GameCache;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Sync.PoolInitializer;
using Framework.Legacy.Core.Awaiter;
using Models.Extensions;
using Models.Unit;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Game.Battle
{
    public class BunkerBattleController : BattleController
    {
        public readonly Dictionary<ILocationObject, LocationTriggerController> Triggers = new Dictionary<ILocationObject, LocationTriggerController>();
        public readonly Dictionary<ILocationObject, LocationTriggerController> Doors = new Dictionary<ILocationObject, LocationTriggerController>();
        private readonly HashSet<LocationTriggerController> _triggerControllers = new HashSet<LocationTriggerController>();
        private readonly HashSet<LocationTriggerController> _doorsControllers = new HashSet<LocationTriggerController>();
        private readonly HashSet<TrapController> _trapsControllers = new HashSet<TrapController>();
        private readonly HashSet<BunkerLiftController> _liftControllers = new HashSet<BunkerLiftController>();
        private readonly HashSet<BunkerGeneratorTriggerController> _collectionControllers = new HashSet<BunkerGeneratorTriggerController>();
        private readonly HashSet<LightTriggerController> _lightControllers = new HashSet<LightTriggerController>();
        private readonly HashSet<ResearchDiscoverController> _researchControllers = new HashSet<ResearchDiscoverController>();
        private SyncObjectsCacheItem _syncPool;
        private BunkerSceneContainer _itemContainer;
        private BunkerSceneController _controller;

        // PORTED_RVA: 0x4a0b538
        public BunkerSceneController BunkerSceneController => _controller;

        // PORTED_RVA: 0x4a0b540
        protected override void OnInit(GameManager manager)
        {
            base.OnInit(manager);
            _controller = (BunkerSceneController)_childScenes["bunker_location"];
            _controller.Init(_manager, this);
            _itemContainer = _controller.Container;
        }

        // PORTED_RVA: 0x4a0b674
        // PORTED_RVA: 0x4a0b6e0
        // PORTED_RVA: 0x4a0d4b8
        // PORTED_RVA: 0x4a0d4bc
        // PORTED_RVA: 0x4a0d5c8
        // PORTED_RVA: 0x4a0d5d0
        // PORTED_RVA: 0x4a0d608
        protected override IEnumerator OnInit()
        {
            yield return base.OnInit();
            CreateDynamicPool();
            InitTriggers();
            InitDoors();
            InitTraps();
            InitLifts();
            InitCollections();
            InitLight();
            InitResearches();
            _controller.UpdateRoof();
            SunLightController.SetUiLight(false);
        }

        // PORTED_RVA: 0x4a0b708
        public override bool CanBuild()
        {
            return false;
        }

        // PORTED_RVA: 0x4a0b710
        private void InitResearches()
        {
            foreach (BunkerSceneObjectController item in _itemContainer.Researches)
            {
                if (item.Controller is ResearchDiscoverController controller)
                {
                    controller.Init(_manager, this);
                    _researchControllers.Add(controller);
                }
            }
        }

        // PORTED_RVA: 0x4a0b944
        private void InitLight()
        {
            foreach (BunkerSceneObjectController item in _itemContainer.Lights)
            {
                if (item.Controller is LightTriggerController controller)
                {
                    controller.Init(_manager, this, Location, item.Id);
                    _lightControllers.Add(controller);
                }
            }
        }

        // PORTED_RVA: 0x4a0bb8c
        private void InitTriggers()
        {
            foreach (BunkerSceneObjectController item in _itemContainer.Triggers)
            {
                if (item.Controller is LocationTriggerController controller)
                {
                    controller.Init(_manager, this, Location, item.Id, item.RequirementId, item.PlayerRequirementId, item.CoordsKey);
                    _triggerControllers.Add(controller);
                    Triggers.Add(controller.LocationObject, controller);
                }
            }
        }

        // PORTED_RVA: 0x4a0be30
        private void InitDoors()
        {
            foreach (BunkerSceneObjectController item in _itemContainer.Doors)
            {
                if (item.Controller is LocationTriggerController controller)
                {
                    controller.Init(_manager, this, Location, item.Id, item.RequirementId, item.PlayerRequirementId, item.CoordsKey);
                    _doorsControllers.Add(controller);
                    Doors.Add(controller.LocationObject, controller);
                }
            }
        }

        // PORTED_RVA: 0x4a0c0d4
        private void InitLifts()
        {
            foreach (BunkerSceneObjectController item in _itemContainer.Elevators)
            {
                if (item.Controller is BunkerLiftController controller)
                {
                    controller.Init(_manager, this);
                    _liftControllers.Add(controller);
                }
            }
        }

        // PORTED_RVA: 0x4a0c308
        private void InitCollections()
        {
            foreach (BunkerSceneObjectController item in _itemContainer.Collections)
            {
                if (item.Controller is BunkerGeneratorTriggerController controller)
                {
                    controller.Init(_manager, this, Location, item.Id, item.RequirementId, item.PlayerRequirementId, item.CoordsKey);
                    _collectionControllers.Add(controller);
                }
            }
        }

        // PORTED_RVA: 0x4a0c55c
        private void InitTraps()
        {
            foreach (BunkerSceneObjectController item in _itemContainer.Traps)
            {
                if (item.Controller is TrapController controller)
                {
                    controller.Init(_manager, this, Location, _manager.References.Traps[item.Id], item.RequirementId);
                    _trapsControllers.Add(controller);
                }
            }
        }

        // PORTED_RVA: 0x4a0c804
        // PORTED_RVA: 0x4a0c870
        // PORTED_RVA: 0x4a0d610
        // PORTED_RVA: 0x4a0d614
        // PORTED_RVA: 0x4a0dd04
        // PORTED_RVA: 0x4a0dd0c
        // PORTED_RVA: 0x4a0dd44
        protected override IEnumerator SpawnLocationCharacters()
        {
            Dictionary<string, Dictionary<string, Queue<CharacterController>>> charactersControllers = new Dictionary<string, Dictionary<string, Queue<CharacterController>>>();
            foreach (BunkerSceneObjectController item in _itemContainer.Characters)
            {
                if (!charactersControllers.TryGetValue(item.Id, out Dictionary<string, Queue<CharacterController>> byRequirement))
                {
                    byRequirement = new Dictionary<string, Queue<CharacterController>>();
                    charactersControllers.Add(item.Id, byRequirement);
                }

                if (!byRequirement.TryGetValue(item.RequirementId, out Queue<CharacterController> queue))
                {
                    queue = new Queue<CharacterController>();
                    byRequirement.Add(item.RequirementId, queue);
                }

                CharacterController controller = (CharacterController)item.Controller;
                controller.SetHardmode(item.Morph);
                queue.Enqueue(controller);
            }

            List<IAwaiter<Unit>> tasks = new List<IAwaiter<Unit>>();
            foreach (CharacterModel locationCharacter in Location.Characters)
            {
                tasks.Add(_locationCharactersController.PlaceBunkerCharacter(locationCharacter, charactersControllers));
            }

            yield return tasks.WhenAll().WaitByRoutine();
        }

        // PORTED_RVA: 0x4a0c898
        private void CreateDynamicPool()
        {
            _syncPool = new SyncObjectsCacheItem(ObjectPool.CachedTransform, _manager.ViewDescriptions.PoolViewDescriptions, _sceneName);
            new SyncSinglePoolInitializer(_syncPool, _manager.References.SyncSkinSchemeViewDescriptions).InitPool();
        }

        // PORTED_RVA: 0x4a0c998
        public void OpenDoor(int coords)
        {
            _controller.ChangeDoorStatus(coords, true);
        }

        // PORTED_RVA: 0x4a0c9b4
        public override void Dispose()
        {
            Triggers.Clear();
            Doors.Clear();

            foreach (LocationTriggerController controller in _triggerControllers)
            {
                controller.Dispose();
            }

            _triggerControllers.Clear();

            foreach (LocationTriggerController controller in _doorsControllers)
            {
                controller.Dispose();
            }

            _doorsControllers.Clear();

            foreach (TrapController controller in _trapsControllers)
            {
                controller.Dispose();
            }

            _trapsControllers.Clear();

            foreach (BunkerLiftController controller in _liftControllers)
            {
                controller.Dispose();
            }

            _liftControllers.Clear();

            foreach (BunkerGeneratorTriggerController controller in _collectionControllers)
            {
                controller.Dispose();
            }

            _collectionControllers.Clear();

            foreach (LightTriggerController controller in _lightControllers)
            {
                controller.Dispose();
            }

            _lightControllers.Clear();

            foreach (ResearchDiscoverController controller in _researchControllers)
            {
                controller.Dispose();
            }

            _researchControllers.Clear();

            base.Dispose();
        }

        // PORTED_RVA: 0x4a0d20c
        public BunkerBattleController()
        {
        }
    }
}
