// PORTED_CLASS: Assets.Core.Models.Builder.BuilderInitializers.BuilderBuildingsInitializerDescription
using System.Collections.Generic;
using Assets.Core.Models.Builder.BuilderInitializers.Context;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Core.Models.Typed;
using Extensions;
using Models.Model.PrimitiveBuilder.Descriptions;

namespace Assets.Core.Models.Builder.BuilderInitializers
{
    public abstract class BuilderBuildingsInitializerDescription : TypedDescription, IBuilderBuildingsInitializerDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        private HashSet<string> _filter;
        private readonly bool _contains;

        // PORTED_RVA: 0x5f2a59c
        public BuildingType BuildingType { get; }

        // PORTED_RVA: 0x5f2a5a4
        protected BuilderBuildingsInitializerDescription(string id, IDictionary<string, object> descrNode, BuildingType buildingType)
            : base(id, descrNode)
        {
            BuildingType = buildingType;
            _filter = descrNode.GetHashSet<string>("filter");
            _contains = descrNode.GetBool("contains", true);
        }

        public abstract IBuilderBuildingsInitializer BuildInitializer(IBuildingsInitializerContext initializerContext);

        // PORTED_RVA: 0x5f2a684
        public bool CheckPrebuiltFilter(string buildingId)
        {
            return _contains == _filter.Contains(buildingId);
        }
    }
}
