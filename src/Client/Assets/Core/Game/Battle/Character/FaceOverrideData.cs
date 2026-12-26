// PORTED_CLASS: Assets.Core.Game.Battle.Character.FaceOverrideData
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character
{
    public struct FaceOverrideData
    {
        public bool DisableHaircut;
        public bool DisableBeard;
        public global::System.Collections.Generic.List<global::UnityEngine.AddressableAssets.AssetReference> OverrideHaircutParts;

        // PORTED_RVA: 0x4bbecd0
        public global::Assets.Core.Game.Battle.Character.CharacterGenerationBodypart GetOverrideHairPart(global::Assets.Core.Game.Battle.Character.CharacterGenerationBodypart part)
        {
            if (OverrideHaircutParts != null && OverrideHaircutParts.Count > 0)
            {
                var copy = new global::Assets.Core.Game.Battle.Character.CharacterGenerationBodypart(part);
                copy.Assets.Clear();
                copy.Assets.AddRange(OverrideHaircutParts);
                return copy;
            }

            return part;
        }
    }
}
