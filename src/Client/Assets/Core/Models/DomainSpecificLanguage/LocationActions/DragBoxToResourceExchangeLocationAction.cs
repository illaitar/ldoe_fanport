// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.DragBoxToResourceExchangeLocationAction
using System.Globalization;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Property;
using Assets.Core.Models.StackToResourceConverters;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class DragBoxToResourceExchangeLocationAction : DelayLocationAction<DragBoxToResourceExchangeLocationActionDescription>
    {
        private IInventoryCell _cell;

        // PORTED_RVA: 0x454f6b4
        public DragBoxToResourceExchangeLocationAction(DragBoxToResourceExchangeLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x454f72c
        protected override void OnInit()
        {
            base.OnInit();
            Vector3 direction = (_target.GetProperty<IPrimitiveProperty<Vector3>>("position").Value - _character.Position).normalized;
            _character.SetRotation(direction.RotationVector(), true);
            _cell = _character.Inventories.InventoryParts[0].Cells[0];
        }

        // PORTED_RVA: 0x454fb74
        protected override void OnDelayComplete()
        {
            base.OnDelayComplete();
            if (_cell.IsEmpty())
            {
                return;
            }
            string stackId = _cell.Stack.Id;
            IStackToResourceExchange exchange = _context.References.StackToResourceExchanges[Description.ConverterGroupId][stackId];
            double amount = exchange.Make(_context.Player, _cell);
            if (!string.IsNullOrEmpty(exchange.AnalyticsCategory))
            {
                _context.AnalyticsManager.CustomTrack(true, true, exchange.AnalyticsCategory, "exchange_drag_box", stackId, 1, amount.ToString(CultureInfo.InvariantCulture));
            }
            Arguments.Arguments arguments = Arguments.Arguments.GetFromPoolAndPrepare(_context.StandardArguments);
            arguments.AddString("stack_id", stackId);
            arguments.AddObject("target", _target);
            Description.Reward.Award(_context.Player, arguments);
            arguments.Release();
        }
    }
}
