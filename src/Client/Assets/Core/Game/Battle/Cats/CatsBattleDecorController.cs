// PORTED_CLASS: Assets.Core.Game.Battle.Cats.CatsBattleDecorController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Manager;
using Assets.Core.Models.Builder;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Building.Views;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver;
using Assets.Core.Models.Randoms;
using Common.ReactCore;
using Framework.Legacy.Core.Either;
using Models.Unit;
using UnityEngine;

namespace Assets.Core.Game.Battle.Cats
{
    public class CatsBattleDecorController : BaseCoreController, ICatsBattleDecor, IController
    {
        private readonly GameManager _gameManager;
        private readonly BattleController _battleController;
        private readonly IBuilderModel _currentBuilderModel;
        private readonly List<IRequirementObserver> _catReqirementObservers = new List<IRequirementObserver>();
        private readonly Dictionary<IFurnitureBuilding, List<CatView>> _catsInBuildings = new Dictionary<IFurnitureBuilding, List<CatView>>();
        private readonly Dictionary<IFurnitureBuilding, CatFurnitureSlots> _catsSlots = new Dictionary<IFurnitureBuilding, CatFurnitureSlots>();
        private readonly List<string> _catsAtLocation = new List<string>();
        private readonly IRandomModel _randomModel;
        private ITimer _timer;

        // PORTED_RVA: 0x4be8db8
        public CatsBattleDecorController(GameManager gameManager, BattleController battleController)
        {
            _gameManager = gameManager;
            _battleController = battleController;
            _currentBuilderModel = gameManager.LocationsManager.Current.BuilderModel;
            _randomModel = gameManager.Player.RandomModels[gameManager.References.FurnitureCatsDescription.RandomModelId];
        }

        // PORTED_RVA: 0x4be8ff0
        protected override void OnActivate()
        {
            RegisterSlots(_currentBuilderModel.Furnitures.Values.Where(FurnitureCanPlaceCat));
            PlaceCats(GetAvailableCats());
            RegisteObserversForUnavailableCats();
            Attach();
        }

        // PORTED_RVA: 0x4be9bb4
        private void RegisteObserversForUnavailableCats()
        {
            foreach (CatDescription cat in GetUnavailableCats())
            {
                IRequirementObserver observer = FactoryManager.Factory.Build<IRequirementObserver>(
                    cat.IsAvailable.Type,
                    new object[] { _gameManager.Player, cat.IsAvailable });
                _catReqirementObservers.Add(observer);
            }
        }

        // PORTED_RVA: 0x4be91b4
        private void RegisterSlots(IEnumerable<IFurnitureBuilding> catAllowedStructures)
        {
            FurnitureCatsDescription furnitureCats = _gameManager.References.FurnitureCatsDescription;
            foreach (IFurnitureBuilding building in catAllowedStructures)
            {
                StructureView structureView = _gameManager.References.FurnitureViews[building.Id];
                _catsSlots[building] = new CatFurnitureSlots(furnitureCats.DecorPlacements[structureView.CatPlacement], building);
            }
        }

        // PORTED_RVA: 0x4bea0c8
        private void Attach()
        {
            _timer = _gameManager.ModelView.Timers.BuildTimer(3.0, UpdateDecor, true);
            _currentBuilderModel.OnRemoveFurnitureBuilding += OnFurnitureRemoved;
            foreach (IRequirementObserver observer in _catReqirementObservers)
            {
                observer.Attach();
                observer.Completed += SpawnCatsAtLocation;
            }
        }

        // PORTED_RVA: 0x4bea5b4
        private void SpawnCatsAtLocation(IRequirementObserver observer)
        {
            PlaceCats(GetAvailableCats().Where(item => !_catsAtLocation.Contains(item.Id)));
        }

        // PORTED_RVA: 0x4be96f4
        private void PlaceCats(IEnumerable<CatDescription> availableCats)
        {
            foreach (CatDescription cat in availableCats)
            {
                IEither<Unit, CatFurnitureSlots> selected = SelectRandomCatSlot(cat);
                if (selected.IsRight)
                {
                    CatPlacementSlot slot = selected.AsRight.PlaceCat(cat, _randomModel);
                    _catsAtLocation.Add(PlaceCatView(cat, slot, selected.AsRight.Furniture));
                }
            }
        }

        // PORTED_RVA: 0x4beaaac
        private void AttachCatToBuilding(IFurnitureBuilding building, CatView cat)
        {
            if (_catsInBuildings.TryGetValue(building, out List<CatView> cats))
            {
                cats.Add(cat);
            }
            else
            {
                _catsInBuildings[building] = new List<CatView> { cat };
            }
        }

