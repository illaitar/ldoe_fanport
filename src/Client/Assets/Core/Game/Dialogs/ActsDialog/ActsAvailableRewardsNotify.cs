// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.ActsAvailableRewardsNotify
using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.ActsDialog
{
    public sealed class ActsAvailableRewardsNotify : MonoBehaviour
    {
        [SerializeField]
        private CustomText _amount;
        [SerializeField]
        private StateElementBase _state;

        // PORTED_RVA: 0x52d652c
        public void DrawAvailableRewardsCount(int count)
        {
            _state.State = count > 0 ? 1 : 0;
            _amount.SetText(string.Format("{0}", count));
        }

        // PORTED_RVA: 0x52d7aa4
        public ActsAvailableRewardsNotify()
        {
        }
    }
}
