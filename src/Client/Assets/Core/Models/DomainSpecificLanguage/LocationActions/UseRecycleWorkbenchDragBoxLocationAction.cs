// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.UseRecycleWorkbenchDragBoxLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class UseRecycleWorkbenchDragBoxLocationAction : DelayLocationAction<DelayLocationActionDescription>
    {
        // PORTED_RVA: 0x45c90e0
        public UseRecycleWorkbenchDragBoxLocationAction(DelayLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x45c9158
        protected override void OnStart()
        {
            Vector3 direction = _target.GetProperty<ActualProperty<Vector3>>("position").Value - _character.Position;
            _character.SetRotation(direction.normalized.RotationVector());
            base.OnStart();
        }

        // PORTED_RVA: 0x45c9394
        protected override void OnDelayComplete()
        {
            IWorkbench workbench = _target.GetProperty<IWorkbench>("workbench");
            TagInventoryCell inputCell = (TagInventoryCell)workbench.InputInventories.InventoryParts[0].Cells[0];
            IInventoryCell dragBoxCell = _character.DragBox.InventoryParts[0].Cells[0];
            if (!dragBoxCell.IsEmpty() && inputCell.IsEmpty() && inputCell.Check(dragBoxCell.Stack))
            {
                workbench.InputInventories.Add(dragBoxCell.Stack);
                dragBoxCell.Clear();
            }
            base.OnDelayComplete();
        }
    }
}
