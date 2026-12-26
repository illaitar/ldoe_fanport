// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.RandomPhraseTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class RandomPhraseTreeNode : BehaviourTreeNode<RandomPhraseTreeNodeDescription>
    {
        // PORTED_RVA: 0x469c690
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            string phrase = _description.Phrases[Random.Range(0, _description.Phrases.Count)];
            behaviourOwner.CallPhrase(phrase, _description.Hud, _description.Duration);
            return EBehaviourTreeNodeResult.SUCCESS;
        }

        // PORTED_RVA: 0x469c748
        public RandomPhraseTreeNode()
        {
        }
    }
}
