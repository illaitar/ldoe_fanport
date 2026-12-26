// PORTED_CLASS: Extensions.GameObjectExtension
using UnityEngine;

namespace Extensions
{
    public static class GameObjectExtension
    {
        // PORTED_RVA: 0x6097514
        public static void ChangeLayers(this GameObject go, string name)
        {
            go.ChangeLayers(LayerMask.NameToLayer(name));
        }

        // PORTED_RVA: 0x6097538
        public static void ChangeLayers(this GameObject go, int layer)
        {
            go.layer = layer;
            foreach (Transform child in go.transform)
            {
                child.gameObject.ChangeLayers(layer);
            }
        }

        // PORTED_RVA: 0x60977f8
        public static void SetLayerRecursive(this GameObject o, int layer)
        {
            SetLayerInternal(o.transform, layer);
        }

        // PORTED_RVA: 0x609781c
        private static void SetLayerInternal(Transform t, int layer)
        {
            t.gameObject.layer = layer;
            foreach (Transform child in t)
            {
                SetLayerInternal(child, layer);
            }
        }
    }
}
