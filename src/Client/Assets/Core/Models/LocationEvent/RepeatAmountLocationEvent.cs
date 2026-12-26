// PORTED_CLASS: Assets.Core.Models.LocationEvent.RepeatAmountLocationEvent
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Models.LocationEvent
{
    public class RepeatAmountLocationEvent : BaseSingleLocationEvent<RepeatAmountLocationEventDescription>
    {
        private double _count;

        // PORTED_RVA: 0x5ce99e0
        public RepeatAmountLocationEvent(Player player, LocationModel location, RepeatAmountLocationEventDescription description)
            : base(player, location, description)
        {
        }

        // PORTED_RVA: 0x5ce9a50
        protected override void OnActivate()
        {
            _count = 0.0;
        }

        // PORTED_RVA: 0x5ce9a58
        public override void Update(double deltaTime)
        {
            _elapsedTime += deltaTime;
            if (_elapsedTime > _description.Delay && _count < _description.Amount.Generate(_player))
            {
                _elapsedTime -= _description.Delay;
                if (Check() && (double)Random.Range(0f, 1f) <= _description.Probability.Generate(_player))
                {
                    _description.Action.Make(_player, _location);
                    _count += 1.0;
                }
            }
            else
            {
                _count = _description.Amount.Generate(_player);
            }
        }

        // PORTED_RVA: 0x5ce9d18
        protected override bool Check()
        {
            return _description.PlayerRequirement.Check(_player) && _description.LocationRequirement.Check(_location);
        }
    }
}
