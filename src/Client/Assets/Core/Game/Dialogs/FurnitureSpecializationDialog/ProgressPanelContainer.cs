// PORTED_CLASS: Assets.Core.Game.Dialogs.FurnitureSpecializationDialog.ProgressPanelContainer
using System.Collections.Generic;
using Assets.Core.Game.UI.State;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.FurnitureSpecializationDialog
{
    public class ProgressPanelContainer : MonoBehaviour
    {
        [SerializeField]
        private Button _rewardsButton;
        [SerializeField]
        private StateGroup _state;
        [Space]
        [SerializeField]
        private List<FurnitureSpecializationConditionController> _conditions;
        [Space]
        [SerializeField]
        private List<FurnitureSpecializationRewardController> _rewards;

        // PORTED_RVA: 0x517c854
        public Button RewardsButton => _rewardsButton;

        // PORTED_RVA: 0x517c85c
        public List<FurnitureSpecializationConditionController> Conditions => _conditions;

        // PORTED_RVA: 0x517c864
        public List<FurnitureSpecializationRewardController> Rewards => _rewards;

        // PORTED_RVA: 0x517c4a0
        public void SetState(int state)
        {
            _state.State = state;
        }

        // PORTED_RVA: 0x517c86c
        public ProgressPanelContainer()
        {
        }
    }
}
