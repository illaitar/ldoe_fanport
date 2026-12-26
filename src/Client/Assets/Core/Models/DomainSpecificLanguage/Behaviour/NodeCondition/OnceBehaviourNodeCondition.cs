// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.OnceBehaviourNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class OnceBehaviourNodeCondition : BehaviourNodeCondition<OnceBehaviourNodeConditionDescription>
    {
        private bool _checked;
        private bool _result;
        private IBehaviourNodeCondition _condition;

        // PORTED_RVA: 0x46c4fe4
        protected override void OnInit()
        {
            _checked = false;
            _result = false;
            _condition = _description.Condition.GetNodeCondition();
            _condition.Init(_behaviourContext);
        }

        // PORTED_RVA: 0x46c5128
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            if (!_checked)
            {
                _result = _condition.Check(player, location, behaviourOwner);
                _checked = true;
            }
            return _result;
        }

        // PORTED_RVA: 0x46c521c
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            _condition.Update(dt, player, location, behaviourOwner);
        }

        // PORTED_RVA: 0x46c52f0
        protected override void OnDispose()
        {
            if (_condition != null)
            {
                _condition.Dispose();
                NodeConditionPool.ReleaseNode(_condition);
                _condition = null;
            }
        }

        // PORTED_RVA: 0x46c5488
        public OnceBehaviourNodeCondition()
        {
        }
    }
}
