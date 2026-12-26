// PORTED_CLASS: Assets.Core.Game.Battle.Character.CharacterSkinPreset
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character
{
    [global::System.Serializable]
    public class CharacterSkinPreset
    {
        public string SkinPresetId;
        public global::UnityEngine.Material SkinMaterial;
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Character.CharacterSkinTexture> SkinTextures = new global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Character.CharacterSkinTexture>();

        // PORTED_RVA: 0x4bbd378
        public void SwitchSkin(global::UnityEngine.Renderer renderer)
        {
            if (SkinMaterial != null)
            {
                renderer.sharedMaterial = SkinMaterial;
            }

            if (SkinTextures.Count > 0)
            {
                var propertyBlock = new global::UnityEngine.MaterialPropertyBlock();
                foreach (global::Assets.Core.Game.Battle.Character.CharacterSkinTexture skinTexture in SkinTextures)
                {
                    propertyBlock.SetTexture(skinTexture.TextureField, skinTexture.Texture);
                }

                renderer.SetPropertyBlock(propertyBlock);
            }
        }

        // PORTED_RVA: 0x4bbd778
        public CharacterSkinPreset()
        {
        }
    }
}
