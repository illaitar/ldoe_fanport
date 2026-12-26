// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Season18.BezierMovementContainer
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Season18
{
    public class BezierMovementContainer : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILyingObjectTriggerContainer
    {
        public global::UnityEngine.Transform Transform;
        public global::UnityEngine.Transform[] Points;
        public float MovementSpeed;
        public float RotationSpeed;
        public global::UnityEngine.Vector3 UpwardsVector;
        private bool Initiated;
        private int CurrentPoint;

        // PORTED_RVA: 0x4afa380
        public void InitTrigger(bool state)
        {
            if (state && !Initiated)
            {
                Transform.gameObject.SetActive(true);
                StartCoroutine(MoveToPoint());
                Initiated = true;
            }
        }

        // PORTED_RVA: 0x4afa454
        public void UpdateTrigger(bool state)
        {
            if (state && !Initiated)
            {
                Transform.gameObject.SetActive(true);
                StartCoroutine(MoveToPoint());
                Initiated = true;
            }
        }

        // PORTED_RVA: 0x4afa3e8
        private global::System.Collections.IEnumerator MoveToPoint()
        {
            bool moving = true;
            while (moving)
            {
                global::UnityEngine.Vector3 startPos = Transform.position;
                float t = 0f;
                do
                {
                    t += global::UnityEngine.Time.deltaTime * MovementSpeed;
                    global::UnityEngine.Vector3 p1 = Points[CurrentPoint].position;
                    global::UnityEngine.Vector3 p2 = Points[CurrentPoint + 1].position;
                    float oneMinusT = 1f - t;
                    global::UnityEngine.Vector3 target = oneMinusT * oneMinusT * startPos + 2f * t * oneMinusT * p1 + t * t * p2;
                    RotateTo(target);
                    Transform.position = target;
                    yield return new global::UnityEngine.WaitForEndOfFrame();
                }
                while (t <= 1f);
                if (CurrentPoint + 2 > Points.Length - 2)
                {
                    moving = false;
                    gameObject.SetActive(false);
                }
                else
                {
                    CurrentPoint += 2;
                }
                yield return null;
            }
        }

        // PORTED_RVA: 0x4afa4e4
        private void RotateTo(global::UnityEngine.Vector3 Target)
        {
            global::UnityEngine.Vector3 direction = Target - Transform.position;
            if (direction != global::UnityEngine.Vector3.zero)
            {
                global::UnityEngine.Quaternion targetRotation = global::UnityEngine.Quaternion.LookRotation(direction, UpwardsVector);
                Transform.rotation = global::UnityEngine.Quaternion.Slerp(Transform.rotation, targetRotation, global::UnityEngine.Time.deltaTime * RotationSpeed);
            }
        }

        // PORTED_RVA: 0x4afa650
        public BezierMovementContainer()
        {
            RotationSpeed = 100f;
            CurrentPoint = 1;
        }
    }
}
