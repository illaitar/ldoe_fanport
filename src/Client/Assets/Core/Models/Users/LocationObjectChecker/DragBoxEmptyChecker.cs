// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.DragBoxEmptyChecker
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class DragBoxEmptyChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x60577b0
        public DragBoxEmptyChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x60577b4
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            if (context.Player.Character == owner)
            {
                return !((CharacterModel)owner).DragBox.IsEmpty();
            }
            return false;
        }
    }
}
