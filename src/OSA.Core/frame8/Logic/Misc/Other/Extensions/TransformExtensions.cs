// PORTED_CLASS: frame8.Logic.Misc.Other.Extensions.TransformExtensions
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using UnityEngine;

namespace frame8.Logic.Misc.Other.Extensions
{
    public static class TransformExtensions
    {
        // PORTED_RVA: 0x6880aa8
        public static void GetComponentAtPath<T>(this Transform transform, string path, out T foundComponent) where T : Component
        {
            Transform t = null;
            if (path == null)
            {
                foreach (Transform child in transform)
                {
                    T comp = child.GetComponent<T>();
                    if (comp != null)
                    {
                        foundComponent = comp;
                        return;
                    }
                }
            }
            else
            {
                t = transform.Find(path);
            }

            if (t == null)
                foundComponent = null;
            else
                foundComponent = t.GetComponent<T>();
        }

        // PORTED_RVA: 0x6880a50
        public static T GetComponentAtPath<T>(this Transform transform, string path) where T : Component
        {
            T foundComponent;
            transform.GetComponentAtPath(path, out foundComponent);
            return foundComponent;
        }

        // PORTED_RVA: 0x90271e0
        public static Transform[] GetChildren(this Transform tr)
        {
            int childCount = tr.childCount;
            var children = new Transform[childCount];
            for (int i = 0; i < childCount; i++)
                children[i] = tr.GetChild(i);
            return children;
        }

        // PORTED_RVA: 0x90272e4
        public static List<Transform> GetChildrenExcept(this Transform tr, Func<Transform, bool> except)
        {
            int childCount = tr.childCount;
            var children = new List<Transform>();
            for (int i = 0; i < childCount; i++)
            {
                var c = tr.GetChild(i);
                if (except == null || !except(c))
                    children.Add(c);
            }
            return children;
        }

        // PORTED_RVA: 0x6880e58
        public static List<T> GetComponentsInDirectChildren<T>(this Transform tr) where T : Component
        {
            var list = new List<T>();
            foreach (var ch in tr.GetChildren())
            {
                var comp = ch.GetComponent<T>();
                if (comp)
                    list.Add(comp);
            }
            return list;
        }

        // PORTED_RVA: 0x902743c
        public static void GetEnoughChildrenToFitInArray(this Transform tr, Transform[] array)
        {
            int numToReturn = array.Length;
            for (int i = 0; i < numToReturn; i++)
                array[i] = tr.GetChild(i);
        }

        // PORTED_RVA: 0x90274f8
        public static List<Transform> GetDescendants(this Transform tr)
        {
            return tr.GetDescendantsExcept(null);
        }

        // PORTED_RVA: 0x9027500
        public static List<Transform> GetDescendantsExcept(this Transform tr, Func<Transform, bool> except)
        {
            IList<Transform> children = except == null ? (IList<Transform>)tr.GetDescendants() : tr.GetChildrenExcept(except);
            var descendants = new List<Transform>();
            for (int i = 0; i < children.Count; i++)
            {
                var c = children[i];
                if (except == null || !except(c))
                    descendants.Add(c);
            }
            for (int i = 0; i < children.Count; i++)
                descendants.AddRange(children[i].GetDescendantsExcept(except));
            return descendants;
        }

        // PORTED_RVA: 0x902782c
        public static bool IsAncestorOf(this Transform tr, Transform other)
        {
            if (tr == null)
                throw new ArgumentNullException("tr");
            if (other == null)
                throw new ArgumentNullException("other");

            while ((other = other.parent))
            {
                if (other == tr)
                    return true;
            }
            return false;
        }

        // PORTED_RVA: 0x9027990
        public static void GetDescendantsAndRelativePaths(this Transform tr, ref Dictionary<Transform, string> mapDescendantToPath)
        {
            tr.GetDescendantsAndRelativePaths("", ref mapDescendantToPath);
        }

        // PORTED_RVA: 0x90279e8
        private static void GetDescendantsAndRelativePaths(this Transform tr, string currentPath, ref Dictionary<Transform, string> mapDescendantToPath)
        {
            foreach (var ch in tr.GetChildren())
            {
                string path = currentPath + "/" + ch.name;
                mapDescendantToPath[ch] = path;
                ch.GetDescendantsAndRelativePaths(path, ref mapDescendantToPath);
            }
        }

        // PORTED_RVA: 0x9027b00
        public static int GetNumberOfAncestors(this Transform tr)
        {
            int num = 0;
            while ((tr = tr.parent))
                ++num;
            return num;
        }
    }
}
