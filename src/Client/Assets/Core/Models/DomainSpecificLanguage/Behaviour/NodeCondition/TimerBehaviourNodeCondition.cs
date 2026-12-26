// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.TimerBehaviourNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class TimerBehaviourNodeCondition : BehaviourNodeCondition<TimerBehaviourNodeConditionDescription>
    {
        private double _elapsedTime;
        private double _targetTime;

        // PORTED_RVA: 0x46caf8c
        protected override void OnInit()
        {
            _elapsedTime = 0.0;
            _targetTime = Random.Range(_description.TimeRange[0], _description.TimeRange[1]);
        }

        // PORTED_RVA: 0x46cb028
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            return _elapsedTime >= _targetTime;
        }

        // PORTED_RVA: 0x46cb038
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            _elapsedTime += dt;
        }

        // PORTED_RVA: 0x46cb048
        public TimerBehaviourNodeCondition()
        {
        }
    }
}
