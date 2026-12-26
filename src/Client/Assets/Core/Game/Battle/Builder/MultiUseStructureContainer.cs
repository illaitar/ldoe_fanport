// PORTED_CLASS: Assets.Core.Game.Battle.Builder.MultiUseStructureContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class MultiUseStructureContainer : global::Assets.Core.Game.Battle.Builder.BuilderStructureContainer
    {
        [global::UnityEngine.SpaceAttribute]
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Builder.UsePointStructureController> UsePoints;
        public global::Assets.Core.Game.ControllerBase[] SubControllers;

        // PORTED_RVA: 0x4c3c17c
        public MultiUseStructureContainer()
        {
        }
    }
}
