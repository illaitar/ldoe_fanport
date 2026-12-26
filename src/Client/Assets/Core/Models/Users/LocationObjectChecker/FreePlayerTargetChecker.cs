// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.FreePlayerTargetChecker
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public sealed class FreePlayerTargetChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x6059fbc
        public FreePlayerTargetChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6059fc0
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            CharacterModel character = context.Player.Character;
            if (character.EnemyTarget.Item != null)
            {
                return false;
            }
            if (character.UseTarget.Item == null || character.UseTarget.Item == target)
            {
                return true;
            }
            return GetUsePriority(context, target) > GetUsePriority(context, character.UseTarget.Item);
        }

        // PORTED_RVA: 0x605a07c
        private static float GetUsePriority(BattleContext context, ILocationObject locationObject)
        {
            if (context.References.LocationObjectDescriptions.TryGetValue(locationObject.LocationObjectId, out LocationObjectDescription description))
            {
                return description.UsePriority;
            }
            return 1f;
        }
    }
}
