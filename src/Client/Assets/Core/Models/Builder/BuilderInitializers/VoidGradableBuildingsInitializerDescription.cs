// PORTED_CLASS: Assets.Core.Models.Builder.BuilderInitializers.VoidGradableBuildingsInitializerDescription
using System.Collections.Generic;
using Assets.Core.Models.Builder.BuilderInitializers.Context;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Core.Models.Typed;
using Models.Model.PrimitiveBuilder.Descriptions;

namespace Assets.Core.Models.Builder.BuilderInitializers
{
    public class VoidGradableBuildingsInitializerDescription : GradableBuildingsInitializerDescription, IGradableBuildingsInitializerDescription, IBuilderBuildingsInitializerDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x5f32f9c
        public VoidGradableBuildingsInitializerDescription(string id, IDictionary<string, object> descrNode, BuildingType buildType)
            : base(id, descrNode, buildType)
        {
        }

        // PORTED_RVA: 0x5f32fa0
        public override IBuilderBuildingsInitializer BuildInitializer(IBuildingsInitializerContext initializerContext)
        {
            return new VoidGradableBuildingsInitializer(this, initializerContext);
        }
    }
}
