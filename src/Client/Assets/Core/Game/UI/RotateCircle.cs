// PORTED_CLASS: Assets.Core.Game.UI.RotateCircle
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;

namespace Assets.Core.Game.UI
{
    public class RotateCircle : MonoBehaviour
    {
        [SerializeField]
        private float Speed = 60f;
        private RectTransform _circle;

        // PORTED_RVA: 0x47fd934
        private void Awake()
        {
            _circle = (RectTransform)transform;
        }

        // PORTED_RVA: 0x47fd9bc
        private void Update()
        {
            _circle.Rotate(Vector3.forward * Speed * Time.deltaTime);
        }

        // PORTED_RVA: 0x47fda58
        public RotateCircle()
        {
        }
    }
}
