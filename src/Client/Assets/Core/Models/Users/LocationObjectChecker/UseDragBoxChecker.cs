// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.UseDragBoxChecker
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DragBoxObjects;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class UseDragBoxChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x606ad68
        public UseDragBoxChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x606ad6c
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            return ((DragBoxObjectModel)target).TakeCheck((CharacterModel)owner);
        }
    }
}
