// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.LyingObjectChecker
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class LyingObjectChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x605d6c8
        public LyingObjectChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x605d6cc
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            CharacterModel character = (CharacterModel)owner;
            if (character.WeaponCell.IsEmpty())
            {
                return true;
            }
            if (character.Inventories.OccupiedCellsCount() < character.Inventories.CellsCount())
            {
                return true;
            }
            reasoner.AddReason(100, "inventory_is_full");
            return false;
        }
    }
}
