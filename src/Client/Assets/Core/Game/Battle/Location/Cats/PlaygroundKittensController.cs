// PORTED_CLASS: Assets.Core.Game.Battle.Location.Cats.PlaygroundKittensController
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Manager;
using Assets.Core.Models.Cats;
using Assets.Core.Models.InventoryModels.InventoryStack;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Cats
{
    public class PlaygroundKittensController : ControllerBase, IStructureSubController
    {
        public PlaygroundKittensContainer Container;
        private GameManager _manager;
        private CatsModel _catsModel;
        private KittenMovementState _sharedState;
        private List<KittenPlaygroundViewController> _kittens = new List<KittenPlaygroundViewController>();

        // PORTED_RVA: 0x4b81270
        public void Init(GameManager manager)
        {
            _manager = manager;
            _catsModel = _manager.Player.CatsModel;
            CallInited();
        }

        // PORTED_RVA: 0x4b812c8
        public void OnPositionSet()
        {
            Detach();
            SpawnKittens();
            Attach();
        }

        // PORTED_RVA: 0x4b81ca4
        public void OnRotated()
        {
            SpawnKittens();
        }

        // PORTED_RVA: 0x4b81b34
        private void Attach()
        {
            _catsModel.KittenFed += OnKittenFed;
            _catsModel.CatAdded += OnCatChanged;
            _catsModel.CatRemoved += OnCatRemoved;
            _catsModel.CatGrownUp += OnCatChanged;
        }

        // PORTED_RVA: 0x4b812e8
        private void Detach()
        {
            _catsModel.KittenFed -= OnKittenFed;
            _catsModel.CatAdded -= OnCatChanged;
            _catsModel.CatRemoved -= OnCatRemoved;
            _catsModel.CatGrownUp -= OnCatChanged;
        }

        // PORTED_RVA: 0x4b81458
        private void SpawnKittens()
        {
            DespawnKittens();
            _sharedState = new KittenMovementState(Container.MovePoints.Count);
            int index = 0;
            foreach (KittenInventoryStack stack in _manager.Player.CatsModel.GetCats().Select(catInfo => catInfo.Item2).OfType<KittenInventoryStack>().Take(3))
            {
                if (index >= Container.MovePoints.Count)
                {
                    break;
                }

                KittenPlaygroundViewContainer container = Object.Instantiate(Container.KittenPrefab, Container.KittensParent).GetComponent<KittenPlaygroundViewContainer>();
                KittenPlaygroundSetup setup = new KittenPlaygroundSetup
                {
                    Container = container,
                    FeedPoint = Container.FeedPoints[index],
                    KittenStack = stack,
                    MovePoints = Container.MovePoints,
                    MoveSpeed = Container.MoveSpeed,
                    RotationSpeed = Container.RotationSpeed,
                    SharedState = _sharedState,
                };
                KittenPlaygroundViewController controller = new KittenPlaygroundViewController(_manager, setup);
                controller.Activate();
                _kittens.Add(controller);
                index++;
            }
        }

        // PORTED_RVA: 0x4b81e7c
        private void OnKittenFed(CatInventoryStackBase stack)
        {
            foreach (KittenPlaygroundViewController kitten in _kittens)
            {
                kitten.ForceFeed();
            }
        }

        // PORTED_RVA: 0x4b81fc0
        private void OnCatChanged((int, CatInventoryStackBase) catInfo)
        {
            if (HasKittensChanged())
            {
                SpawnKittens();
            }
        }

        // PORTED_RVA: 0x4b82250
        private void OnCatRemoved(CatInventoryStackBase stack)
        {
            if (HasKittensChanged())
            {
                SpawnKittens();
            }
        }

        // PORTED_RVA: 0x4b81fe4
        private bool HasKittensChanged()
        {
            List<KittenInventoryStack> current = _manager.Player.CatsModel.GetCats().Select(catInfo => catInfo.Item2).OfType<KittenInventoryStack>().Take(3).ToList();
            if (current.Count != _kittens.Count)
            {
                return true;
            }

            for (int i = 0; i < current.Count; i++)
            {
                if (current[i] != _kittens[i].Setup.KittenStack)
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x4b81ca8
        private void DespawnKittens()
        {
            foreach (KittenPlaygroundViewController kitten in _kittens)
            {
                kitten.Deactivate();
                Object.Destroy(kitten.Setup.Container.GameObject);
            }

            _kittens.Clear();
        }

        // PORTED_RVA: 0x4b82274
        public void ForceMoveOne()
        {
            if (_kittens.Count <= 0)
            {
                return;
            }

            _kittens[Random.Range(0, _kittens.Count)].ForceMove();
        }

        // PORTED_RVA: 0x4b8230c
        public void Respawn()
        {
            SpawnKittens();
        }

        // PORTED_RVA: 0x4b82310
        public override void Dispose()
        {
            if (_catsModel != null)
            {
                Detach();
            }

            DespawnKittens();
            CallDisposed();
        }

        // PORTED_RVA: 0x4b82340
        public PlaygroundKittensController()
        {
        }
    }
}
