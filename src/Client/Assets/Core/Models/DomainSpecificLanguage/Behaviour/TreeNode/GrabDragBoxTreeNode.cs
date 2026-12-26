// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.GrabDragBoxTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.DragBoxObjects;
using Assets.Core.Models.State;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class GrabDragBoxTreeNode : BehaviourTreeNode<GrabDragBoxNodeDescription>
    {
        // PORTED_RVA: 0x468d160
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            IState defaultState = behaviourOwner.States["default"];
            if (behaviourOwner.States["heavyload"].Activated)
            {
                return EBehaviourTreeNodeResult.RUNNING;
            }

            if (!defaultState.Activated)
            {
                return EBehaviourTreeNodeResult.RUNNING;
            }

            float minSqrDist = float.MaxValue;
            DragBoxObjectModel bestBox = null;
            foreach (DragBoxObjectModel box in location.DragBoxObjects)
            {
                if (!box.Taken && box.TakeCheck(behaviourOwner))
                {
                    if (!string.IsNullOrEmpty(_description.DragBox) && box.Id != _description.DragBox)
                    {
                        continue;
                    }

                    if (_description.IgnoreIds.Contains(box.Id))
                    {
                        continue;
                    }

                    float sqrDist = (behaviourOwner.Position - box.Position).sqrMagnitude;
                    if (sqrDist < minSqrDist)
                    {
                        minSqrDist = sqrDist;
                        bestBox = box;
                    }
                }
            }

            if (bestBox == null)
            {
                return EBehaviourTreeNodeResult.FAIL;
            }

            bestBox.CallUse(behaviourOwner);
            return EBehaviourTreeNodeResult.SUCCESS;
        }

        // PORTED_RVA: 0x468d748
        public GrabDragBoxTreeNode()
        {
        }
    }
}
