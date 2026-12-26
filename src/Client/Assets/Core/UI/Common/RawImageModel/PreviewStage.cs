using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.UI.Common.RawImageModel
{
    internal sealed class PreviewStage
    {
        private readonly struct Entry
        {
            public readonly Transform Target;
            public readonly Transform OriginalParent;
            public readonly int SiblingIndex;
            public readonly RectTransform Mirror;

            // PORTED_RVA: 0x53e9138
            public Entry(Transform target, Transform originalParent, int siblingIndex, RectTransform mirror)
            {
                Target = target;
                OriginalParent = originalParent;
                SiblingIndex = siblingIndex;
                Mirror = mirror;
            }
        }

        private readonly RectTransform _space;
        private readonly RectTransform _root;
        private readonly List<Entry> _entries = new List<Entry>();

        // PORTED_RVA: 0x53e8868
        public PreviewStage(RectTransform space, IEnumerable<Transform> targets, Vector3 position, int layer)
        {
            _space = space;
            GameObject rootGo = new GameObject("PreviewStage." + space.name, typeof(RectTransform));
            rootGo.layer = layer;
            _root = (RectTransform)rootGo.transform;
            _root.position = position;

            foreach (Transform target in targets)
            {
                if (target == null)
                {
                    continue;
                }
                Transform originalParent = target.parent;
                GameObject mirrorGo = new GameObject(originalParent.name + ".Mirror", typeof(RectTransform));
                mirrorGo.layer = layer;
                RectTransform mirror = (RectTransform)mirrorGo.transform;
                mirror.SetParent(_root, false);
                if (originalParent is RectTransform rectTransform)
                {
                    CopyRect(rectTransform, mirror);
                }
                _entries.Add(new Entry(target, originalParent, target.GetSiblingIndex(), mirror));
                target.SetParent(mirror, false);
            }

            Sync();
        }

        // PORTED_RVA: 0x53e9668
        public void SetActive(bool isActive)
        {
            if (_root == null)
            {
                return;
            }
            _root.gameObject.SetActive(isActive);
        }

        // PORTED_RVA: 0x53e918c
        public void Sync()
        {
            if (_root == null || _space == null)
            {
                return;
            }
            Vector3 spaceScale = _space.lossyScale;
            if (Mathf.Abs(spaceScale.x) <= Mathf.Epsilon || Mathf.Abs(spaceScale.y) <= Mathf.Epsilon)
            {
                _root.localScale = Vector3.zero;
                return;
            }
            _root.rotation = _space.rotation;
            _root.localScale = spaceScale;
            CopyRect(_space, _root);

            Quaternion invSpaceRotation = Quaternion.Inverse(_space.rotation);
            foreach (Entry entry in _entries)
            {
                if (entry.OriginalParent == null)
                {
                    continue;
                }
                entry.Mirror.gameObject.SetActive(entry.OriginalParent.gameObject.activeInHierarchy);
                if (entry.OriginalParent is RectTransform rectTransform)
                {
                    CopyRect(rectTransform, entry.Mirror);
                }
                entry.Mirror.localPosition = _space.InverseTransformPoint(entry.OriginalParent.position);
                entry.Mirror.localRotation = invSpaceRotation * entry.OriginalParent.rotation;
                entry.Mirror.localScale = Divide(entry.OriginalParent.lossyScale, spaceScale);
            }
        }

        // PORTED_RVA: 0x53e97b8
        public void Restore()
        {
            foreach (Entry entry in _entries)
            {
                if (entry.Target == null || entry.OriginalParent == null)
                {
                    continue;
                }
                entry.Target.SetParent(entry.OriginalParent, false);
                entry.Target.SetSiblingIndex(entry.SiblingIndex);
            }
            Destroy();
        }

        // PORTED_RVA: 0x53e99a4
        public void Destroy()
        {
            if (_root == null)
            {
                return;
            }
            Object.Destroy(_root.gameObject);
        }

        // PORTED_RVA: 0x53e906c
        private static void CopyRect(RectTransform source, RectTransform target)
        {
            target.anchorMax = new Vector2(0.5f, 0.5f);
            target.anchorMin = new Vector2(0.5f, 0.5f);
            target.pivot = source.pivot;
            target.sizeDelta = source.rect.size;
        }

        // PORTED_RVA: 0x53e970c
        private static Vector3 Divide(Vector3 value, Vector3 divider)
        {
            float x = Mathf.Abs(divider.x) > Mathf.Epsilon ? value.x / divider.x : 0f;
            float y = Mathf.Abs(divider.y) > Mathf.Epsilon ? value.y / divider.y : 0f;
            float z = Mathf.Abs(divider.z) > Mathf.Epsilon ? value.z / divider.z : 0f;
            return new Vector3(x, y, z);
        }
    }
}
