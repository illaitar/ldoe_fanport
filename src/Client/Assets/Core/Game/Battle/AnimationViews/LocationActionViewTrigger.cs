// PORTED_CLASS: Assets.Core.Game.Battle.AnimationViews.LocationActionViewTrigger
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.AnimationViews
{
    public class LocationActionViewTrigger
    {
        public readonly float Time;
        private global::System.Action _triggerAction;

        // PORTED_RVA: 0x4a4d21c
        public LocationActionViewTrigger(float time, global::System.Action triggerAction)
        {
            Time = time;
            _triggerAction = triggerAction;
        }

        // PORTED_RVA: 0x4a4d25c
        public void Call()
        {
            _triggerAction();
        }
    }
}
