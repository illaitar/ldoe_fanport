// PORTED_CLASS: Com.ForbiddenByte.OSA.AdditionalComponents.OSAPercentageContentPaddingSetter

using UnityEngine;
using Com.ForbiddenByte.OSA.Core;

namespace Com.ForbiddenByte.OSA.AdditionalComponents
{
    public class OSAPercentageContentPaddingSetter : MonoBehaviour
    {
        [SerializeField]
        [Range(0f, 1f)]
        [Tooltip("0 = none, .5f = half of the viewport, 1f = the entire viewport's size will be used for padding")]
        private float _PaddingStartPercent = 0.5f;

        [SerializeField]
        [Range(0f, 1f)]
        [Tooltip("Same rules as for PaddingStartPercent")]
        private float _PaddingEndPercent = 0.5f;

        [SerializeField]
        [Range(0f, 1f)]
        [Tooltip("After setting the padding, how much will this item approach the viewport's edge based on its size?. 0=none, i.e. full padding. 1=a distance equal to its size. \nFor example, a 0.5 value could be used along with PaddingStartPercent and PaddingEndPercent also set to 0.5, resulting in first/last items arriving exactly in the middle when you scroll in the extremities.\nItemSizeCustomSource must also be set for this to be accurate. Otherwise, OSA.Parameters.DefaultItemSize will be used")]
        private float _FirstLastItemsInsidePercent = 0.5f;

        [SerializeField]
        [Tooltip("This object's width or height will be used to calculate the most accurate position to satisfy the FirstLastItemsInsidePercent property")]
        private RectTransform _ItemSizeCustomSource;

        private IOSA _IOSA;
        private bool _UseDefaultItemSize;
        private bool _IsHorizontal;

        // PORTED_RVA: 0x9034c84
        private void Awake()
        {
            enabled = false;
            _IOSA = GetComponent(typeof(IOSA)) as IOSA;
            if (_IOSA == null)
            {
                Debug.Log(typeof(OSAPercentageContentPaddingSetter).Name + " needs to be attached to a game object containing an OSA component");
                return;
            }

            if (_IOSA.IsInitialized)
            {
                Debug.Log(typeof(OSAPercentageContentPaddingSetter).Name + " needs the OSA component to not be initialized before it");
                return;
            }

            BaseParams baseParams = _IOSA.BaseParameters;
            _UseDefaultItemSize = _ItemSizeCustomSource == null;
            _IsHorizontal = _IOSA.BaseParameters.Orientation == BaseParams.OrientationEnum.HORIZONTAL;
            _IOSA.ScrollViewSizeChanged += OnScrollViewSizeChanged;
            baseParams.PrepareForInit(true);
            baseParams.InitIfNeeded(_IOSA);
            UpdatePadding();
        }

        // PORTED_RVA: 0x90350d4
        private void OnScrollViewSizeChanged()
        {
            if (!_IOSA.IsInitialized)
            {
                Debug.LogError(typeof(OSAPercentageContentPaddingSetter).Name + ".OnScrollViewSizeChanged() called, but OSA not initialized. This shouldn't happen if implemented correctly");
                return;
            }

            _IOSA.BaseParameters.PrepareForInit(false);
            _IOSA.BaseParameters.InitIfNeeded(_IOSA);
            UpdatePadding();
        }

        // PORTED_RVA: 0x90350c4
        private void UpdatePadding()
        {
            if (_UseDefaultItemSize)
                SetPaddingFromDefaultItemSize();
            else
                SetPaddingFromCustomItemSource();
        }

        // PORTED_RVA: 0x90353f8
        private void SetPaddingFromCustomItemSource()
        {
            SetPaddingWith(GetVPSize(), GetSourceItemSize());
        }

        // PORTED_RVA: 0x903532c
        private void SetPaddingFromDefaultItemSize()
        {
            SetPaddingWith(GetVPSize(), _IOSA.BaseParameters.DefaultItemSize);
        }

        // PORTED_RVA: 0x90355a8
        private void SetPaddingWith(float vpSize, float itemSizeToUse)
        {
            BaseParams baseParams = _IOSA.BaseParameters;
            RectOffset padding = baseParams.ContentPadding;
            float offset = _FirstLastItemsInsidePercent * itemSizeToUse;
            int startPad = (int)(_PaddingStartPercent * vpSize - offset + 0.5f);
            int endPad = (int)(_PaddingEndPercent * vpSize - offset + 0.5f);
            if (baseParams.Orientation == BaseParams.OrientationEnum.HORIZONTAL)
            {
                padding.left = startPad;
                padding.right = endPad;
            }
            else
            {
                padding.top = startPad;
                padding.bottom = endPad;
            }
        }

        // PORTED_RVA: 0x9035528
        private float GetSourceItemSize()
        {
            Rect rect = _ItemSizeCustomSource.rect;
            return _IsHorizontal ? rect.width : rect.height;
        }

        // PORTED_RVA: 0x903542c
        private float GetVPSize()
        {
            Rect rect = _IOSA.BaseParameters.Viewport.rect;
            return _IsHorizontal ? rect.width : rect.height;
        }

        // PORTED_RVA: 0x9035708
        public OSAPercentageContentPaddingSetter()
        {
        }
    }
}
