// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.EmptyThrowItemLocationAction
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class EmptyThrowItemLocationAction : ThrowItemLocationAction
    {
        // PORTED_RVA: 0x45570a8
        public EmptyThrowItemLocationAction(ThrowItemLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x45570b0
        protected override void LookAtTarget()
        {
            if (_context.ManagerModelView.GetQuickButtonDpadModelView(Description.Slot).Speed > 0.1)
            {
                CharacterModel.SetRotation(new Vector3(0f, _quickDpadAngle, 0f));
            }
        }
    }
}
