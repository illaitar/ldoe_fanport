// PORTED_CLASS: Assets.Core.Models.Builder.BuilderInitializers.VoidPipesBuildingsInitializerDescription
using System.Collections.Generic;
using Assets.Core.Models.Builder.BuilderInitializers.Context;
using Models.Model.PrimitiveBuilder.Descriptions;

namespace Assets.Core.Models.Builder.BuilderInitializers
{
    public class VoidPipesBuildingsInitializerDescription : PipesBuildingsInitializerDescription
    {
        // PORTED_RVA: 0x5f333ac
        public VoidPipesBuildingsInitializerDescription(string id, IDictionary<string, object> descrNode, BuildingType buildingType)
            : base(id, descrNode, buildingType)
        {
        }

        // PORTED_RVA: 0x5f333b0
        public override IBuilderBuildingsInitializer BuildInitializer(IBuildingsInitializerContext initializerContext)
        {
            return new VoidPipeBuildingsInitializer(this, (IPipeBuildingsInitializerContext)initializerContext);
        }
    }
}
