// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.Core.ActsBuyPremiumChapterItemContainer
using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.ActsDialog.Core
{
    public class ActsBuyPremiumChapterItemContainer : MonoBehaviour
    {
        [SerializeField]
        private Transform _rewardsRoot;
        [SerializeField]
        private StateGroup _state;
        [SerializeField]
        private CustomText _label;
        [SerializeField]
        private CustomText _name;

        // PORTED_RVA: 0x52e92d0
        public Transform RewardsRoot => _rewardsRoot;

        // PORTED_RVA: 0x52e864c
        public void SetState(int state)
        {
            _state.State = state < 1 ? 1 : 0;
        }

        // PORTED_RVA: 0x52e861c
        public void SetLabel(string label)
        {
            _label.text = label;
        }

        // PORTED_RVA: 0x52e8634
        public void SetName(string name)
        {
            _name.text = name;
        }

        // PORTED_RVA: 0x52e92d8
        public ActsBuyPremiumChapterItemContainer()
        {
        }
    }
}
