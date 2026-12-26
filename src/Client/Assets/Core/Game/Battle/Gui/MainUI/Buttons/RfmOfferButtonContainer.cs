// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.RfmOfferButtonContainer
using Extensions;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons.Settings;
using Assets.Core.Game.UI.State;
using TMPro;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons
{
    public class RfmOfferButtonContainer : PushButtonContainer
    {
        public StateImage TimerStateImage;
        public StateGroup RfmAnimationState;
        public CustomText RfmNotifyCount;
        public SettingsNotifyContainer RfmNotifyContainer;

        // PORTED_RVA: 0x4d089c0
        public void UpdateAnimationState(int state)
        {
            RfmAnimationState.State = state;
        }

        // PORTED_RVA: 0x4d089dc
        public void SetCount(int count)
        {
            RfmNotifyCount.text = count.ToString();
        }

        // PORTED_RVA: 0x4d08a1c
        public void UpdateNotifyGO(bool value)
        {
            RfmNotifyContainer.NotifyGo.SetSafeActive(value);
        }

        // PORTED_RVA: 0x4d08a3c
        public RfmOfferButtonContainer()
        {
        }
    }
}
