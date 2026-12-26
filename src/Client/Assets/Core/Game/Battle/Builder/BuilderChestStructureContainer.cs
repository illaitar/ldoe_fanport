// PORTED_CLASS: Assets.Core.Game.Battle.Builder.BuilderChestStructureContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class BuilderChestStructureContainer : global::Assets.Core.Game.Battle.Builder.BuilderStructureContainer
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Transform LidTransform;
        public global::UnityEngine.Vector3 LidOpenRotation;
        public global::Assets.Core.Game.UI.State.StateElementBase LidUnlockState;
        [global::UnityEngine.SpaceAttribute]
        public global::Assets.Core.Game.Battle.Builder.ChestViewStateController ChestViewStateController;

        // PORTED_RVA: 0x4bf3be8
        public BuilderChestStructureContainer()
        {
        }
    }
}
