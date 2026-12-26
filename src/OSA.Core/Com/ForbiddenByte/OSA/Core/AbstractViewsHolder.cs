// PORTED_CLASS: Com.ForbiddenByte.OSA.Core.AbstractViewsHolder
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;
using UnityEngine.UI;

namespace Com.ForbiddenByte.OSA.Core
{
    public abstract class AbstractViewsHolder
    {
        public RectTransform root;

        // PORTED_RVA: 0x902b130
        // PORTED_RVA: 0x902b138
        public virtual int ItemIndex { get; set; }

        // PORTED_RVA: 0x902b140
        public void Init(RectTransform rootPrefab, RectTransform parent, int itemIndex, bool activateRootGameObject = true, bool callCollectViews = true)
        {
            Init(rootPrefab.gameObject, parent, itemIndex, activateRootGameObject, callCollectViews, false);
        }

        // PORTED_RVA: 0x902b1a0
        public void Init(GameObject rootPrefabGO, RectTransform parent, int itemIndex, bool activateRootGameObject = true, bool callCollectViews = true, bool worldPositionStays = false)
        {
            root = Object.Instantiate(rootPrefabGO, parent, worldPositionStays).transform as RectTransform;
            OnRootCreated(itemIndex, activateRootGameObject, callCollectViews);
        }

        // PORTED_RVA: 0x902b2c4
        public void InitWithExistingRoot(RectTransform existingRoot, RectTransform parent, int itemIndex, bool activateRootGameObject = true, bool callCollectViews = true)
        {
            if (existingRoot.parent != parent)
                existingRoot.SetParent(parent, false);
            root = existingRoot;
            OnRootCreated(itemIndex, activateRootGameObject, callCollectViews);
        }

        // PORTED_RVA: 0x9029378
        public virtual void CollectViews()
        {
        }

        // PORTED_RVA: 0x9029424
        public virtual void MarkForRebuild()
        {
            if (root)
                LayoutRebuilder.MarkLayoutForRebuild(root);
        }

        // PORTED_RVA: 0x902b3a4
        public virtual void UnmarkForRebuild()
        {
        }

        // PORTED_RVA: 0x902b3a8
        public virtual void ShiftIndex(int shift, int modulo)
        {
            ItemIndex = ShiftIntWithOverflowCheck(ItemIndex, shift, modulo);
        }

        // PORTED_RVA: 0x902b414
        public virtual void OnBeforeRecycleOrDisable(int newItemIndex)
        {
        }

        // PORTED_RVA: 0x902b418
        public virtual void OnBeforeDestroy()
        {
        }

        // PORTED_RVA: 0x902b41c
        protected virtual void OnRootCreated(int itemIndex, bool activateRootGameObject = true, bool callCollectViews = true)
        {
            if (activateRootGameObject)
                root.gameObject.SetActive(true);
            ItemIndex = itemIndex;
            if (callCollectViews)
                CollectViews();
        }

        // PORTED_RVA: 0x902b3f8
        protected int ShiftIntWithOverflowCheck(int value, int shift, int modulo)
        {
            return (int)(((long)value + shift + modulo) % modulo);
        }

        // PORTED_RVA: 0x9029640
        protected AbstractViewsHolder()
        {
        }
    }
}
