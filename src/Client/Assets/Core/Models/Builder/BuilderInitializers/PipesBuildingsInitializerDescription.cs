// PORTED_CLASS: Assets.Core.Models.Builder.BuilderInitializers.PipesBuildingsInitializerDescription
using System.Collections.Generic;
using Assets.Core.Models.Builder.BuilderInitializers.Context;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Core.Models.Typed;
using Models.Model.PrimitiveBuilder.Descriptions;

namespace Assets.Core.Models.Builder.BuilderInitializers
{
    public class PipesBuildingsInitializerDescription : BuilderBuildingsInitializerDescription, IPipesBuildingsInitializerDescription, IBuilderBuildingsInitializerDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x5f31f7c
        public PipesBuildingsInitializerDescription(string id, IDictionary<string, object> descrNode, BuildingType buildingType)
            : base(id, descrNode, buildingType)
        {
        }

        // PORTED_RVA: 0x5f31f80
        public override IBuilderBuildingsInitializer BuildInitializer(IBuildingsInitializerContext initializerContext)
        {
            return new PipeBuildingsInitializer(this, (IPipeBuildingsInitializerContext)initializerContext);
        }
    }
}
