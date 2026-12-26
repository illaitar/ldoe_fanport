// PORTED_CLASS: Assets.Core.Manager.ModelViews.UseSiegeButtonModelState
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Assets.Core.Manager.ModelViews
{
    public class UseSiegeButtonModelState : UseTargetButtonModelState
    {
        private readonly HashSet<string> _siegeObjects;

        // PORTED_RVA: 0x5856988
        public UseSiegeButtonModelState(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            _siegeObjects = descrNode.GetHashSetString("siege_objects");
        }

        // PORTED_RVA: 0x5856a10
        public override bool Check(BattleContext context, CharacterModel character)
        {
            return CheckTarget(context, character.UseTarget.Item);
        }

        // PORTED_RVA: 0x5849ed4
        public bool CheckTarget(BattleContext context, ILocationObject target)
        {
            if (target != null && _siegeObjects.Contains(target.LocationObjectId))
            {
                return context.LocationModel.CheckTrigger("siege");
            }
            return false;
        }
    }
}
