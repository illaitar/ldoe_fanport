// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.UseGeneratorPlacerLocationAction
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
    public class UseGeneratorPlacerLocationAction : DelayLocationAction<UseGeneratorPlacerLocationActionDescription>
    {
        public LocationObjectModel Pallet
        {
            // PORTED_RVA: 0x45c45d8
            get;
        }

        // PORTED_RVA: 0x45c45e0
        public UseGeneratorPlacerLocationAction(UseGeneratorPlacerLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            Pallet = (LocationObjectModel)_target;
        }

        // PORTED_RVA: 0x45c46e0
        protected override void OnStart()
        {
            Vector3 pos = _target.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
            Vector3 charPos = _character.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
            _character.SetRotation((pos - charPos).normalized.RotationVector());
            base.OnStart();
        }

        // PORTED_RVA: 0x45c49e4
        protected override void OnDelayComplete()
        {
            _character.States.Activate("default");
            if (!Description.Interrupted)
            {
                _character.States.Deactivate("busy");
            }
            ResourceComponentDescription resourceComp = Pallet.Description.Components.Get<ResourceComponentDescription>("location_resource");
            IResource locationResource = _context.LocationModel.Resources.Get<IResource>(resourceComp.GetResourceId());
            List<string> associationKeys = _context.References.ContentViews[Pallet.Description.Id].ParamsNode.GetStringList("association_keys");
            IInventoryCell cell = _character.DragBox.InventoryParts[0].Cells[0];
            string stackId = cell.Stack.Id;
            for (int i = 0; i < associationKeys.Count; i++)
            {
                if (associationKeys[i] == stackId)
                {
                    locationResource.SetAmount(i);
                    cell.Clear();
                    _context.LocationModel.SetTrigger(Description.TriggerId, true);
                    break;
                }
            }
        }

        // PORTED_RVA: 0x45c5090
        protected override void Completed()
        {
        }

        // PORTED_RVA: 0x45c5094
        public override void Update(double deltaTime)
        {
            base.Update(deltaTime);
            CallOnUpdate(deltaTime);
        }
    }
}
