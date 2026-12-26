// PORTED_CLASS: Assets.Core.Game.Battle.Character.KMBakerUtility
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character
{
    public static class KMBakerUtility
    {
        private static readonly global::System.Collections.Generic.Dictionary<global::UnityEngine.Color32, global::UnityEngine.Texture2D> EmptyTextures;
        private static int _emptyTextureSze;

        // PORTED_RVA: 0x4bc7f44
        static KMBakerUtility()
        {
            EmptyTextures = new global::System.Collections.Generic.Dictionary<global::UnityEngine.Color32, global::UnityEngine.Texture2D>();
            _emptyTextureSze = 32;
        }

        // PORTED_RVA: 0x4bc293c
        public static bool IsFormatSupported(global::UnityEngine.TextureFormat format)
        {
            return global::UnityEngine.SystemInfo.SupportsTextureFormat(format);
        }

        // PORTED_RVA: 0x4bb93ac
        public static global::UnityEngine.Texture2D GetEmptyTexture2DWithColor(global::UnityEngine.Color32 color, int width = -1, int height = -1)
        {
            if (EmptyTextures.TryGetValue(color, out global::UnityEngine.Texture2D existing))
            {
                return existing;
            }

            if (width < 0)
            {
                width = _emptyTextureSze;
            }

            if (height < 0)
            {
                height = _emptyTextureSze;
            }

            var texture = new global::UnityEngine.Texture2D(width, height, global::Assets.Core.Game.Battle.Character.KMBaker.SelectedTextureFormat, false);
            var colors = new global::UnityEngine.Color32[width * height];
            for (int i = 0; i < colors.Length; i++)
            {
                colors[i] = color;
            }

            texture.SetPixels32(colors);
            EmptyTextures.Add(color, texture);
            return texture;
        }

        // PORTED_RVA: 0x4bc5fb0
        public static global::UnityEngine.Texture2D CopyTexture(global::UnityEngine.Texture2D sourceTexture)
        {
            var copy = new global::UnityEngine.Texture2D(sourceTexture.width, sourceTexture.height, sourceTexture.format, false);
            global::UnityEngine.Graphics.CopyTexture(sourceTexture, copy);
            return copy;
        }

        // PORTED_RVA: 0x4bc7ecc
        [global::UnityEngine.RuntimeInitializeOnLoadMethod(global::UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            EmptyTextures.Clear();
        }
    }
}
