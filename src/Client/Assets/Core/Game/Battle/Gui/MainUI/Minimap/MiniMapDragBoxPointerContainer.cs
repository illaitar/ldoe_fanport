// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Minimap.MiniMapDragBoxPointerContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.UI.State;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Battle.Gui.MainUI.Minimap
{
    public class MiniMapDragBoxPointerContainer : MonoBehaviour
    {
        private const int PointerState = 0;
        private const int AreaState = 1;
        private const int UnknownPointerState = 2;
        private const int UndefinedState = -1;
        private const float UnknownRadius = -1f;

        [Header("Common")]
        [SerializeField]
        private RectTransform _pointerRect;
        [SerializeField]
        private RectTransform _pointerTransform;
        [SerializeField]
        private RectTransform[] _iconRects;
        [SerializeField]
        private Image[] _iconImages;
        [SerializeField]
        private float _angleOffset;
        [SerializeField]
        private StateGroup _rarityStateGroup;

        [Header("Area")]
        [SerializeField]
        private StateGroup _areaStateGroup;
        [SerializeField]
        private float _edgeRadius;
        [SerializeField]
        private float _distanceOffset;

        private Vector2 _appliedPosition;
        private Vector3 _appliedRotation;
        private int _appliedState;
        private float _minimapRadius;

        // PORTED_RVA: 0x4cd1bb8
        public float EdgeRadius => _edgeRadius;

        // PORTED_RVA: 0x4cd1bc0
        public float DistanceOffset => _distanceOffset;

        // PORTED_RVA: 0x4cd1ab8
        public float MinimapRadius
        {
            get
            {
                if (_minimapRadius < 0f)
                {
                    Rect rect = _pointerRect.rect;
                    _minimapRadius = Mathf.Min(rect.width, rect.height) * 0.5f;
                }

                return _minimapRadius;
            }
        }

        // PORTED_RVA: 0x4cd1bc8
        private void OnRectTransformDimensionsChange()
        {
            _minimapRadius = UnknownRadius;
        }

        // PORTED_RVA: 0x4cd13dc
        public void SetIcon(Sprite sprite)
        {
            for (int i = 0; i < _iconImages.Length; i++)
            {
                _iconImages[i].sprite = sprite;
            }
        }

        // PORTED_RVA: 0x4cd1bd4
        public void SetAsArea(bool value)
        {
            SetState(value ? AreaState : PointerState);
        }

        // PORTED_RVA: 0x4cd1c1c
        public void SetAsUnknownPointer()
        {
            SetState(UnknownPointerState);
        }

        // PORTED_RVA: 0x4cd18ac
        public void SetViewState(MiniMapPointerViewState viewState)
        {
            switch (viewState)
            {
                case MiniMapPointerViewState.Pointer:
                    SetState(PointerState);
                    break;
                case MiniMapPointerViewState.Area:
                    SetState(AreaState);
                    break;
                case MiniMapPointerViewState.UnknownPointer:
                    SetState(UnknownPointerState);
                    break;
            }
        }

        // PORTED_RVA: 0x4cd1a34
        public void SetPointerDistance(float distance)
        {
            Vector2 pos = new Vector2(0f, distance);
            if (_appliedPosition != pos)
            {
                _appliedPosition = pos;
                _pointerTransform.anchoredPosition = pos;
            }
        }

        // PORTED_RVA: 0x4cd1914
        public void SetPointerRotation(Vector2 direction)
        {
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + _angleOffset;
            Vector3 rotation = new Vector3(0f, 0f, angle);
            if (_appliedRotation != rotation)
            {
                _appliedRotation = rotation;
                _pointerRect.eulerAngles = rotation;
                for (int i = 0; i < _iconRects.Length; i++)
                {
                    _iconRects[i].localEulerAngles = -rotation;
                }
            }
        }

        // PORTED_RVA: 0x4cd144c
        public void SetRarity(int rarityIndex)
        {
            if (rarityIndex >= 0 && _rarityStateGroup != null)
            {
                _rarityStateGroup.State = rarityIndex;
            }
        }

        // PORTED_RVA: 0x4cd1be8
        private void SetState(int state)
        {
            if (_appliedState != state)
            {
                _appliedState = state;
                _areaStateGroup.State = state;
            }
        }

        // PORTED_RVA: 0x4cd1c24
        public MiniMapDragBoxPointerContainer()
        {
            _appliedPosition = Vector2.negativeInfinity;
            _appliedRotation = Vector3.negativeInfinity;
            _appliedState = UndefinedState;
            _minimapRadius = UnknownRadius;
        }
    }
}
