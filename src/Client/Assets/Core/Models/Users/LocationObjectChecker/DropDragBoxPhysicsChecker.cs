// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.DropDragBoxPhysicsChecker
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class DropDragBoxPhysicsChecker : PlacingObjectsPhysicsBaseChecker
    {
        // PORTED_RVA: 0x605820c
        public DropDragBoxPhysicsChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x60582e0
        protected override Vector3 GetPlaceableObjectSize(BattleContext context, CharacterModel character)
        {
            string id = character.DragBox.InventoryParts[0].Cells[0].Stack.Id;
            return context.References.DragBoxObjectViews[id].Size;
        }
    }
}
