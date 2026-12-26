// PORTED_CLASS: Assets.Core.Game.Battle.Character.CharacterSkinSwitcher
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character
{
    public class CharacterSkinSwitcher : global::UnityEngine.MonoBehaviour
    {
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Character.CharacterSkinPreset> SkinPresets = new global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Character.CharacterSkinPreset>();
        public global::UnityEngine.Renderer SwitchRenderer;

        // PORTED_RVA: 0x4bbd2ec
        public void SwitchTexture(int skinPresetIndex)
        {
            if (skinPresetIndex < 0 || skinPresetIndex >= SkinPresets.Count)
            {
                return;
            }

            SkinPresets[skinPresetIndex].SwitchSkin(SwitchRenderer);
        }

        // PORTED_RVA: 0x4bbd574
        public void SwitchTexture(string skinPresetId)
        {
            global::Assets.Core.Game.Battle.Character.CharacterSkinPreset preset = FindSkinPreset(skinPresetId);
            if (preset != null)
            {
                preset.SwitchSkin(SwitchRenderer);
            }
        }

        // PORTED_RVA: 0x4bbd598
        private global::Assets.Core.Game.Battle.Character.CharacterSkinPreset FindSkinPreset(string skinPresetId)
        {
            foreach (global::Assets.Core.Game.Battle.Character.CharacterSkinPreset preset in SkinPresets)
            {
                if (preset.SkinPresetId == skinPresetId)
                {
                    return preset;
                }
            }

            return null;
        }

        // PORTED_RVA: 0x4bbd6f0
        public CharacterSkinSwitcher()
        {
        }
    }
}
