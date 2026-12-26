// PORTED_CLASS: Assets.Core.Game.Battle.Character.GPUTextureScaler
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character
{
    public class GPUTextureScaler
    {
        // PORTED_RVA: 0x4bc2e74
        public static global::UnityEngine.Texture2D Scaled(global::UnityEngine.Texture2D src, int width, int height, global::UnityEngine.FilterMode mode = global::UnityEngine.FilterMode.Trilinear)
        {
            var texR = new global::UnityEngine.Rect(0f, 0f, width, height);
            _gpu_scale(src, width, height, mode);
            var result = new global::UnityEngine.Texture2D(width, height, global::UnityEngine.TextureFormat.ARGB32, true);
            result.Reinitialize(width, height);
            result.ReadPixels(texR, 0, 0, true);
            return result;
        }

        // PORTED_RVA: 0x4bc30a8
        public static void Scale(global::UnityEngine.Texture2D tex, int width, int height, bool setOnlyReadable = true, global::UnityEngine.FilterMode mode = global::UnityEngine.FilterMode.Trilinear)
        {
            var texR = new global::UnityEngine.Rect(0f, 0f, width, height);
            _gpu_scale(tex, width, height, mode);
            tex.Reinitialize(width, height);
            tex.ReadPixels(texR, 0, 0, true);
            if (setOnlyReadable)
            {
                tex.Apply(true);
            }
        }

        // PORTED_RVA: 0x4bc2f84
        private static void _gpu_scale(global::UnityEngine.Texture2D src, int width, int height, global::UnityEngine.FilterMode fMode)
        {
            src.filterMode = fMode;
            src.Apply(true);
            var rtt = new global::UnityEngine.RenderTexture(width, height, 32);
            global::UnityEngine.Graphics.SetRenderTarget(rtt);
            global::UnityEngine.GL.LoadPixelMatrix(0f, 1f, 1f, 0f);
            global::UnityEngine.GL.Clear(true, true, new global::UnityEngine.Color(0f, 0f, 0f, 0f));
            global::UnityEngine.Graphics.DrawTexture(new global::UnityEngine.Rect(0f, 0f, 1f, 1f), src);
        }

        // PORTED_RVA: 0x4bc31a8
        public GPUTextureScaler()
        {
        }
    }
}
