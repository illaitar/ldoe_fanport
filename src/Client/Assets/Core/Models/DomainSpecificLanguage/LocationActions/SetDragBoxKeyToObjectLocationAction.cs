// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.SetDragBoxKeyToObjectLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class SetDragBoxKeyToObjectLocationAction : DelayLocationAction<DelayLocationActionDescription>
    {
        private readonly LocationObjectModel _pallet;
        private readonly BattleContext _context;

        public int Increment
        {
            // PORTED_RVA: 0x459b7d0
            get;
            // PORTED_RVA: 0x459b7d8
            private set;
        }

        public LocationObjectModel Pallet
        {
            // PORTED_RVA: 0x459b7e0
            get => _pallet;
        }

        // PORTED_RVA: 0x459b7e8
        public SetDragBoxKeyToObjectLocationAction(
            DelayLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            _context = context;
            _pallet = (LocationObjectModel)base._target;
        }

        // PORTED_RVA: 0x459b8fc
        protected override void OnDelayComplete()
        {
            base.OnDelayComplete();
            string stackId = _character.DragBox.InventoryParts[0].Cells[0].Stack.Id;
            LocationSbyteObjectComponentDescription component = _pallet.Description.Components.Get<LocationSbyteObjectComponentDescription>("location_sbyte");
            List<string> associationKeys = _context.References.ContentViews[_pallet.Description.Id].ParamsNode.GetStringList("association_keys");
            for (int i = 0; i < associationKeys.Count; i++)
            {
                if (associationKeys[i] == stackId)
                {
                    component.GetLocationResource(_context.LocationModel, _pallet).SetValue((sbyte)i);
                    return;
                }
            }
        }
    }
}
