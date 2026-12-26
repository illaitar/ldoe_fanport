// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.SpeedLimitContainer
using Assets.Core.Game.UI.State;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons
{
    public class SpeedLimitContainer : PushButtonContainer
    {
        [SerializeField]
        private StateElementBase _speedLimit;

        [field: SerializeField]
        // PORTED_RVA: 0x4d0ae44
        // PORTED_RVA: 0x4d0ae4c
        public float FillButtonTime { get; private set; }

        // PORTED_RVA: 0x4d0ae54
        public void ActivateSpeedLimit()
        {
            _speedLimit.State = 0;
        }

        // PORTED_RVA: 0x4d0ae74
        public void DeactivateSpeedLimit()
        {
            _speedLimit.State = 1;
        }

        // PORTED_RVA: 0x4d0ae94
        public SpeedLimitContainer()
        {
        }
    }
}
