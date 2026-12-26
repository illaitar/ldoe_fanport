// PORTED_CLASS: Assets.Core.Game.Battle.Location.DogEnclosure.DogsEnclosureViewController
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Game.Battle.Pets;
using Assets.Core.Helpers;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.DogEnclosure
{
    public class DogsEnclosureViewController : BaseCoreController
    {
        private GameManager _manager;
        private DogsEnclosureViewContainer _container;
        private Coroutine _coroutine;
        private readonly List<DogEnclosureViewController> _dogsControllers = new List<DogEnclosureViewController>();
        private readonly List<DogEnclosureViewController> _puppiesControllers = new List<DogEnclosureViewController>();

        // PORTED_RVA: 0x4b732f4
        public DogsEnclosureViewController(GameManager manager, DogsEnclosureViewContainer container)
        {
            _manager = manager;
            _container = container;
        }

        // PORTED_RVA: 0x4b73660
        protected override void OnActivate()
        {
            _coroutine = _container.StartCoroutine(FixedUpdateCoroutine());
        }

        // PORTED_RVA: 0x4b733d0
        public void DrawDogs(DogEnclosureViewRecord[] dogsRecords, DogEnclosureViewRecord[] puppiesRecords)
        {
            CreateDogs(_manager, dogsRecords, puppiesRecords);
        }

        // PORTED_RVA: 0x4b73710
        private void CreateDogs(GameManager manager, DogEnclosureViewRecord[] dogsRecords, DogEnclosureViewRecord[] puppiesRecords)
        {
            if (IsDogsChanged(dogsRecords))
            {
                DestroyAdultDogs();
                CreateAdultDogs(manager, dogsRecords);
            }

            if (IsPuppiesChanged(puppiesRecords))
            {
                DestroyPuppies();
                CreatePuppies(manager, puppiesRecords);
            }
        }

        // PORTED_RVA: 0x4b73794
        private bool IsDogsChanged(DogEnclosureViewRecord[] dogsRecords)
        {
            if (_dogsControllers.Count != dogsRecords.Length)
            {
                return true;
            }

            for (int i = 0; i < dogsRecords.Length; i++)
            {
                DogGenerationData current = _dogsControllers[i].CurrentGenerationData;
                DogGenerationData next = DogViewHelper.GetGenerationData(_manager.Player.Context, dogsRecords[i].PetStack);
                if (!current.Equals(next))
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x4b73d10
        private bool IsPuppiesChanged(DogEnclosureViewRecord[] puppiesRecords)
        {
            if (_puppiesControllers.Count != puppiesRecords.Length)
            {
                return true;
            }

            for (int i = 0; i < puppiesRecords.Length; i++)
            {
                DogGenerationData current = _puppiesControllers[i].CurrentGenerationData;
                DogGenerationData next = DogViewHelper.GetPuppyGenerationData(_manager.Player.Context, puppiesRecords[i].PetStack);
                if (!current.Equals(next))
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x4b73a50
        private void CreateAdultDogs(GameManager manager, DogEnclosureViewRecord[] dogsRecords)
        {
            Transform[] spawnPoints = _container.DogsSpawnPoints.OrderBy(x => Random.Range(0, int.MaxValue)).ToArray();
            int spawnIndex = 0;
            for (int i = 0; i < dogsRecords.Length; i++)
            {
                DogEnclosureViewRecord record = dogsRecords[i];
                if (TryGetPrefab(_container.DogPrefabs, record, out GameObject prefab))
                {
                    Transform spawnPoint = spawnIndex > spawnPoints.Length ? _container.DogsSpawnPointDefault : spawnPoints[spawnIndex];
                    DogEnclosureViewContainer container = InstantiateDog(prefab);
                    AdultDogEnclosureViewController controller = new AdultDogEnclosureViewController(manager, container, record, spawnPoint, _container.InstancesContainer);
                    controller.Activate();
                    _dogsControllers.Add(controller);
                    spawnIndex++;
                }
            }
        }

        // PORTED_RVA: 0x4b73fcc
        private void CreatePuppies(GameManager manager, DogEnclosureViewRecord[] puppiesRecords)
        {
            Transform[] spawnPoints = _container.PuppiesSpawnPoints.OrderBy(x => Random.Range(0, int.MaxValue)).ToArray();
            int spawnIndex = 0;
            for (int i = 0; i < puppiesRecords.Length; i++)
            {
                DogEnclosureViewRecord record = puppiesRecords[i];
                if (TryGetPrefab(_container.PuppyPrefabs, record, out GameObject prefab))
                {
                    Transform spawnPoint = spawnIndex > spawnPoints.Length ? _container.PuppiesSpawnPointDefault : spawnPoints[spawnIndex];
                    DogEnclosureViewContainer container = InstantiateDog(prefab);
                    PuppyEnclosureViewController controller = new PuppyEnclosureViewController(manager, container, record, spawnPoint, _container.InstancesContainer, _container.PuppiesPlayPoints);
                    controller.Activate();
                    _puppiesControllers.Add(controller);
                    spawnIndex++;
                }
            }
        }

        // PORTED_RVA: 0x4b7429c
        private bool TryGetPrefab(List<CategorizedPetPrefab> petPrefabs, DogEnclosureViewRecord dogRecord, out GameObject prefab)
        {
            foreach (CategorizedPetPrefab petPrefab in petPrefabs)
            {
                if (petPrefab.Breed == dogRecord.PetStack.PetDescription.Breed)
                {
                    prefab = petPrefab.PetPrefab;
                    return true;
                }
            }

            prefab = null;
            return false;
        }

        // PORTED_RVA: 0x4b744e4
        private DogEnclosureViewContainer InstantiateDog(GameObject prefab)
        {
            return Object.Instantiate(prefab).GetComponent<DogEnclosureViewContainer>();
        }

        // PORTED_RVA: 0x4b7461c
        public void FeedPuppies()
        {
            Transform[] foodPoints = _container.PuppiesFoodPoints.OrderBy(x => Random.Range(0, int.MaxValue)).ToArray();
            int index = 0;
            foreach (DogEnclosureViewController puppy in _puppiesControllers)
            {
                if (index > foodPoints.Length)
                {
                    break;
                }

                Transform point = foodPoints[index];
                puppy.Feed(point.position, point.rotation);
                index++;
            }
        }

        // PORTED_RVA: 0x4b736a4
        private IEnumerator FixedUpdateCoroutine()
        {
            while (true)
            {
                yield return new WaitForFixedUpdate();
                foreach (DogEnclosureViewController dog in _dogsControllers)
                {
                    dog.UpdateActions();
                }

                foreach (DogEnclosureViewController puppy in _puppiesControllers)
                {
                    puppy.UpdateActions();
                }
            }
        }

        // PORTED_RVA: 0x4b738e0
        private void DestroyAdultDogs()
        {
            foreach (DogEnclosureViewController dog in _dogsControllers)
            {
                dog.Deactivate();
            }

            _dogsControllers.Clear();
        }

        // PORTED_RVA: 0x4b73e5c
        private void DestroyPuppies()
        {
            foreach (DogEnclosureViewController puppy in _puppiesControllers)
            {
                puppy.Deactivate();
            }

            _puppiesControllers.Clear();
        }

        // PORTED_RVA: 0x4b74914
        protected override void OnDeactivate()
        {
            DestroyAdultDogs();
            DestroyPuppies();
            if (_coroutine != null)
            {
                _container.StopCoroutine(_coroutine);
            }

            _coroutine = null;
        }
    }
}
