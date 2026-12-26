// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.FollowLocationObjectTargetBehaviourTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;
using UnityEngine.AI;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class FollowLocationObjectTargetBehaviourTreeNode : FollowTargetBehaviourTreeNodeBase<FollowLocationObjectTargetBehaviourTreeNodeDescription>
    {
        // PORTED_RVA: 0x468abb4
        protected override LocationObjectModel GetTarget(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            return behaviourOwner.UseTarget.Item as LocationObjectModel;
        }

        // PORTED_RVA: 0x468ac4c
        protected override Vector3 GetTargetPosition(CharacterModel behaviourOwner, LocationObjectModel target, Vector3 sourcePosition)
        {
            Vector3 position;
            if (target.TryGetProperty("follow_target_transform", out IPrimitiveProperty<Transform> transformProp))
            {
                position = transformProp.Value.position;
            }
            else
            {
                position = target.Position;
            }

            if (target.TryGetProperty("runtime_diameter", out IPrimitiveProperty<float> diameterProp))
            {
                if (NavMesh.SamplePosition(position, out NavMeshHit hit, diameterProp.Value, behaviourOwner.AvatarDescription.AreaMask))
                {
                    return hit.position;
                }
            }

            return position;
        }

        // PORTED_RVA: 0x468ae8c
        public FollowLocationObjectTargetBehaviourTreeNode()
        {
        }
    }
}
