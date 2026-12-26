// PORTED_CLASS: Assets.Core.Extensions.DebugUtils
namespace Assets.Core.Extensions
{
    public static class DebugUtils
    {
        // PORTED_RVA: 0x5b5c6b0
        [global::System.Diagnostics.Conditional("UNITY_EDITOR")]
        public static void DrawCircle(global::UnityEngine.Vector3 origin, float radius, global::UnityEngine.Color color, int resolution = 20)
        {
            global::UnityEngine.Vector3? prev = null;
            float step = (float)(global::System.Math.PI * 2.0) / resolution;
            for (float angle = 0f; angle <= (float)(global::System.Math.PI * 2.0); angle += step)
            {
                global::UnityEngine.Vector3 point = origin + (global::UnityEngine.Vector3.forward * global::UnityEngine.Mathf.Cos(angle) + global::UnityEngine.Vector3.right * global::UnityEngine.Mathf.Sin(angle)) * radius;
                if (prev.HasValue)
                {
                    global::UnityEngine.Debug.DrawLine(prev.Value, point, color);
                }
                prev = point;
            }
            global::UnityEngine.Debug.DrawLine(prev.Value, origin + global::UnityEngine.Vector3.forward * radius, color);
        }

        // PORTED_RVA: 0x5b5c97c
        [global::System.Diagnostics.Conditional("UNITY_EDITOR")]
        public static void DrawRect(global::UnityEngine.Vector3 origin, float rotation, float width, float height, global::UnityEngine.Color color)
        {
            global::UnityEngine.Quaternion q = global::UnityEngine.Quaternion.Euler(0f, rotation, 0f);
            global::UnityEngine.Vector3 p1 = origin + q * new global::UnityEngine.Vector3(-(width * 0.5f), 0f, -(height * 0.5f));
            global::UnityEngine.Vector3 p2 = origin + q * new global::UnityEngine.Vector3(-(width * 0.5f), 0f, height * 0.5f);
            global::UnityEngine.Vector3 p3 = origin + q * new global::UnityEngine.Vector3(width * 0.5f, 0f, height * 0.5f);
            global::UnityEngine.Vector3 p4 = origin + q * new global::UnityEngine.Vector3(width * 0.5f, 0f, -(height * 0.5f));
            global::UnityEngine.Debug.DrawLine(p1, p2, color);
            global::UnityEngine.Debug.DrawLine(p2, p3, color);
            global::UnityEngine.Debug.DrawLine(p3, p4, color);
            global::UnityEngine.Debug.DrawLine(p4, p1, color);
        }

        // PORTED_RVA: 0x5b5cc18
        [global::System.Diagnostics.Conditional("UNITY_EDITOR")]
        public static void DrawXZAxis(global::UnityEngine.Vector3 origin, global::UnityEngine.Vector3 rightEnd, global::UnityEngine.Vector3 forwardEnd)
        {
            global::UnityEngine.Debug.DrawLine(origin, rightEnd, global::UnityEngine.Color.red);
            global::UnityEngine.Debug.DrawLine(origin, forwardEnd, global::UnityEngine.Color.blue);
        }
    }
}
