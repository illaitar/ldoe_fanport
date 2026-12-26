// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.RandomRadiusMoveBehaviourTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class RandomRadiusMoveBehaviourTreeNode : BehaviourTreeNode<RandomRadiusMoveBehaviourTreeNodeDescription>
    {
        private AIMovePathLocationAction _action;

        // PORTED_RVA: 0x469c898
        protected override void OnInit()
        {
            _action = null;
        }

        // PORTED_RVA: 0x469c8a4
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            if (!behaviourOwner.States["default"].Activated)
            {
                return _action == null ? EBehaviourTreeNodeResult.FAIL : EBehaviourTreeNodeResult.RUNNING;
            }

            if (_action != null)
            {
                return EBehaviourTreeNodeResult.SUCCESS;
            }

            Quaternion rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
            float distance = Random.Range(0f, _description.Radius);
            Vector3 offset = rotation * Vector3.forward;
            Vector3 position = behaviourOwner.Position;
            float x = position.x + offset.x * distance;
            float z = position.z + offset.z * distance;

            if (location.Description.MinBorderX > 0f)
            {
                x = Mathf.Clamp(x, location.Description.MinBorderX, location.Description.MinBorderX + location.Description.XRange);
                z = Mathf.Clamp(z, location.Description.MinBorderZ, location.Description.MinBorderZ + location.Description.ZRange);
            }

            Vector3[] path = location.FindPath(new Vector3(position.x, 0f, position.z), new Vector3(x, 0f, z), 0.5f, behaviourOwner.AvatarDescription.AreaMask);
            if (path == null)
            {
                return EBehaviourTreeNodeResult.FAIL;
            }

            behaviourOwner.GetProperty<IPrimitiveProperty<Vector3[]>>("path").Value = path;
            MovePathLocationActionDescription descr = player.References.LocationActions.Get<MovePathLocationActionDescription>("move_path");
            _action = new AIMovePathLocationAction(descr, context, behaviourOwner, null, _description.SpeedModifier, _description.AdjustSpeed, false, null);
            location.Actions.AddAction(_action);
            return EBehaviourTreeNodeResult.RUNNING;
        }

        // PORTED_RVA: 0x469cd28
        public RandomRadiusMoveBehaviourTreeNode()
        {
        }
    }
}
