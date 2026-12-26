// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.ResultSuccessNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class ResultSuccessNodeCondition : BehaviourNodeCondition<ResultSuccessNodeConditionDescription>
    {
        // PORTED_RVA: 0x46c79a4
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            return _behaviourContext.BehaviourResult == EBehaviourTreeNodeResult.SUCCESS;
        }

        // PORTED_RVA: 0x46c7a54
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46c7a58
        public ResultSuccessNodeCondition()
        {
        }
    }
}
