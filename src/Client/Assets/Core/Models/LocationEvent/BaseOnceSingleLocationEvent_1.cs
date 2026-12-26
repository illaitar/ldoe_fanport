// PORTED_CLASS: Assets.Core.Models.LocationEvent.BaseOnceSingleLocationEvent`1
using Assets.Core.Models.LocationEvent;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Models.LocationEvent
{
    public abstract class BaseOnceSingleLocationEvent<T> : LocationEvent<T> where T : SingleLocationEventDescription
    {
        private double _elapsedTime;
        private bool _over;

        // PORTED_RVA: 0x7e6d598
        protected BaseOnceSingleLocationEvent(Player player, LocationModel location, T description)
            : base(player, location, description)
        {
        }

        // PORTED_RVA: 0x7e6d5a8
        protected override void OnActivate()
        {
            _elapsedTime = 0.0;
            _over = false;
        }

        // PORTED_RVA: 0x7e6d5b4
        public override void Update(double deltaTime)
        {
            _elapsedTime += deltaTime;
            if (!_over && _elapsedTime > _description.Delay)
            {
                _elapsedTime -= _description.Delay;
                if (Check() && (double)Random.Range(0f, 1f) <= _description.Probability.Generate(_player))
                {
                    _description.Action.Make(_player, _location, _arguments);
                }
                _over = true;
            }
        }

        protected abstract bool Check();
    }
}
