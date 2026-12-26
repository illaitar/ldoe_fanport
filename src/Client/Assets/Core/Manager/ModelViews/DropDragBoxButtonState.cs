// PORTED_CLASS: Assets.Core.Manager.ModelViews.DropDragBoxButtonState
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Assets.Core.Manager.ModelViews
{
    public class DropDragBoxButtonState : CharacterUseButtonModelStateBase
    {
        private readonly HashSet<string> _lockedActivate;

        // PORTED_RVA: 0x583e650
        public string Icon { get; private set; }

        // PORTED_RVA: 0x583e660
        public DropDragBoxButtonState(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _lockedActivate = descrNode.GetHashSetString("locked_activate");
            Icon = descrNode.GetString("icon", "");
        }

        // PORTED_RVA: 0x583e730
        public override bool Check(BattleContext context, CharacterModel character)
        {
            var locationObjectId = character.UseTarget.Item != null ? character.UseTarget.Item.LocationObjectId : string.Empty;
            if (!character.DragBox.InventoryParts[0].Cells[0].IsEmpty())
            {
                return string.IsNullOrEmpty(locationObjectId) || !_lockedActivate.Contains(locationObjectId);
            }

            return false;
        }
    }
}
