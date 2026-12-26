// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.TakeDragBoxChestLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.LootObjects;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class TakeDragBoxChestLocationAction : DelayLocationAction<DelayLocationActionDescription>
    {
        // PORTED_RVA: 0x45b4050
        public TakeDragBoxChestLocationAction(DelayLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target) : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x45b40c8
        protected override void OnStart()
        {
            Vector3 targetPos = _target.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
            Vector3 direction = (targetPos - _character.Position).normalized;
            _character.SetRotation(direction.RotationVector(), true);
            _character.States.Deactivate("player_stealth");
            base.OnStart();
        }

        // PORTED_RVA: 0x45b4404
        protected override void OnDelayComplete()
        {
            base.OnDelayComplete();
            LootObjectModel lootObject = (LootObjectModel)_target;
            IInventoryCell sourceCell = lootObject.Inventories.InventoryParts[0].Cells[0];
            IInventoryCell dragBoxCell = _character.DragBox.InventoryParts[0].Cells[0];
            if (!sourceCell.IsEmpty() && dragBoxCell.IsEmpty() && dragBoxCell.Check(sourceCell.Stack))
            {
                _character.DragBox.Add(sourceCell.Stack);
                sourceCell.Clear();
            }
        }
    }
}
