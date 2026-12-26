// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.DetectDragBoxBehaviourNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.DragBoxObjects;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class DetectDragBoxBehaviourNodeCondition : BehaviourNodeCondition<DetectDragBoxBehaviourNodeConditionDescription>
    {
        // PORTED_RVA: 0x46bc130
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            float radius = _description.Radius;
            if (radius <= 0f)
            {
                return false;
            }

            foreach (DragBoxObjectModel dragBox in location.DragBoxObjects)
            {
                if (dragBox.Taken || _description.IgnoreIds.Contains(dragBox.Id))
                {
                    continue;
                }

                if ((behaviourOwner.Position - dragBox.Position).sqrMagnitude <= radius * radius)
                {
                    if (!_description.CheckPath || location.FindPath(behaviourOwner.Position, dragBox.Position, _description.PathIndent, behaviourOwner.AvatarDescription.AreaMask) != null)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        // PORTED_RVA: 0x46bc504
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46bc508
        public DetectDragBoxBehaviourNodeCondition()
        {
        }
    }
}
