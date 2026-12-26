// PORTED_CLASS: Assets.Core.Models.LocationEvent.BaseSingleLocationEvent`1
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Models.LocationEvent
{
    public abstract class BaseSingleLocationEvent<T> : LocationEvent<T> where T : SingleLocationEventDescription
    {
        protected double _elapsedTime;
        private bool _over;
        private bool _firstTime = true;

        // PORTED_RVA: 0x7f889ec
        protected BaseSingleLocationEvent(Player player, LocationModel location, T description)
            : base(player, location, description)
        {
        }

        // PORTED_RVA: 0x7f88a04
        protected override void OnActivate()
        {
            _elapsedTime = 0.0;
            _over = false;
        }

        // PORTED_RVA: 0x7f88a10
        public override void Update(double deltaTime)
        {
            _elapsedTime += deltaTime;
            if (!_over && CheckDelay())
            {
                _firstTime = false;
                _elapsedTime -= _description.Delay;
                if (Check())
                {
                    if ((double)Random.Range(0f, 1f) <= _description.Probability.Generate(_player))
                    {
                        _description.Action.Make(_player, _location, _arguments);
                    }
                    _over = true;
                }
            }
        }

        // PORTED_RVA: 0x7f88be8
        private bool CheckDelay()
        {
            if (_elapsedTime < _description.Delay)
            {
                return _firstTime;
            }
            return true;
        }

        protected abstract bool Check();
    }
}
