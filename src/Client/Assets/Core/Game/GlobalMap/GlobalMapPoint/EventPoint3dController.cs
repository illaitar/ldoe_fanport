// PORTED_CLASS: Assets.Core.Game.GlobalMap.GlobalMapPoint.EventPoint3dController
using Assets.Core.GameCache;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Game.GlobalMap.GlobalMapPoint
{
    public class EventPoint3dController : SinglePoolItemController
    {
        public ColliderButton ColliderButton;

        [Space]
        [SerializeField]
        private GameObject _marker;

        // PORTED_RVA: 0x4856148
        public virtual void Init(GameManager manager, Vector3 position)
        {
            ManagerInit(manager);
            CachedTransform.position = position;
        }

        // PORTED_RVA: 0x48561a0
        public void SetMarkerActive(bool active)
        {
            if (_marker != null)
            {
                _marker.SetActive(active);
            }
        }

        // PORTED_RVA: 0x4856238
        public EventPoint3dController()
        {
        }
    }
}
