// PORTED_CLASS: Assets.Core.Game.Battle.Location.Cats.KittenPlaygroundViewContainer
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Cats
{
    public class KittenPlaygroundViewContainer : MonoBehaviour
    {
        public GameObject GameObject;
        public Transform Transform;
        public SkinnedMeshRenderer Renderer;
        public Animator Animator;

        // PORTED_RVA: 0x4b7ea94
        private static readonly int MoveSpeedParam = Animator.StringToHash("MoveSpeed");
        public static readonly int StartSitTrigger = Animator.StringToHash("StartSit");
        public static readonly int EndSitTrigger = Animator.StringToHash("EndSit");
        public static readonly int StartSleepTrigger = Animator.StringToHash("StartSleep");
        public static readonly int EndSleepTrigger = Animator.StringToHash("EndSleep");
        public static readonly int StartEatTrigger = Animator.StringToHash("StartEat");
        public static readonly int EndEatTrigger = Animator.StringToHash("EndEat");

        // PORTED_RVA: 0x4b7e980
        public void SetKitten(Transform spawnPoint)
        {
            GameObject.SetActive(true);
            Transform.position = spawnPoint.position;
            Transform.rotation = spawnPoint.rotation;
        }

        // PORTED_RVA: 0x4b7e9f4
        public void SetMoveSpeed(float speed)
        {
            Animator.SetFloat(MoveSpeedParam, speed);
        }

        // PORTED_RVA: 0x4b7ea74
        public void SetTrigger(int triggerHash)
        {
            Animator.SetTrigger(triggerHash);
        }

        // PORTED_RVA: 0x4b7ea8c
        public KittenPlaygroundViewContainer()
        {
        }
    }
}
