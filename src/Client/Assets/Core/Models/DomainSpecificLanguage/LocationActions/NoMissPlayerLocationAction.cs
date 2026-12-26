// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.NoMissPlayerLocationAction
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Property;
using Assets.Core.Models.State;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class NoMissPlayerLocationAction : LocationActionBase<NoMissPlayerLocationActionDescription>, IWeaponPerkAction
    {
        private readonly CharacterModel _owner;
        private readonly IProperty _positionProperty;

        public double Delay
        {
            // PORTED_RVA: 0x4577c80
            get => 0.0;
        }

        // PORTED_RVA: 0x4577320
        public NoMissPlayerLocationAction(NoMissPlayerLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _owner = context.Player.Character;
            _owner.WeaponCell.StackAdded += OnWeaponCellChanged;
            _owner.WeaponCell.StackRemoved += OnWeaponCellChanged;
            _positionProperty = _owner.GetProperty<PrimitiveProperty<Vector3>>("position");
            _positionProperty.Changed += OnChanged;
            _owner.States[Description.NoMissStateId].Activate(_owner);
        }

        // PORTED_RVA: 0x457774c
        public NoMissPlayerLocationAction(NoMissPlayerLocationActionDescription description, BattleContext context, IDictionary<string, object> initNode)
            : base(description, initNode)
        {
            _owner = context.Player.Character;
        }

        // PORTED_RVA: 0x45777d8
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x45777dc
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x45777e0
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x45777e4
        private void OnWeaponCellChanged(IInventoryCell cell, IInventoryStack stack)
        {
            Complete();
        }

        // PORTED_RVA: 0x457782c
        private void OnChanged(IProperty property)
        {
            Complete();
        }

        // PORTED_RVA: 0x4577874
        protected override void Completed()
        {
            base.Completed();
            IState state = _owner.States[Description.NoMissStateId];
            if (state.Activated)
            {
                state.Deactivate(_owner);
            }

            _owner.WeaponCell.StackAdded -= OnWeaponCellChanged;
            _owner.WeaponCell.StackRemoved -= OnWeaponCellChanged;
            if (_positionProperty != null)
            {
                _positionProperty.Changed -= OnChanged;
            }
        }

        // PORTED_RVA: 0x4577c7c
        protected override void Disposed()
        {
        }
    }
}
