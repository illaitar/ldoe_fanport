// PORTED_CLASS: Assets.Core.Any.UnparentFollower
using UnityEngine;

namespace Assets.Core.Any
{
    public class UnparentFollower : MonoBehaviour
    {
        public Transform FollowTransform;

        // PORTED_RVA: 0x532e4b8
        private void Awake()
        {
            FollowTransform.parent = null;
        }

        // PORTED_RVA: 0x532e4d4
        private void OnEnable()
        {
            if (FollowTransform != null)
            {
                FollowTransform.gameObject.SetActive(true);
            }
        }

        // PORTED_RVA: 0x532e568
        private void OnDisable()
        {
            if (FollowTransform != null)
            {
                FollowTransform.gameObject.SetActive(false);
            }
        }

        // PORTED_RVA: 0x532e5fc
        private void OnDestroy()
        {
            if (FollowTransform != null)
            {
                Destroy(FollowTransform.gameObject);
            }
        }

        // PORTED_RVA: 0x532e6a4
        private void FixedUpdate()
        {
            Vector3 position = FollowTransform.position;
            position.x = transform.position.x;
            position.y = 0f;
            position.z = transform.position.z;
            FollowTransform.position = position;

            float y = transform.rotation.eulerAngles.y;
            Vector3 eulerAngles = FollowTransform.rotation.eulerAngles;
            FollowTransform.rotation = Quaternion.Euler(eulerAngles.x, y, eulerAngles.z);
        }

        // PORTED_RVA: 0x532e7f8
        public UnparentFollower()
        {
        }
    }
}
