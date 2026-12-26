// PORTED_CLASS: Assets.Core.Game.Dialogs.FurnitureSpecializationDialog.FurnitureSpecializationRewardByLvlContainer
using System.Collections.Generic;
using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.FurnitureSpecializationDialog
{
    public class FurnitureSpecializationRewardByLvlContainer : MonoBehaviour
    {
        [SerializeField]
        private CustomText _levelText;
        [SerializeField]
        private CustomText _progressText;
        [SerializeField]
        private StateGroup _state;
        [SerializeField]
        private StateGraphicColor _currentState;
        [SerializeField]
        private List<FurnitureSpecializationRewardController> _rewards;

        // PORTED_RVA: 0x517ab7c
        public List<FurnitureSpecializationRewardController> Rewards => _rewards;

        // PORTED_RVA: 0x517ab84
        public void SetLevelText(string level)
        {
            _levelText.text = level;
        }

        // PORTED_RVA: 0x517ab9c
        public void SetProgressText(string progressText)
        {
            _progressText.text = progressText;
        }

        // PORTED_RVA: 0x517abb4
        public void SetState(int state)
        {
            _state.State = state;
        }

        // PORTED_RVA: 0x517abd0
        public void SetCurrentState(bool isCurrent)
        {
            _currentState.State = isCurrent ? 1 : 0;
        }

        // PORTED_RVA: 0x517abf0
        public FurnitureSpecializationRewardByLvlContainer()
        {
        }
    }
}
