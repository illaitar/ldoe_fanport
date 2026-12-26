// PORTED_CLASS: Assets.Core.Models.Builder.BuilderInitializers.FurnitureBuildingsInitializerDescription
using System.Collections.Generic;
using Assets.Core.Models.Builder.BuilderInitializers.Context;
using Extensions;
using Models.Model.PrimitiveBuilder.Descriptions;

namespace Assets.Core.Models.Builder.BuilderInitializers
{
    public class FurnitureBuildingsInitializerDescription : BuilderBuildingsInitializerDescription
    {
        private readonly (string, KeyValuePair<string, object>[])[] _prebuiltFurnitures;

        // PORTED_RVA: 0x5f2e0dc
        public FurnitureBuildingsInitializerDescription(string id, IDictionary<string, object> descrNode, BuildingType buildType)
            : base(id, descrNode, buildType)
        {
            IDictionary<string, object> prebuiltNode = descrNode.TryGetNode("prebuilt_furnitures");
            _prebuiltFurnitures = new (string, KeyValuePair<string, object>[])[prebuiltNode.Count];
            int idx = 0;
            foreach (string key in prebuiltNode.Keys)
            {
                _prebuiltFurnitures[idx] = (key, RawNodeSnapshot.Snapshot(prebuiltNode.GetNode(key)));
                idx++;
            }
        }

        // PORTED_RVA: 0x5f2e500
        public override IBuilderBuildingsInitializer BuildInitializer(IBuildingsInitializerContext initializerContext)
        {
            return new FurnitureBuildingsInitializer(this, initializerContext);
        }

        // PORTED_RVA: 0x5f2d450
        public IEnumerable<(string buildingId, IDictionary<string, object> initNode)> GetPrebuiltBuildingsIds()
        {
            for (int i = 0; i < _prebuiltFurnitures.Length; i++)
            {
                yield return (_prebuiltFurnitures[i].Item1, RawNodeSnapshot.BuildMutableDictionary(_prebuiltFurnitures[i].Item2));
            }
        }
    }
}
