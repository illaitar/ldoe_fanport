// PORTED_CLASS: Assets.Core.Any.AnimatedCorpse
using UnityEngine;

namespace Assets.Core.Any
{
    public class AnimatedCorpse : MonoBehaviour
    {
        public Animator CorpseAnimator;
        public string Animation;
        public int Index;

        // PORTED_RVA: 0x53166f4
        private void Start()
        {
            CorpseAnimator.SetInteger(Animation, Index);
        }

        // PORTED_RVA: 0x5316718
        public AnimatedCorpse()
        {
        }
    }
}
