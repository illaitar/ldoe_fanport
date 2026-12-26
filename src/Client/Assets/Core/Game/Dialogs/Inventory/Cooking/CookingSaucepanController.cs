// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Cooking.CookingSaucepanController
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.Cooking
{
    public class CookingSaucepanController : MonoBehaviour
    {
        [SerializeField]
        private GameObject _saucepan;
        [SerializeField]
        private Animator _saucepanAnimator;

        // PORTED_RVA: 0x51037ec
        private static readonly int Empty = Animator.StringToHash("Empty");
        private static readonly int Process = Animator.StringToHash("Process");

        // PORTED_RVA: 0x51037d4
        public GameObject Saucepan => _saucepan;

        // PORTED_RVA: 0x51037dc
        public Animator SaucepanAnimator => _saucepanAnimator;

        // PORTED_RVA: 0x5101590
        public void UpdateSaucepanState(bool isCooking, bool canConsume)
        {
            _saucepanAnimator.SetTrigger(isCooking ? Process : Empty);
            _saucepan.SetActive(!canConsume);
        }

        // PORTED_RVA: 0x51037e4
        public CookingSaucepanController()
        {
        }
    }
}
