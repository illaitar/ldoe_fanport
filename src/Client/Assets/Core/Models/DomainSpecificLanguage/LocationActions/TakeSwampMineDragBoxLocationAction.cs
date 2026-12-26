// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.TakeSwampMineDragBoxLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Property;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class TakeSwampMineDragBoxLocationAction : DelayLocationAction<TakeSwampMineDragBoxLocationActionDescription>
    {
        private readonly IResource _resource;

        // PORTED_RVA: 0x45b5758
        public TakeSwampMineDragBoxLocationAction(TakeSwampMineDragBoxLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target) : base(description, context, owner, target)
        {
            LocationObjectModel locationObject = (LocationObjectModel)target;
            ResourceComponentDescription component = locationObject.Description.Components.Get<ResourceComponentDescription>("swamp_mine_ore");
            _resource = context.LocationModel.Resources.Get<IResource>(component.GetResourceId());
        }

        // PORTED_RVA: 0x45b5918
        protected override void OnStart()
        {
            Vector3 targetPos = _target.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
            Vector3 direction = (targetPos - _character.Position).normalized;
            _character.SetRotation(direction.RotationVector(), true);
            _character.States.Deactivate("player_stealth");
            base.OnStart();
        }

        // PORTED_RVA: 0x45b5c54
        protected override void OnDelayComplete()
        {
            base.OnDelayComplete();
            InventoryStackDescription descr = _context.References.InventoryStacks[Description.DragBoxId];
            IInventoryStack stack = FactoryManager.Factory.Build<IInventoryStack>(descr.Type, new object[] { Description.DragBoxId, descr, EmptyRaw.Default });
            stack.ChangeAmount(stack.DefaultMaxAmount());

            IInventoryCell cell = _character.DragBox.InventoryParts[0].Cells[0];
            if (!cell.IsEmpty())
            {
                cell.Clear();
            }

            _character.DragBox.Add(stack);
            _resource.SetAmount(4.0);
        }
    }
}
