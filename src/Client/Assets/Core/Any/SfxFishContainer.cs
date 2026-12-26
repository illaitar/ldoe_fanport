// PORTED_CLASS: Assets.Core.Any.SfxFishContainer
using UnityEngine;

namespace Assets.Core.Any
{
    public class SfxFishContainer : MonoBehaviour
    {
        public Collider Collider;
        public Transform Transform;
        public Rigidbody Rigidbody;
        public Animator Animator;
        public Renderer Renderer;
        public bool Jumping = true;

        // PORTED_RVA: 0x5327510
        public SfxFishContainer()
        {
        }
    }
}
