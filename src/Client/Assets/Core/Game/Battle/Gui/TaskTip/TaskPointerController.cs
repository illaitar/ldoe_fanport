// PORTED_CLASS: Assets.Core.Game.Battle.Gui.TaskTip.TaskPointerController
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.TaskTip
{
    public class TaskPointerController : MonoBehaviour
    {
        [SerializeField]
        private SpriteRenderer[] _spriteRenderers;
        [SerializeField]
        private float _yOffSet = 0.2f;
        [SerializeField]
        private Transform _rootTransform;
        [SerializeField]
        private float _zDefaultOffset = 0.2f;
        private Transform _transform;
        private Transform _parentTransform;
        private Vector3 _targetPosition;
        private bool _onBike;
        private float _minHeight = float.MinValue;

        // PORTED_RVA: 0x4c985f4
        private void Awake()
        {
            _transform = transform;
            _onBike = false;
            UpdateZOffset(_zDefaultOffset);
        }

        // PORTED_RVA: 0x4c9605c
        public void SetParent(Transform parentTransform)
        {
            _parentTransform = parentTransform;
            Update();
        }

        // PORTED_RVA: 0x4c962cc
        public void SetTargetPosition(Vector3 position)
        {
            _targetPosition = new Vector3(position.x, 0f, position.z);
            Update();
        }

        // PORTED_RVA: 0x4c98740
        public void SetMinHeight(float minHeight)
        {
            _minHeight = minHeight;
        }

        // PORTED_RVA: 0x4c96078
        public void SetColor(Color32 color)
        {
            for (int i = 0; i < _spriteRenderers.Length; i++)
            {
                _spriteRenderers[i].color = color;
            }
        }

        // PORTED_RVA: 0x4c96484
        public void SetOnBike(bool value, float offset)
        {
            if (_onBike != value)
            {
                _onBike = value;
                UpdateZOffset(value ? offset : _zDefaultOffset);
            }
        }

        // PORTED_RVA: 0x4c98668
        private void Update()
        {
            Vector3 position = _parentTransform.position + _yOffSet * Vector3.up;
            position.y = position.y > _minHeight ? position.y : _minHeight;
            _transform.position = position;
            _transform.rotation = Quaternion.Euler(GetDirectionToTarget().RotationVector());
        }

        // PORTED_RVA: 0x4c98748
        private Vector3 GetDirectionToTarget()
        {
            Vector3 position = _transform.position;
            position.y = 0f;
            return (position - _targetPosition).normalized;
        }

        // PORTED_RVA: 0x4c98628
        private void UpdateZOffset(float offset)
        {
            Vector3 localPosition = _rootTransform.localPosition;
            localPosition.z = offset;
            _rootTransform.localPosition = localPosition;
        }

        // PORTED_RVA: 0x4c98854
        public TaskPointerController()
        {
        }
    }
}
