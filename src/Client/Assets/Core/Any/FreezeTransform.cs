// PORTED_CLASS: Assets.Core.Any.FreezeTransform
using UnityEngine;

namespace Assets.Core.Any
{
    public class FreezeTransform : MonoBehaviour
    {
        public Transform Transform;
        [Space]
        public bool FreezePosition;
        public bool FreezeRotation;
        public bool FreezeScale;
        private Vector3 _position;
        private Quaternion _rotation;
        private Vector3 _scale;

        // PORTED_RVA: 0x531be30
        public void Awake()
        {
            _position = Transform.position;
            _rotation = Transform.rotation;
            _scale = Transform.localScale;
        }

        // PORTED_RVA: 0x531be8c
        public void LateUpdate()
        {
            if (FreezePosition)
            {
                Transform.position = _position;
            }
            else
            {
                _position = Transform.position;
            }

            if (FreezeRotation)
            {
                Transform.rotation = _rotation;
            }
            else
            {
                _rotation = Transform.rotation;
            }

            if (FreezeScale)
            {
                Transform.localScale = _scale;
            }
            else
            {
                _scale = Transform.localScale;
            }
        }

        // PORTED_RVA: 0x531bf48
        public FreezeTransform()
        {
        }
    }
}
