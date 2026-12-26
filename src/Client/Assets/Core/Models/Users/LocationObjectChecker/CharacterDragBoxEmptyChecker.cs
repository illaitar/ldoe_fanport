// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.CharacterDragBoxEmptyChecker
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class CharacterDragBoxEmptyChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x6055198
        public CharacterDragBoxEmptyChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x605519c
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            return ((CharacterModel)owner).DragBox.IsEmpty();
        }
    }
}
