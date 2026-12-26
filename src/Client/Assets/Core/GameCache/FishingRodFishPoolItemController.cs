// PORTED_CLASS: Assets.Core.GameCache.FishingRodFishPoolItemController
using UnityEngine;

namespace Assets.Core.GameCache
{
    public class FishingRodFishPoolItemController : PoolItemController
    {
        public Animator fishAnimator;
        private Transform _startParentTransform;
        private Vector3 _startPosition;

        // PORTED_RVA: 0x5b529a8
        public void Init()
        {
            Transform transform = base.transform;
            _startParentTransform = transform.parent;
            _startPosition = transform.position;
        }

        // PORTED_RVA: 0x5b52a00
        public override void Dispose()
        {
            Transform transform = base.transform;
            transform.SetParent(_startParentTransform);
            transform.position = _startPosition;
            base.Dispose();
        }

        // PORTED_RVA: 0x5b52a50
        public FishingRodFishPoolItemController()
        {
        }
    }
}
