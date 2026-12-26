// PORTED_CLASS: Assets.Core.Models.Builder.BuilderInitializers.VoidPipeBuildingsInitializer
using System.Collections.Generic;
using Assets.Core.Models.Builder.BuilderInitializers.Context;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models;
using Extensions;

namespace Assets.Core.Models.Builder.BuilderInitializers
{
    public class VoidPipeBuildingsInitializer : PipeBuildingsInitializer
    {
        // PORTED_RVA: 0x5f33008
        public VoidPipeBuildingsInitializer(PipesBuildingsInitializerDescription description, IPipeBuildingsInitializerContext initializerContext)
            : base(description, initializerContext)
        {
        }

        // PORTED_RVA: 0x5f3300c
        public override IEnumerable<(PipeModel, BuildingsInitializerAddRule, int)> GetPipes()
        {
            int count = _locationDescription.GridSizeZ * _locationDescription.GridSizeX;
            for (int i = 0; i < count; i++)
            {
                IDictionary<string, object> rawNode = _guidToBuildingItem.TryGetNode(string.Format("{0}", i));
                PipeModel pipe = new PipeModel(i, _context, _gradableDescription, rawNode);
                yield return (pipe, BuildingsInitializerAddRule.ExistItem, pipe.GradeIndex);
            }
        }
    }
}
