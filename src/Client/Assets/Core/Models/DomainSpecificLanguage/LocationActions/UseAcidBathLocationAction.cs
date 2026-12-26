// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.UseAcidBathLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using Assets.Core.Factory;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class UseAcidBathLocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        private readonly BattleContext _context;
        private bool _completeDrop;

        // PORTED_RVA: 0x45bee20
        // PORTED_RVA: 0x45beebc
        public event Action ShowAcidBathDialog;

        public CharacterModel Character
        {
            // PORTED_RVA: 0x45bef58
            get;
            // PORTED_RVA: 0x45bef60
            private set;
        }

        public WorkbenchFurnitureBuilding Furniture
        {
            // PORTED_RVA: 0x45bef68
            get;
            // PORTED_RVA: 0x45bef70
            private set;
        }

        public BattleContext Context
        {
            // PORTED_RVA: 0x45bef78
            get => _context;
        }

        // PORTED_RVA: 0x45bef80
        public UseAcidBathLocationAction(SimpleLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _context = context;
            Character = (CharacterModel)owner;
            Furniture = (WorkbenchFurnitureBuilding)target;
        }

        // PORTED_RVA: 0x45bf0a4
        protected override void OnInit()
        {
            Character.States.Deactivate("default");
            Character.States.Activate("busy");
            Vector3 direction = GetBuldingPosition(Furniture) - Character.Position;
            Character.SetRotation(direction.normalized.RotationVector());
        }

        // PORTED_RVA: 0x45bf460
        protected override void OnStart()
        {
            Use();
            Complete();
        }

        // PORTED_RVA: 0x45bf31c
        protected Vector3 GetBuldingPosition(ILocationObject currentTarget)
        {
            return currentTarget.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
        }

        // PORTED_RVA: 0x45bf58c
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x45bf4b0
        private void Use()
        {
            if (Character.DragBox.IsEmpty())
            {
                ShowAcidBathDialog?.Invoke();
            }
            else
            {
                _completeDrop = true;
            }
        }

        // PORTED_RVA: 0x45bf590
        private void TryCompleteDrop()
        {
            var inputInventories = Furniture.Workbench.InputInventories;
            var outputInventories = Furniture.Workbench.OutputInventories;
            if (!inputInventories.InventoryParts[0].Cells[0].IsEmpty() || !outputInventories.IsEmpty())
            {
                return;
            }
            DelayLocationActionDescription delayActionDescription = _context.References.LocationActions.Get<DelayLocationActionDescription>(GetDelayActionId());
            ILocationAction action = FactoryManager.Factory.Build<ILocationAction>(delayActionDescription.Type, delayActionDescription, _context, Character, Furniture);
            _context.LocationModel.Actions.AddAction(action);
        }

        // PORTED_RVA: 0x45bfac8
        protected virtual string GetDelayActionId()
        {
            return "delay_dragbox_acid_drop";
        }

        // PORTED_RVA: 0x45bfb08
        protected override void Completed()
        {
            base.Completed();
            Character.States.Activate("default");
            Character.States.Deactivate("busy");
            if (_completeDrop)
            {
                TryCompleteDrop();
            }
        }

        // PORTED_RVA: 0x45bfca0
        protected override void Disposed()
        {
        }
    }
}
