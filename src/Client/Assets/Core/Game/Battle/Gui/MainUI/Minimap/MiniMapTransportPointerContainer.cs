// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Minimap.MiniMapTransportPointerContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Battle.Gui.MainUI.Minimap
{
    public class MiniMapTransportPointerContainer : MonoBehaviour
    {
        [Header("Common")]
        [SerializeField]
        private RectTransform _pointerRect;
        [SerializeField]
        private RectTransform _iconRect;
        [SerializeField]
        private float _angleOffset;
        [SerializeField]
        private float _radius;
        [SerializeField]
        private Image _image;

        // PORTED_RVA: 0x4cd41cc
        public float Radius => _radius;

        // PORTED_RVA: 0x4cd3e44
        public void SetPointerRotation(Vector2 direction)
        {
            float angle = Vector2.SignedAngle(Vector2.up, direction) + _angleOffset;
            _pointerRect.eulerAngles = new Vector3(0f, 0f, angle);
            _iconRect.localRotation = Quaternion.Euler(0f, 0f, -angle);
        }

        // PORTED_RVA: 0x4cd3e2c
        public void SetSprite(Sprite sprite)
        {
            _image.sprite = sprite;
        }

        // PORTED_RVA: 0x4cd41d4
        public MiniMapTransportPointerContainer()
        {
        }
    }
}
