// PORTED_CLASS: Assets.Core.Game.Dialogs.UIPopupInfoItemsView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Manager;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Dialogs
{
    public class UIPopupInfoItemsView : MonoBehaviour
    {
        [Space]
        public RectTransform ItemsRootTransform;
        public RectTransform MessageRootTransform;
        public CustomText MessageLabel;
        public float DefaultHeight = 180f;
        [Space]
        public List<ActionStackPayItemController> StaticPayItems;
        [Space]
        public ActionStackPayItemController DynamicItemPrefab;
        public Transform DynamicItemsRoot;
        private readonly List<ActionStackPayItemController> _dynamicPayItems = new List<ActionStackPayItemController>();

        // PORTED_RVA: 0x4d3d20c
        public bool CanRenderItems => (StaticPayItems != null && StaticPayItems.Count > 0) || HasDynamicItemsSetup;

        // PORTED_RVA: 0x4d3d274
        private bool HasDynamicItemsSetup => DynamicItemPrefab != null && DynamicItemsRoot != null;

        // PORTED_RVA: 0x4d3d3c0
        public RectTransform ItemsRectTransform => GetLegacyItemsRectTransform();

        // PORTED_RVA: 0x4d3d318
        public RectTransform MessageRectTransform
        {
            get
            {
                if (MessageRootTransform != null)
                {
                    return MessageRootTransform;
                }

                return MessageLabel != null ? MessageLabel.rectTransform : null;
            }
        }

        // PORTED_RVA: 0x4d3d43c
        public bool CanRenderMessage
        {
            get
            {
                if (MessageLabel != null)
                {
                    return true;
                }

                return MessageRectTransform != null;
            }
        }

        // PORTED_RVA: 0x4d3d4e0
        private RectTransform GetLegacyItemsRectTransform()
        {
            if (ItemsRootTransform != null)
            {
                return ItemsRootTransform;
            }

            if (StaticPayItems != null)
            {
                for (int i = 0; i < StaticPayItems.Count; i++)
                {
                    ActionStackPayItemController item = StaticPayItems[i];
                    if (item == null)
                    {
                        continue;
                    }

                    if (item.RootTransform != null)
                    {
                        return item.RootTransform;
                    }

                    if (item.Root != null)
                    {
                        return item.Root.GetComponent<RectTransform>();
                    }
                }
            }

            return DynamicItemsRoot as RectTransform;
        }

        // PORTED_RVA: 0x4d3d6bc
        public void SetupItems(GameManager manager, IReadOnlyList<ActionPayItemParams> payItems)
        {
            if (HasDynamicItemsSetup)
            {
                SetupDynamicItems(manager, payItems);
                return;
            }

            SetupStaticItems(manager, payItems);
        }

        // PORTED_RVA: 0x4d3d6f0
        private void SetupDynamicItems(GameManager manager, IReadOnlyList<ActionPayItemParams> payItems)
        {
            ClearDynamicItems();
            if (payItems == null || DynamicItemPrefab == null || DynamicItemsRoot == null)
            {
                return;
            }

            for (int i = 0; i < payItems.Count; i++)
            {
                ActionStackPayItemController item = UnityEngine.Object.Instantiate(DynamicItemPrefab, DynamicItemsRoot);
                if (item != null)
                {
                    item.Init(manager, payItems[i]);
                    _dynamicPayItems.Add(item);
                }
            }
        }

        // PORTED_RVA: 0x4d3d9a8
        private void SetupStaticItems(GameManager manager, IReadOnlyList<ActionPayItemParams> payItems)
        {
            if (StaticPayItems == null)
            {
                return;
            }

            int index = 0;
            if (payItems != null)
            {
                int count = Mathf.Min(StaticPayItems.Count, payItems.Count);
                for (; index < count; index++)
                {
                    ActionStackPayItemController item = StaticPayItems[index];
                    if (item != null)
                    {
                        item.Init(manager, payItems[index]);
                    }
                }
            }

            for (; index < StaticPayItems.Count; index++)
            {
                ActionStackPayItemController item = StaticPayItems[index];
                if (item != null)
                {
                    item.Dispose();
                }
            }
        }

        // PORTED_RVA: 0x4d3db84
        public void SetMessage(string message)
        {
            bool isEmpty = string.IsNullOrEmpty(message);
            RectTransform messageRect = MessageRectTransform;
            if (messageRect != null)
            {
                messageRect.gameObject.SetActive(!isEmpty);
            }

            if (MessageLabel == null)
            {
                return;
            }

            MessageLabel.text = message ?? string.Empty;
            MessageLabel.gameObject.SetActive(!isEmpty);
            if (isEmpty)
            {
                return;
            }

            float preferredHeight = MessageLabel.preferredHeight;
            Vector2 itemsSize = ItemsRootTransform.sizeDelta;
            MessageLabel.rectTransform.sizeDelta = new Vector2(itemsSize.x, preferredHeight + DefaultHeight);
        }

        // PORTED_RVA: 0x4d3dd34
        public void DisposeItems()
        {
            if (StaticPayItems != null)
            {
                for (int i = 0; i < StaticPayItems.Count; i++)
                {
                    ActionStackPayItemController item = StaticPayItems[i];
                    if (item != null)
                    {
                        item.Dispose();
                    }
                }
            }

            ClearDynamicItems();
        }

        // PORTED_RVA: 0x4d3deb8
        private void ClearDynamicItems()
        {
            for (int i = 0; i < _dynamicPayItems.Count; i++)
            {
                ActionStackPayItemController item = _dynamicPayItems[i];
                if (item == null)
                {
                    continue;
                }

                item.Dispose();
                UnityEngine.Object.Destroy(item.gameObject);
            }

            _dynamicPayItems.Clear();
        }

        // PORTED_RVA: 0x4d3e084
        public UIPopupInfoItemsView()
        {
        }
    }
}
