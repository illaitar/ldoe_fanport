// PORTED_CLASS: UnityEngine.UI.Extensions.VRCursor
namespace UnityEngine.UI.Extensions
{
    [AddComponentMenu("UI/Extensions/VR Cursor")]
    public class VRCursor : MonoBehaviour
    {
        public float xSens;
        public float ySens;
        private Collider currentCollider;

        // PORTED_RVA: 0x9580fd0
        private void Update()
        {
            Vector3 position = default(Vector3);
            position.x = Input.mousePosition.x * xSens;
            position.y = Input.mousePosition.y * ySens - 1f;
            position.z = transform.position.z;
            transform.position = position;
            VRInputModule.cursorPosition = transform.position;
            if (Input.GetMouseButtonDown(0) && (bool)currentCollider)
            {
                VRInputModule.PointerSubmit(currentCollider.gameObject);
            }
        }

        // PORTED_RVA: 0x95812dc
        private void OnTriggerEnter(Collider other)
        {
            VRInputModule.PointerEnter(other.gameObject);
            currentCollider = other;
        }

        // PORTED_RVA: 0x95814e4
        private void OnTriggerExit(Collider other)
        {
            VRInputModule.PointerExit(other.gameObject);
            currentCollider = null;
        }

        // PORTED_RVA: 0x95816c4
        public VRCursor()
        {
        }
    }
}
