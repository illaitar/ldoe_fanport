// PORTED_CLASS: Com.ForbiddenByte.OSA.CustomParams.BaseParamsWithPrefab
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Com.ForbiddenByte.OSA.Core;

namespace Com.ForbiddenByte.OSA.CustomParams
{
    [Serializable]
    public class BaseParamsWithPrefab : BaseParams
    {
        [FormerlySerializedAs("itemPrefab")]
        [SerializeField]
        private RectTransform _ItemPrefab;
        [Tooltip("Whether to set the BaseParam's DefaultItemSize to the size of the prefab.\nSetting it to false, leaves DefaultItemSize unchanged.\n")]
        [SerializeField]
        private bool _PrefabControlsDefaultItemSize = true;
        [Tooltip("Whether to set the BaseParam's ItemTransversalSize to the transversal size of the prefab, like it's done with DefaultItemSize.\nSetting this to true naturally overrides any value you set to ItemTransversalSize.\nSetting it to false, leaves ItemTransversalSize unchanged.\n")]
        [SerializeField]
        private bool _AlsoControlItemTransversalSize;
        private float _ItemPrefabSize = -1f;

        [Obsolete("Use ItemPrefab instead", true)]
        public RectTransform itemPrefab
        {
            // PORTED_RVA: 0x9028318
            get => _ItemPrefab;
            // PORTED_RVA: 0x9028320
            set => _ItemPrefab = value;
        }

        public RectTransform ItemPrefab
        {
            // PORTED_RVA: 0x9028328
            get => _ItemPrefab;
            // PORTED_RVA: 0x9028330
            set => _ItemPrefab = value;
        }

        public bool PrefabControlsDefaultItemSize
        {
            // PORTED_RVA: 0x9028338
            get => _PrefabControlsDefaultItemSize;
            // PORTED_RVA: 0x9028340
            set => _PrefabControlsDefaultItemSize = value;
        }

        public bool AlsoControlItemTransversalSize
        {
            // PORTED_RVA: 0x9028348
            get => _AlsoControlItemTransversalSize;
            // PORTED_RVA: 0x9028350
            set => _AlsoControlItemTransversalSize = value;
        }

        public float ItemPrefabSize
        {
            // PORTED_RVA: 0x9028358
            get
            {
                if (!_ItemPrefab)
                    throw new OSAException(typeof(BaseParamsWithPrefab).Name + ": the prefab was not set. Please set it through inspector or in code");

                if (_ItemPrefabSize == -1f)
                {
                    if (IsHorizontal)
                    {
                        _ItemPrefabSize = _ItemPrefab.rect.size.x;
                        if (_AlsoControlItemTransversalSize)
                        {
                            ItemTransversalSize = _ItemPrefab.rect.size.y;
                            ContentPadding.bottom = -1;
                            ContentPadding.top = -1;
                        }
                    }
                    else
                    {
                        _ItemPrefabSize = _ItemPrefab.rect.size.y;
                        if (_AlsoControlItemTransversalSize)
                        {
                            ItemTransversalSize = _ItemPrefab.rect.size.x;
                            ContentPadding.right = -1;
                            ContentPadding.left = -1;
                        }
                    }
                }
                return _ItemPrefabSize;
            }
        }

        // PORTED_RVA: 0x902859c
        public override void InitIfNeeded(IOSA iAdapter)
        {
            base.InitIfNeeded(iAdapter);
            InitItemPrefab();
        }

        // PORTED_RVA: 0x9028c3c
        protected void InitItemPrefab()
        {
            if (_ItemPrefab.parent != null)
            {
                RectTransform toRebuild = _ItemPrefab;
                if (_ItemPrefab.parent != ScrollViewRT)
                {
                    var parentRT = _ItemPrefab.parent as RectTransform;
                    if (!parentRT)
                        throw new OSAException("ItemPrefab " + _ItemPrefab.name + " should only be parented to an object that has a RectTransform");
                    toRebuild = parentRT;
                }
                LayoutRebuilder.ForceRebuildLayoutImmediate(toRebuild);
            }

            if (_PrefabControlsDefaultItemSize)
            {
                AssertValidWidthHeight(_ItemPrefab);
                _ItemPrefabSize = -1f;
                DefaultItemSize = ItemPrefabSize;
            }
        }

        // PORTED_RVA: 0x9029070
        public BaseParamsWithPrefab()
        {
        }
    }
}
