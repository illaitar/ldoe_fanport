// PORTED_CLASS: Assets.Core.Game.Battle.Character.CharacterGenerationMeshData
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character
{
    public class CharacterGenerationMeshData
    {
        // PORTED_RVA: 0x4bbcbfc
        // PORTED_RVA: 0x4bbcc04
        public int PartIndex { get; private set; }

        // PORTED_RVA: 0x4bbcc0c
        // PORTED_RVA: 0x4bbcc14
        public float Scale { get; private set; }

        // PORTED_RVA: 0x4bbcc1c
        // PORTED_RVA: 0x4bbcc28
        public global::UnityEngine.Vector3 Pivot { get; private set; }

        // PORTED_RVA: 0x4bbcc34
        public CharacterGenerationMeshData(int partIndex, float scale, global::UnityEngine.Vector3 pivot)
        {
            PartIndex = partIndex;
            Scale = scale;
            Pivot = pivot;
        }

        // PORTED_RVA: 0x4bbcc84
        public void Set(int partIndex, float scale, global::UnityEngine.Vector3 pivot)
        {
            PartIndex = partIndex;
            Scale = scale;
            Pivot = pivot;
        }
    }
}
