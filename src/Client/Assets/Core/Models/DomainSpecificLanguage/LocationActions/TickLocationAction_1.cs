// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.TickLocationAction`1
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public abstract class TickLocationAction<T> : LocationActionBase<T>
        where T : TickLocationActionDescription
    {
        protected readonly BattleContext _context;
        protected double _elapsedTime;
        private double _tickTime;

        // PORTED_RVA: 0x7c518c4
        protected TickLocationAction(T description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _context = context;
        }

        // PORTED_RVA: 0x7c518fc
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x7c51900
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x7c51904
        public override void Update(double deltaTime)
        {
            _tickTime += deltaTime;
            _elapsedTime += deltaTime;
            if (CheckComplete())
            {
                Complete();
                return;
            }
            if (_tickTime > Description.TickTime)
            {
                Tick();
                _tickTime = 0d;
            }
            CallOnUpdate(deltaTime);
        }

        // PORTED_RVA: 0x7c519bc
        protected override void Disposed()
        {
        }

        protected abstract void Tick();
        protected abstract bool CheckComplete();
    }
}
