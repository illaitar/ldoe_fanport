// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.NotBehaviourNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class NotBehaviourNodeCondition : BehaviourNodeCondition<NotBehaviourNodeConditionDescription>
    {
        private IBehaviourNodeCondition _condition;

        // PORTED_RVA: 0x46c4ac0
        protected override void OnInit()
        {
            _condition = _description.Condition.GetNodeCondition();
            _condition.Init(_behaviourContext);
        }

        // PORTED_RVA: 0x46c4c00
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            return !_condition.Check(player, location, behaviourOwner);
        }

        // PORTED_RVA: 0x46c4cd0
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            _condition.Update(dt, player, location, behaviourOwner);
        }

        // PORTED_RVA: 0x46c4da4
        protected override void OnDispose()
        {
            if (_condition != null)
            {
                _condition.Dispose();
                NodeConditionPool.ReleaseNode(_condition);
                _condition = null;
            }
        }

        // PORTED_RVA: 0x46c4f3c
        public NotBehaviourNodeCondition()
        {
        }
    }
}
