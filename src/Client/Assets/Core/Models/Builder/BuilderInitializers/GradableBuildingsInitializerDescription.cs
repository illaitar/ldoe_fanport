// PORTED_CLASS: Assets.Core.Models.Builder.BuilderInitializers.GradableBuildingsInitializerDescription
using System.Collections.Generic;
using Assets.Core.Models.Builder.BuilderInitializers.Context;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Core.Models.Typed;
using Models.Model.PrimitiveBuilder.Descriptions;

namespace Assets.Core.Models.Builder.BuilderInitializers
{
    public class GradableBuildingsInitializerDescription : BuilderBuildingsInitializerDescription, IGradableBuildingsInitializerDescription, IBuilderBuildingsInitializerDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x5f30e3c
        public GradableBuildingsInitializerDescription(string id, IDictionary<string, object> descrNode, BuildingType buildType)
            : base(id, descrNode, buildType)
        {
        }

        // PORTED_RVA: 0x5f30e40
        public override IBuilderBuildingsInitializer BuildInitializer(IBuildingsInitializerContext initializerContext)
        {
            return new GradableBuildingsInitializer(this, initializerContext);
        }
    }
}
