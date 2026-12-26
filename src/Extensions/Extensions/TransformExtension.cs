// PORTED_CLASS: Extensions.TransformExtension
using UnityEngine;

namespace Extensions
{
    public static class TransformExtension
    {
        // PORTED_RVA: 0x60b62f4
        public static string GetPath(this Transform transform)
        {
            if (transform == null)
            {
                return string.Empty;
            }
            Transform parent = transform.parent;
            if (parent == null)
            {
                return transform.name;
            }
            return parent.GetPath() + "/" + transform.name;
        }

        // PORTED_RVA: 0x60b6408
        public static Transform FindObject(this Transform root, string name)
        {
            for (int i = 0; i < root.childCount; i++)
            {
                Transform child = root.GetChild(i);
                if (child.name == name)
                {
                    return child;
                }
                Transform found = child.FindObject(name);
                if (found != child)
                {
                    return found;
                }
            }
            return root;
        }

        // PORTED_RVA: 0x60b650c
        public static void SetGlobalScale(this Transform transform, Vector3 globalScale)
        {
            transform.localScale = Vector3.one;
            Vector3 lossy = transform.lossyScale;
            transform.localScale = new Vector3(globalScale.x / lossy.x, globalScale.y / lossy.y, globalScale.z / lossy.z);
        }
    }
}
