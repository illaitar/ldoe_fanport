// PORTED_CLASS: Assets.Core.Models.LocationEvent.BasePeriodLocationEvent`1
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Models.LocationEvent
{
    public abstract class BasePeriodLocationEvent<T> : LocationEvent<T> where T : PeriodLocationEventDescription
    {
        private double _elapsedTime;

        // PORTED_RVA: 0x7e6d90c
        protected BasePeriodLocationEvent(Player player, LocationModel location, T description)
            : base(player, location, description)
        {
        }

        // PORTED_RVA: 0x7e6d91c
        protected override void OnActivate()
        {
            _elapsedTime = 0.0;
        }

        // PORTED_RVA: 0x7e6d924
        public override void Update(double deltaTime)
        {
            _elapsedTime += deltaTime;
            double period = _description.Period.Generate(_player);
            if (_elapsedTime > period)
            {
                if ((double)Random.Range(0f, 1f) <= _description.Probability.Generate(_player) && Check())
                {
                    MakeAction();
                }
                _elapsedTime -= period;
            }
        }

        // PORTED_RVA: 0x7e6dad0
        protected virtual void MakeAction()
        {
            _description.Action.Make(_player, _location, _arguments);
        }

        protected abstract bool Check();
    }
}
