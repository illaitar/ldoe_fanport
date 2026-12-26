// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.RandomViewLocationResourceController
using Assets.Core.Any.Addressable;
using Assets.Core.Manager;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Assets.Core.Game.Battle.Location.Generation
{
    public class RandomViewLocationResourceController : global::Assets.Core.Game.Battle.Location.Generation.LocationResourceController
    {
        private global::Assets.Core.Game.Battle.Location.Generation.RandomViewLocationResourceContainer _container;

        // PORTED_RVA: 0x4adad9c
        public override void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerChunk chunk, global::Assets.Core.Models.ResourceObjects.ResourceObjectModel resourceModel)
        {
            _container = (RandomViewLocationResourceContainer)Container;
            if (_container.ViewMeshes != null)
            {
                BundleLoader loader = manager.LoadManager.GetLoader(LoaderType.Other);
                AssetReference assetReference = _container.ViewMeshes[UnityEngine.Random.Range(0, _container.ViewMeshes.Count)];
                Mesh sharedMesh = loader.Get<Mesh>((string)assetReference.RuntimeKey);
                _container.ResourceMeshFilter.sharedMesh = sharedMesh;
            }
            base.Init(manager, battleController, chunk, resourceModel);
        }

        // PORTED_RVA: 0x4adaf90
        public override void Dispose()
        {
            base.Dispose();
            _container = null;
        }

        // PORTED_RVA: 0x4adafb0
        public RandomViewLocationResourceController()
        {
        }
    }
}
