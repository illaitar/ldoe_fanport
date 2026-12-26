// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.BlackboardTimerNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Kefir.Blackboard;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class BlackboardTimerNodeCondition : BehaviourNodeCondition<BlackboardTimerNodeConditionDescription>
    {
        private double _elapsedTime;
        private double _targetTime;

        // PORTED_RVA: 0x46bb108
        protected override void OnInit()
        {
            _elapsedTime = 0.0;
            Blackboard blackboard = _behaviourContext.Owner.Blackboard;
            double min = _description.GetMin(blackboard);
            double max = _description.GetMax(blackboard);
            _targetTime = Random.Range((float)min, (float)max);
        }

        // PORTED_RVA: 0x46bb2fc
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            return _elapsedTime >= _targetTime;
        }

        // PORTED_RVA: 0x46bb30c
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            _elapsedTime += dt;
        }

        // PORTED_RVA: 0x46bb31c
        public BlackboardTimerNodeCondition()
        {
        }
    }
}
