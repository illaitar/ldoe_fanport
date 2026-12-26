// PORTED_CLASS: Assets.Core.Game.Battle.Builder.DummyStructureContainter
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class DummyStructureContainter : global::Assets.Core.Game.Battle.Builder.BuilderStructureContainer
    {
        public global::UnityEngine.Transform DummyPlacer;
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Character.CharacterContainer> CharacterContainers;
        public global::UnityEngine.Material DummyMaterial;

        // PORTED_RVA: 0x4c30d10
        public DummyStructureContainter()
        {
        }
    }
}
