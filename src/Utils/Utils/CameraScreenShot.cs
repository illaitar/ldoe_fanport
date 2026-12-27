// PORTED_CLASS: Utils.CameraScreenShot
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Utils
{
    public static class CameraScreenShot
    {
        // PORTED_RVA: 0x9e6c228
        // PORTED_RVA: 0x9e6c6b0
        public static async global::System.Threading.Tasks.Task<global::UnityEngine.Texture2D> TakeScreenShotAsync(global::UnityEngine.Camera camera, int width, int height)
        {
            global::UnityEngine.RenderTexture renderTexture = new global::UnityEngine.RenderTexture(width, height, 24);
            global::UnityEngine.Texture2D texture = new global::UnityEngine.Texture2D(width, height, global::UnityEngine.TextureFormat.RGB24, false);
            camera.targetTexture = renderTexture;
            camera.Render();
            await global::System.Threading.Tasks.Task.Yield();
            global::UnityEngine.RenderTexture.active = renderTexture;
            texture.ReadPixels(new global::UnityEngine.Rect(0f, 0f, width, height), 0, 0);
            texture.Apply();
            camera.targetTexture = null;
            global::UnityEngine.RenderTexture.active = null;
            global::UnityEngine.Object.Destroy(renderTexture);
            return texture;
        }

        // PORTED_RVA: 0x9e6c348
        // PORTED_RVA: 0x9e6c440
        public static async global::System.Threading.Tasks.Task SaveScreenShotToFileAsync(global::UnityEngine.Texture2D texture, string path)
        {
            byte[] pngBytes = global::UnityEngine.ImageConversion.EncodeToPNG(texture);
            await global::System.IO.File.WriteAllBytesAsync(path, pngBytes);
        }
    }
}
