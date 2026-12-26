// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.DropDragBoxChecker
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class DropDragBoxChecker : LocationObjectCheckerBase
    {
        private readonly HashSet<string> _lockedActivate;

        // PORTED_RVA: 0x6057e84
        public DropDragBoxChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _lockedActivate = descrNode.GetHashSetString("locked_activate");
        }

        // PORTED_RVA: 0x6057f00
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            CharacterModel character = (CharacterModel)owner;
            string targetId = character.UseTarget.Item != null ? character.UseTarget.Item.LocationObjectId : string.Empty;
            if (character.DragBox.InventoryParts[0].Cells[0].IsEmpty())
            {
                return false;
            }
            return string.IsNullOrEmpty(targetId) || !_lockedActivate.Contains(targetId);
        }
    }
}
