// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.DetectPlayerRadiusTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class DetectPlayerRadiusTreeNode : BehaviourTreeNode<DetectPlayerRadiusTreeNodeDescription>
    {
        private readonly Arguments.Arguments _arguments = new Arguments.Arguments();

        // PORTED_RVA: 0x4684ddc
        public DetectPlayerRadiusTreeNode()
        {
        }

        // PORTED_RVA: 0x4684b00
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            CharacterModel playerCharacter = player.Character;
            if (playerCharacter.IsDead || !CheckDistance(playerCharacter, behaviourOwner))
            {
                return EBehaviourTreeNodeResult.FAIL;
            }

            _arguments.Set("source", behaviourOwner);
            _arguments.Set("target", playerCharacter);
            if (!_description.DetectRequirement.Check(playerCharacter, _arguments))
            {
                return EBehaviourTreeNodeResult.FAIL;
            }

            behaviourOwner.SetPlayerTarget();
            return EBehaviourTreeNodeResult.SUCCESS;
        }

        // PORTED_RVA: 0x4684cdc
        private bool CheckDistance(CharacterModel player, CharacterModel behaviourOwner)
        {
            return (player.Position - behaviourOwner.Position).sqrMagnitude <= _description.SqrRadius;
        }

        // PORTED_RVA: 0x4684d80
        protected override void OnDispose()
        {
            base.OnDispose();
            _arguments.Clear();
        }
    }
}
