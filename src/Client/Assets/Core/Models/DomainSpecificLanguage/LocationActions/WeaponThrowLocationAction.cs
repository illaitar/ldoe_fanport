// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.WeaponThrowLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Factory;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using Assets.Core.Models.Weapon;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class WeaponThrowLocationAction : WeaponPerkAttackLocationAction
    {
        private Vector3 _missPosition;
        private readonly CharacterModel _owner;
        private readonly CharacterModel _target;
        private readonly WeaponThrowLocationActionDescription _throwDescription;

        // PORTED_RVA: 0x45cf5cc
        public WeaponThrowLocationAction(
            WeaponThrowLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            _owner = (CharacterModel)owner;
            _target = target as CharacterModel;
            _throwDescription = description;
        }

        // PORTED_RVA: 0x45cf6d0
        protected override void OnStart()
        {
            base.OnStart();
            _missPosition = Character.Position + Quaternion.Euler(Character.Rotation) * Vector3.forward * 2f;
        }

        // PORTED_RVA: 0x45cf828
        protected override void HitBehaviour(Vector3 sourcePosition, WeaponDescription weaponDescription, int hitState, bool critical)
        {
            if (_target == null && !IsObjectTarget)
            {
                Complete();
                return;
            }

            if (CheckWalls(GetTargetPosition(), Character.Position))
            {
                Complete();
                return;
            }

            IInventoryStack weaponStack = _owner.WeaponStack;
            _owner.WeaponCell.Clear();
            string itemUid = _location.LocationObjects.AddItem("throw_weapon");
            LyingObjectModel lyingObject = (LyingObjectModel)_location.LocationObjects.GetItem(itemUid);
            lyingObject.SetProperty("owner", new NonSerializableProperty<CharacterModel>(_owner));
            lyingObject.Description.Components.Get<StackComponentDescription>("stack").SetStack(weaponStack);
            lyingObject.GetProperty<Vector3Property>("position").Value = _owner.PartPosition.GetValue(-1);
            lyingObject.GetProperty<Vector3Property>("rotation").Value = new Vector3(0f, -_owner.Rotation.y, 0f);
            LocationActionDescriptionBase flyActionDesc = _context.References.LocationActions[_throwDescription.FlyAction];
            ILocationAction flyAction = FactoryManager.Factory.Build<ILocationAction>(flyActionDesc.Type, flyActionDesc, _context, lyingObject, _target);
            _location.Actions.AddAction(flyAction);
            Complete();
        }

        // PORTED_RVA: 0x45cfe0c
        protected override bool HasTarget()
        {
            return _location.Actions.IsRunning;
        }

        // PORTED_RVA: 0x45cfe30
        protected override bool HasCritical()
        {
            if (!HasAnyTarget)
            {
                return false;
            }

            if (DamageableTarget != null)
            {
                return _weaponDescription.CriticalCharacterRequirement.Check(Character, WeaponAttackArguments);
            }

            return _weaponDescription.CriticalCharacterRequirement.Check(Character, WeaponAttackArguments) &&
                   _weaponDescription.CriticalTargetRequirement.Check(Target, WeaponAttackArguments);
        }

        // PORTED_RVA: 0x45cfeac
        public override Vector3 GetTargetPosition()
        {
            if (HasAnyTarget)
            {
                return base.GetTargetPosition();
            }

            return _missPosition;
        }
    }
}
