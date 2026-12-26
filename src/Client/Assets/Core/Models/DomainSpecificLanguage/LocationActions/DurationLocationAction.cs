// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.DurationLocationAction
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class DurationLocationAction : LocationActionBase<DurationLocationActionDescription>
    {
        public float Timer
        {
            // PORTED_RVA: 0x4555ba8
            get;
            // PORTED_RVA: 0x4555bb0
            private set;
        }

        // PORTED_RVA: 0x4555bb8
        public DurationLocationAction(DurationLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x4555c30
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x4555c34
        protected override void OnStart()
        {
            Timer = Description.Duration;
        }

        // PORTED_RVA: 0x4555c80
        public override void Update(double deltaTime)
        {
            CallOnUpdate(deltaTime);
            Timer -= (float)deltaTime;
            if (Timer <= 0f)
            {
                Complete();
            }
        }

        // PORTED_RVA: 0x4555d20
        protected override void Disposed()
        {
        }
    }
}
