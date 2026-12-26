// PORTED_CLASS: Client.Any.DebugLabel
namespace Client.Any
{
    public static class DebugLabel
    {
        // PORTED_RVA: 0x53c57c0
        public static global::UnityEngine.GameObject DrawLabel(string text, global::UnityEngine.Vector3 position, global::UnityEngine.Color color, string gameObjectName, float fontSize = 4f)
        {
            global::UnityEngine.GameObject go = new global::UnityEngine.GameObject(gameObjectName);
            go.transform.position = position;
            global::TMPro.TextMeshPro tmp = go.AddComponent<global::TMPro.TextMeshPro>();
            tmp.text = text;
            tmp.color = color;
            tmp.fontSize = fontSize;
            tmp.alignment = global::TMPro.TextAlignmentOptions.Center;
            tmp.verticalAlignment = global::TMPro.VerticalAlignmentOptions.Middle;
            tmp.enableAutoSizing = false;
            return go;
        }
    }
}
