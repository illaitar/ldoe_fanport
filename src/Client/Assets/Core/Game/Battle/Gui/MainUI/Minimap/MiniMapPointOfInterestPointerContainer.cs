// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Minimap.MiniMapPointOfInterestPointerContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.UI.State;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.MainUI.Minimap
{
    public class MiniMapPointOfInterestPointerContainer : MonoBehaviour
    {
        public enum StateType
        {
            Undefined = 0,
            Food = 1,
            Details = 2,
            Medic = 3,
            Completed = 4,
            Transport = 5,
        }

        [Header("Common")]
        [SerializeField]
        private RectTransform _pointerRect;
        [SerializeField]
        private RectTransform _iconRect;
        [SerializeField]
        private float _angleOffset;

        [Header("Context Type")]
        [SerializeField]
        private StateGroup _sizeStateGroup;
        [SerializeField]
        private StateGroup _typeStateGroup;

        [Header("Area")]
        [SerializeField]
        private StateGroup _areaTypeStateGroup;
        [SerializeField]
        private float _distanceOffset;

        // PORTED_RVA: 0x4cd3380
        public float DistanceOffset => _distanceOffset;

        // PORTED_RVA: 0x4cd2d34
        public void SetBigSize(bool value)
        {
            _sizeStateGroup.State = value ? 0 : 1;
        }

        // PORTED_RVA: 0x4cd2d18
        public void SetState(StateType stateType)
        {
            _typeStateGroup.State = (int)stateType;
        }

        // PORTED_RVA: 0x4cd3284
        public void SetAsArea(bool value)
        {
            _areaTypeStateGroup.State = value ? 1 : 0;
        }

        // PORTED_RVA: 0x4cd3114
        public void SetPointerRotation(Vector2 direction)
        {
            float angle = Vector2.SignedAngle(Vector2.up, direction) + _angleOffset;
            _pointerRect.eulerAngles = new Vector3(0f, 0f, angle);
            _iconRect.localRotation = Quaternion.Euler(0f, 0f, -angle);
        }

        // PORTED_RVA: 0x4cd3388
        public MiniMapPointOfInterestPointerContainer()
        {
        }
    }
}
