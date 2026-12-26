// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Season16.LocalRotationContainer
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Season16
{
    public class LocalRotationContainer : global::UnityEngine.MonoBehaviour
    {
        public global::UnityEngine.Animator Animator;
        public global::UnityEngine.Transform Rotator;
        public float RotationSpeed;

        // PORTED_RVA: 0x4afadc8
        private void Update()
        {
            float moveSpeed = Animator.GetFloat("MoveSpeed");
            if (moveSpeed > 0f)
            {
                Rotator.Rotate(moveSpeed * RotationSpeed, 0f, 0f, global::UnityEngine.Space.Self);
            }
        }

        // PORTED_RVA: 0x4afae54
        public LocalRotationContainer()
        {
        }
    }
}
