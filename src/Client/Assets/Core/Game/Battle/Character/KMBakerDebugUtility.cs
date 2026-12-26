// PORTED_CLASS: Assets.Core.Game.Battle.Character.KMBakerDebugUtility
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character
{
    public static class KMBakerDebugUtility
    {
        private static long _totalTime;
        private static string _debugResultText;
        private static global::System.Diagnostics.Stopwatch _stopwatch;

        // PORTED_RVA: 0x4bc36f8
        public static void Reset()
        {
            _totalTime = 0L;
            _debugResultText = string.Empty;
            _stopwatch = new global::System.Diagnostics.Stopwatch();
        }

        // PORTED_RVA: 0x4bc4a38
        public static void StartRecord()
        {
            _stopwatch.Start();
        }

        // PORTED_RVA: 0x4bc5e80
        public static void StopRecord(string text)
        {
            _stopwatch.Stop();
            _debugResultText += string.Format("{0}: {1} ms\n", text, _stopwatch.ElapsedMilliseconds);
            _totalTime += _stopwatch.ElapsedMilliseconds;
            _stopwatch.Reset();
        }

        // PORTED_RVA: 0x4bc2568
        public static string GetDebugResult()
        {
            _debugResultText += string.Format("Total time:{0} ms", _totalTime);
            return _debugResultText;
        }

        // PORTED_RVA: 0x4bc226c
        public static global::UnityEngine.Texture2D PreviewUVLayout(global::UnityEngine.Mesh mesh, int width, int height, global::UnityEngine.Color uvBgColor, global::UnityEngine.Color vuLineColor)
        {
            global::UnityEngine.Texture2D texture = new global::UnityEngine.Texture2D(width, height);
            global::UnityEngine.Vector2[] uv = mesh.uv;
            for (int i = 0; i < uv.Length; i++)
            {
                uv[i].x *= width;
                uv[i].y *= height;
            }

            global::UnityEngine.Color[] colors = new global::UnityEngine.Color[width * height];
            for (int i = 0; i < colors.Length; i++)
            {
                colors[i] = uvBgColor;
            }

            texture.SetPixels(colors);
            int[] triangles = mesh.triangles;
            for (int i = 0; i < triangles.Length; i += 3)
            {
                DrawLine(texture, uv[triangles[i]], uv[triangles[i + 1]], vuLineColor);
                DrawLine(texture, uv[triangles[i + 1]], uv[triangles[i + 2]], vuLineColor);
                DrawLine(texture, uv[triangles[i + 2]], uv[triangles[i]], vuLineColor);
            }

            texture.Apply();
            return texture;
        }

        // PORTED_RVA: 0x4bc6fb8
        private static void DrawLine(global::UnityEngine.Texture2D tex, global::UnityEngine.Vector2 start, global::UnityEngine.Vector2 end, global::UnityEngine.Color vuLineColor)
        {
            int x0 = global::UnityEngine.Mathf.FloorToInt(start.x);
            int y0 = global::UnityEngine.Mathf.FloorToInt(start.y);
            int x1 = global::UnityEngine.Mathf.FloorToInt(end.x);
            int y1 = global::UnityEngine.Mathf.FloorToInt(end.y);
            int dx = global::System.Math.Abs(x1 - x0);
            int dy = global::System.Math.Abs(y1 - y0);
            int sx = x0 < x1 ? 1 : -1;
            int sy = y0 < y1 ? 1 : -1;
            int err = dx - dy;
            while (true)
            {
                tex.SetPixel(x0, y0, vuLineColor);
                if (x0 == x1 && y0 == y1)
                {
                    break;
                }

                int e2 = err * 2;
                if (e2 > -dy)
                {
                    err -= dy;
                    x0 += sx;
                }

                if (e2 < dx)
                {
                    err += dx;
                    y0 += sy;
                }
            }
        }

        // PORTED_RVA: 0x4bc72c0
        [global::UnityEngine.RuntimeInitializeOnLoadMethod(global::UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _totalTime = 0L;
            _debugResultText = null;
            _stopwatch = null;
        }
    }
}
