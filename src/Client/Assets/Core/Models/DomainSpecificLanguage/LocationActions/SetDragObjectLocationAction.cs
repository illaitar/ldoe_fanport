// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.SetDragObjectLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Property;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class SetDragObjectLocationAction : DelayLocationAction<DelayLocationActionDescription>
    {
        public LocationObjectModel Target
        {
            // PORTED_RVA: 0x459bcfc
            get;
        }

        // PORTED_RVA: 0x459bd04
        public SetDragObjectLocationAction(
            DelayLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            Target = (LocationObjectModel)base._target;
        }

        // PORTED_RVA: 0x459be04
        protected override void OnStart()
        {
            Vector3 direction = (base._target.GetProperty<IPrimitiveProperty<Vector3>>("position").Value - _character.Position).normalized;
            _character.SetRotation(direction.RotationVector(), true);
            base.OnStart();
        }

        // PORTED_RVA: 0x459c108
        protected override void OnDelayComplete()
        {
            base.OnDelayComplete();
            IInventoryCell cell = _character.DragBox.InventoryParts[0].Cells[0];
            string stackId = cell.Stack.Id;
            ResourceComponentDescription resourceComponent = Target.Description.Components.Get<ResourceComponentDescription>("location_resource");
            IResource resource = _context.LocationModel.Resources.Get<IResource>(resourceComponent.GetResourceId());
            List<string> associationKeys = _context.References.ContentViews[Target.Description.Id].ParamsNode.GetStringList("association_keys");
            for (int i = 0; i < associationKeys.Count; i++)
            {
                if (associationKeys[i] == stackId)
                {
                    cell.Clear();
                    resource.SetAmount(i);
                    return;
                }
            }
        }
    }
}
