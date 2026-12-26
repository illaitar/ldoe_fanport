// PORTED_CLASS: Assets.Core.Any.ToxicPuddleController
using System.Collections;
using UnityEngine;

namespace Assets.Core.Any
{
    public class ToxicPuddleController : MonoBehaviour
    {
        [SerializeField]
        private Animator _animator;
        [SerializeField]
        private float _destroyTime;

        // PORTED_RVA: 0x532cfe4
        public void StartSpread()
        {
            _animator.SetTrigger("start");
        }

        // PORTED_RVA: 0x532d038
        public void End()
        {
            _animator.SetTrigger("end");
            StartCoroutine(DestoyRoutine());
        }

        // PORTED_RVA: 0x532d0a4
        private IEnumerator DestoyRoutine()
        {
            yield return new WaitForSeconds(_destroyTime);
            Destroy(gameObject);
        }

        // PORTED_RVA: 0x532d138
        public ToxicPuddleController()
        {
        }
    }
}
