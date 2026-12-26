// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.TakeExtractorDragBoxLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class TakeExtractorDragBoxLocationAction : DelayLocationAction<TakeExtractorDragBoxLocationActionDescription>
    {
        private readonly LocationSbyteObjectComponentDescription _extractorStateComponent;
        private readonly LocationSbyteObjectComponentDescription _extractorDifficultyComponent;
        private readonly LocationIntObjectComponentDescription _startCountComponent;
        private readonly LocationObjectModel _locationObject;

        // PORTED_RVA: 0x45b49d0
        public TakeExtractorDragBoxLocationAction(TakeExtractorDragBoxLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target) : base(description, context, owner, target)
        {
            _locationObject = (LocationObjectModel)target;
            _extractorStateComponent = _locationObject.Description.Components.Get<LocationSbyteObjectComponentDescription>("extracting_state");
            _extractorDifficultyComponent = _locationObject.Description.Components.Get<LocationSbyteObjectComponentDescription>("extracting_difficulty");
            _startCountComponent = _locationObject.Description.Components.Get<LocationIntObjectComponentDescription>("start_count");
        }

        // PORTED_RVA: 0x45b4be0
        protected override void OnStart()
        {
            Vector3 targetPos = _target.TryGetProperty("use_point", out IPrimitiveProperty<Vector3> usePoint)
                ? usePoint.Value
                : _target.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
            Vector3 direction = (targetPos - _character.Position).normalized;
            _character.SetRotation(direction.RotationVector(), true);
            _character.States.Deactivate("player_stealth");
            base.OnStart();
        }

        // PORTED_RVA: 0x45b5018
        protected override void OnDelayComplete()
        {
            base.OnDelayComplete();
            string stackId = Description.DragBoxesList[_extractorDifficultyComponent.GetAmount(_context.LocationModel, _locationObject)];
            InventoryStackDescription descr = _context.References.InventoryStacks[stackId];
            IInventoryStack stack = FactoryManager.Factory.Build<IInventoryStack>(descr.Type, new object[] { stackId, descr, EmptyRaw.Default });
            stack.ChangeAmount(stack.DefaultMaxAmount());

            if (!_character.DragBox.CanPlace(stack))
            {
                IInventoryCell cell = _character.DragBox.InventoryParts[0].Cells[0];
                if (!cell.IsEmpty())
                {
                    cell.Clear();
                }
            }

            _character.DragBox.Add(stack);
            int count = _startCountComponent.GetAmount(_context.LocationModel, _locationObject);
            _startCountComponent.SetAmount(_context.LocationModel, _locationObject, count - 1);
            _extractorStateComponent.SetAmount(_context.LocationModel, _locationObject, 0);
        }
    }
}
