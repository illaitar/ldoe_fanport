// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.RadiusDetectTargetTreeNode
using Assets.Core.Models.Characters;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public sealed class RadiusDetectTargetTreeNode : DetectTargetTreeNodeBase<RadiusDetectTargetTreeNodeDescription>
    {
        // PORTED_RVA: 0x469bcfc
        protected override bool CheckTarget(CharacterModel possibleTarget, CharacterModel behaviourOwner)
        {
            if (possibleTarget.IsDead || !CheckDistance(possibleTarget, behaviourOwner))
            {
                return false;
            }

            return base.CheckTarget(possibleTarget, behaviourOwner);
        }

        // PORTED_RVA: 0x469bda4
        private bool CheckDistance(CharacterModel target, CharacterModel behaviourOwner)
        {
            return (target.Position - behaviourOwner.Position).sqrMagnitude <= _description.DetectRadius;
        }

        // PORTED_RVA: 0x469be48
        public RadiusDetectTargetTreeNode()
        {
        }
    }
}
