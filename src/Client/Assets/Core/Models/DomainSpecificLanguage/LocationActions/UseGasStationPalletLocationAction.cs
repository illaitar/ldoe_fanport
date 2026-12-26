// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.UseGasStationPalletLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using System.Globalization;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class UseGasStationPalletLocationAction : DelayLocationAction<DelayLocationActionDescription>
    {
        public int Increment
        {
            // PORTED_RVA: 0x45c3a20
            get;
            // PORTED_RVA: 0x45c3a28
            private set;
        }

        public LocationObjectModel Pallet
        {
            // PORTED_RVA: 0x45c3a30
            get;
        }

        // PORTED_RVA: 0x45c3a38
        public UseGasStationPalletLocationAction(DelayLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            Pallet = (LocationObjectModel)_target;
        }

        // PORTED_RVA: 0x45c3b38
        protected override void OnStart()
        {
            UnityEngine.Vector3 pos = _target.GetProperty<global::Assets.Core.Models.Property.IPrimitiveProperty<UnityEngine.Vector3>>("position").Value;
            UnityEngine.Vector3 charPos = _character.GetProperty<global::Assets.Core.Models.Property.IPrimitiveProperty<UnityEngine.Vector3>>("position").Value;
            _character.SetRotation((pos - charPos).normalized.RotationVector());
            base.OnStart();
        }

        // PORTED_RVA: 0x45c3e3c
        protected override void OnDelayComplete()
        {
            base.OnDelayComplete();
            IInventoryCell cell = _character.DragBox.InventoryParts[0].Cells[0];
            string stackId = cell.Stack.Id;
            ResourceComponentDescription resourceComp = Pallet.Description.Components.Get<ResourceComponentDescription>("location_resource");
            IResource locationResource = _context.LocationModel.Resources.Get<IResource>(resourceComp.GetResourceId());
            List<string> associationKeys = _context.References.ContentViews[Pallet.Description.Id].ParamsNode.GetStringList("association_keys");
            TransportModel motorcycle = _context.Player.Get<TransportModel>("motorcycle");
            for (int i = 0; i < associationKeys.Count; i++)
            {
                if (associationKeys[i] == stackId)
                {
                    Increment = (int)_context.References.StackToResourceExchanges["mechanic_box"][stackId].Make(motorcycle, cell);
                    locationResource.SetAmount(i);
                    break;
                }
            }
            Dictionary<string, object> customParams = new Dictionary<string, object>
            {
                { "value_2", (motorcycle.TransportLevelIndex + 1).ToString() }
            };
            _context.AnalyticsManager.CustomTrack(true, true, "chopper", "exchange_drag_box_level_up", stackId, 1, Increment.ToString(CultureInfo.InvariantCulture), customParams);
        }
    }
}
