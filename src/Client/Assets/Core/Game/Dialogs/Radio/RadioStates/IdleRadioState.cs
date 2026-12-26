// PORTED_CLASS: Assets.Core.Game.Dialogs.Radio.RadioStates.IdleRadioState
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Radio.RadioStates
{
    public class IdleRadioState : RadioState
    {
        // PORTED_RVA: 0x4ed3344
        public override void Refresh()
        {
            _isAvailable = false;
        }

        // PORTED_RVA: 0x4ed334c
        public override bool Check(float value)
        {
            return true;
        }

        // PORTED_RVA: 0x4ece5cc
        public IdleRadioState()
        {
        }
    }
}
