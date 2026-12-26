// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.DetectClosestLocationObjectTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Labels;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class DetectClosestLocationObjectTreeNode : BehaviourTreeNode<DetectClosestLocationObjectTreeNodeDescription>
    {
        // PORTED_RVA: 0x4684564
        public DetectClosestLocationObjectTreeNode()
        {
        }

        // PORTED_RVA: 0x4683f30
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            float minSqrDistance = float.MaxValue;
            LocationObjectModel closest = null;

            foreach (ILabel label in _description.LocationObjectIds)
            {
                string id = label.GetLabel(behaviourOwner);
                foreach (LocationObjectModel obj in location.LocationObjects.ForEach(id))
                {
                    if (!obj.HasHealthComponent)
                    {
                        continue;
                    }

                    if (_description.CheckHealthComponent && obj.IsDead)
                    {
                        continue;
                    }

                    float sqrDistance = (obj.Position - behaviourOwner.Position).sqrMagnitude;
                    if (_description.SqrDetectRadius > 0f)
                    {
                        if (sqrDistance <= _description.SqrDetectRadius && sqrDistance < minSqrDistance)
                        {
                            closest = obj;
                            minSqrDistance = sqrDistance;
                        }
                    }
                    else if (sqrDistance < minSqrDistance)
                    {
                        closest = obj;
                        minSqrDistance = sqrDistance;
                    }
                }
            }

            if (closest == null)
            {
                return EBehaviourTreeNodeResult.FAIL;
            }

            behaviourOwner.UseTarget.Item = closest;
            return EBehaviourTreeNodeResult.SUCCESS;
        }
    }
}