        // PORTED_RVA: 0x4bea7a0
        private string PlaceCatView(CatDescription catDescription, CatPlacementSlot slot, IFurnitureBuilding furnitureBuilding)
        {
            BuilderStructureControllerBase buildingController = _battleController.BuilderController.GetBuildingController(furnitureBuilding);
            CatPoolItemController prefab = _gameManager.LoadManager.GetLoader(LoaderType.Character)
                .Get<GameObject>(catDescription.Prefab)
                .GetComponent<CatPoolItemController>();
            CatPoolItemController instance = Object.Instantiate(prefab, buildingController.Container.RotatorController.gameObject.transform);
            Transform transform = instance.transform;
            transform.localEulerAngles = slot.Description.Rotation;
            transform.localPosition = slot.Description.PlacementPoint.Generate(
                _gameManager.Player,
                _gameManager.LocationsManager.Current,
                _gameManager.Player.Character,
                _gameManager.EntityContext.Arguments);
            CatAnimationsController animController = new CatAnimationsController(_gameManager, slot.Description, instance.CatAnimator);
            CatView catView = new CatView(catDescription, instance, animController);
            AttachCatToBuilding(furnitureBuilding, catView);
            return catDescription.Id;
        }

        // PORTED_RVA: 0x4bea668
        private IEither<Unit, CatFurnitureSlots> SelectRandomCatSlot(CatDescription cat)
        {
            return GetRandomWeightedSlot(_catsSlots.Values.Where(slots => slots.CheckPlaceCat(cat)).ToList());
        }

        // PORTED_RVA: 0x4beacfc
        private IEither<Unit, CatFurnitureSlots> GetRandomWeightedSlot(List<CatFurnitureSlots> catSlotsCollection)
        {
            if (catSlotsCollection.Count == 0)
            {
                return new Left<Unit, CatFurnitureSlots>(Unit.unit);
            }

            double totalWeight = catSlotsCollection.Sum(catFurnitureSlots => catFurnitureSlots.RollWeight.Generate(_gameManager.Player));
            double roll = totalWeight * _randomModel.GetValue01();
            double acc = 0.0;
            foreach (CatFurnitureSlots slot in catSlotsCollection)
            {
                acc += slot.RollWeight.Generate(_gameManager.Player);
                if (acc >= roll)
                {
                    return new Right<Unit, CatFurnitureSlots>(slot);
                }
            }

            return new Right<Unit, CatFurnitureSlots>(catSlotsCollection[catSlotsCollection.Count]);
        }

        // PORTED_RVA: 0x4be9610
        private IEnumerable<CatDescription> GetAvailableCats()
        {
            return _gameManager.References.FurnitureCatsDescription.Cats.Values.Where(CheckCatAvailableRequirement);
        }

        // PORTED_RVA: 0x4bea4d0
        private IEnumerable<CatDescription> GetUnavailableCats()
        {
            return _gameManager.References.FurnitureCatsDescription.Cats.Values.Where(cat => !CheckCatAvailableRequirement(cat));
        }

        // PORTED_RVA: 0x4beb110
        private bool CheckCatAvailableRequirement(CatDescription cat)
        {
            return cat.IsAvailable.Check(_gameManager.Player);
        }

        // PORTED_RVA: 0x4beb1d4
        private void OnFurnitureRemoved(IFurnitureBuilding building)
        {
            _catsSlots.Remove(building);
            RemoveCatsFromBuilding(building);
        }

        // PORTED_RVA: 0x4beb238
        private void RemoveCatsFromBuilding(IFurnitureBuilding building)
        {
            if (_catsInBuildings.TryGetValue(building, out List<CatView> cats) && cats.Count > 0)
            {
                foreach (CatView cat in cats)
                {
                    cat.Controller.Dispose();
                    Object.Destroy(cat.Controller);
                }
                cats.Clear();
            }
            _catsInBuildings.Remove(building);
        }

        // PORTED_RVA: 0x4beb480
        private void UpdateDecor(ITimer _)
        {
            foreach (List<CatView> cats in _catsInBuildings.Values)
            {
                foreach (CatView cat in cats)
                {
                    cat.Play();
                }
            }
        }

        // PORTED_RVA: 0x4beb700
        private bool FurnitureCanPlaceCat(IFurnitureBuilding building)
        {
            return _gameManager.References.FurnitureViews.TryGetValue(building.Id, out StructureView view) &&
                   !string.IsNullOrEmpty(view.CatPlacement);
        }

        // PORTED_RVA: 0x4beb81c
        private void Detach()
        {
            _timer.Stop();
            _currentBuilderModel.OnRemoveFurnitureBuilding -= OnFurnitureRemoved;
            foreach (IRequirementObserver observer in _catReqirementObservers)
            {
                observer.Completed -= SpawnCatsAtLocation;
                observer.Detach();
            }
        }

        // PORTED_RVA: 0x4bebbb8
        protected override void OnDeactivate()
        {
            Detach();
            foreach (List<CatView> cats in _catsInBuildings.Values)
            {
                foreach (CatView cat in cats)
                {
                    cat.Controller.Dispose();
                    Object.Destroy(cat.Controller);
                }
            }
            _catReqirementObservers.Clear();
            _catsAtLocation.Clear();
            _catsSlots.Clear();
            _catsInBuildings.Clear();
        }
    }
}
