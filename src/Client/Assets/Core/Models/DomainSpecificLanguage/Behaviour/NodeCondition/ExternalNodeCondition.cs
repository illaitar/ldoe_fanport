// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.ExternalNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Client.Models.References;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class ExternalNodeCondition : BehaviourNodeCondition<ExternalNodeConditionDescription>
    {
        private IBehaviourNodeCondition _condition;

        // PORTED_RVA: 0x46bfd2c
        protected override void OnInit()
        {
            _condition = References.Instance.BehaviourTreeConditions[_description.Condition].BehaviourNodeConditionDescription.GetNodeCondition();
            _condition.Init(_behaviourContext);
        }

        // PORTED_RVA: 0x46bff8c
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            return _condition.Check(player, location, behaviourOwner);
        }

        // PORTED_RVA: 0x46c0050
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            _condition.Update(dt, player, location, behaviourOwner);
        }

        // PORTED_RVA: 0x46c0124
        protected override void OnDispose()
        {
            _condition.Dispose();
            _condition.Description.ReleaseNodeCondition(_condition);
            _condition = null;
        }

        // PORTED_RVA: 0x46c02bc
        public ExternalNodeCondition()
        {
        }
    }
}
