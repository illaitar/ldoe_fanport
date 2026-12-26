// PORTED_CLASS: Assets.Core.Game.Battle.Location.MovingObjects.ArrowController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Location.MovingObjects
{
    public class ArrowController : global::Assets.Core.GameCache.SinglePoolItemController
    {
        public global::Assets.Core.Game.Battle.Location.MovingObjects.ArrowContainer ManContainer;
        public global::Assets.Core.Game.Battle.Location.MovingObjects.ArrowContainer WomanContainer;
        private int _genderIndex;

        // PORTED_RVA: 0x4ac5fb0
        public global::Assets.Core.Game.Battle.Location.MovingObjects.ArrowContainer Container => _genderIndex != 0 ? WomanContainer : ManContainer;

        // PORTED_RVA: 0x4ac5fcc
        public void SetGenderView(int genderIndex)
        {
            _genderIndex = genderIndex;
        }

        // PORTED_RVA: 0x4ac5fd4
        public void ClearPosition()
        {
            Container.Transform.position = new global::UnityEngine.Vector3(0f, -100000f, 0f);
            Container.Transform.rotation = global::UnityEngine.Quaternion.identity;
            StopAllCoroutines();
            Container.FollowObject.ResetFollow(true);
        }

        // PORTED_RVA: 0x4ac60cc
        public void StartMoving(global::UnityEngine.Vector3 startPosition, global::UnityEngine.Vector3 endPosition, float projectileSpeed)
        {
            transform.position = startPosition;
            transform.LookAt(endPosition);
            StopAllCoroutines();
            StartCoroutine(MoveTowardsTargetPosition(endPosition, projectileSpeed));
        }

        // PORTED_RVA: 0x4ac6190
        private global::System.Collections.IEnumerator MoveTowardsTargetPosition(global::UnityEngine.Vector3 endPosition, float projectileSpeed)
        {
            while ((transform.position - endPosition).sqrMagnitude > 0.01f)
            {
                transform.position = global::UnityEngine.Vector3.MoveTowards(transform.position, endPosition, projectileSpeed);
                yield return null;
            }
            ClearPosition();
            Destroy(gameObject, 1f);
        }

        // PORTED_RVA: 0x4ac624c
        public ArrowController()
        {
        }
    }
}
