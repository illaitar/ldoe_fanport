// PORTED_CLASS: Assets.ContentAddressable.Atlases.UI.UIStableMidImagesOffsetComponent
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;

namespace Assets.ContentAddressable.Atlases.UI
{
    public class UIStableMidImagesOffsetComponent : MonoBehaviour
    {
        private const float BaseOffset = 0.5f;

        [Space]
        public UIStableMidImage[] Images;

        [field: SerializeField]
        [field: Space]
        [field: Range(0f, 1f)]
        public float OffsetX
        {
            // PORTED_RVA: 0x53cd564
            get;
            // PORTED_RVA: 0x53cd56c
            private set;
        } = BaseOffset;

        [field: SerializeField]
        [field: Space]
        [field: Range(0f, 1f)]
        public float OffsetY
        {
            // PORTED_RVA: 0x53cd574
            get;
            // PORTED_RVA: 0x53cd57c
            private set;
        } = BaseOffset;

        // PORTED_RVA: 0x53cd664
        public UIStableMidImagesOffsetComponent()
        {
        }

        // PORTED_RVA: 0x53cd584
        public void SetOffsetX(float offsetX)
        {
            OffsetX = offsetX * 0.5f + BaseOffset;
            OffsetY = BaseOffset;
            UpdateView();
        }

        // PORTED_RVA: 0x53cd5b8
        public void SetOffsetY(float offsetY)
        {
            OffsetX = BaseOffset;
            OffsetY = offsetY * 0.5f + BaseOffset;
            UpdateView();
        }

        // PORTED_RVA: 0x53cd5a0
        public void SetOffset(float offsetX, float offsetY)
        {
            OffsetX = offsetX * 0.5f + BaseOffset;
            OffsetY = offsetY * 0.5f + BaseOffset;
            UpdateView();
        }

        // PORTED_RVA: 0x53cd64c
        public void SetOffsetFromState(float offsetX, float offsetY)
        {
            OffsetX = offsetX;
            OffsetY = offsetY;
            UpdateView();
        }

        // PORTED_RVA: 0x53cd654
        private void OnValidate()
        {
            if (Images != null)
            {
                UpdateView();
            }
        }

        // PORTED_RVA: 0x53cd5d4
        private void UpdateView()
        {
            foreach (UIStableMidImage image in Images)
            {
                image.Offset = new Vector2(OffsetX, OffsetY);
                image.SetVerticesDirty();
            }
        }
    }
}
