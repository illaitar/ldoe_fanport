// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.FlyProjectileLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Equipment;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.ObjectComponents;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class FlyProjectileLocationActionView : LocationActionView<FlyProjectileLocationAction, FlyProjectileLocationActionViewDescription>
    {
        private CharacterController _targetController;
        private ThrowEquipmentController _equipment;
        private Vector3Property _position;
        private Vector3Property _rotation;

        // PORTED_RVA: 0x46085f0
        public FlyProjectileLocationActionView(GameManager manager, BattleController battleController, FlyProjectileLocationAction action)
            : base(manager, battleController, action)
        {
            _targetController = battleController.Characters[Action.Target];
        }

        // PORTED_RVA: 0x460870c
        protected override void OnActionComplete(ILocationAction action)
        {
            _equipment.ThrowEquipmentContainer.FollowObject.Target = _targetController.CharacterContainer.AnimatorController.Ragdoll[Action.PartIndex].transform;
            _equipment.ThrowEquipmentContainer.FollowObject.enabled = true;
            Manager.CacheManager.Release(_equipment);
        }

        // PORTED_RVA: 0x46087f0
        protected override void OnInit()
        {
            base.OnInit();
            _position = Action.LyingObjectModel.GetProperty<Vector3Property>("position");
            _position.Changed += OnPositionChanged;
            WeaponInventoryStack weaponStack = (WeaponInventoryStack)Action.LyingObjectModel.Description.Components.Get<StackComponentDescription>("stack").GetStack();
            _equipment = Manager.CacheManager.Take<ThrowEquipmentController>(CacheType.Object, ViewDescription.ProjectilePoolId);
            _equipment.ThrowEquipmentContainer.FollowObject.Target = null;
            _equipment.ThrowEquipmentContainer.FollowObject.enabled = false;
            GenerateWeapon(_equipment, weaponStack);
        }

        // PORTED_RVA: 0x4608b34
        private void OnPositionChanged(IProperty property)
        {
            _equipment.transform.position = _position.Value;
            _equipment.transform.LookAt(Action.TargetPosition);
        }

        // PORTED_RVA: 0x4608a5c
        private async void GenerateWeapon(EquipmentController equipment, WeaponInventoryStack weaponInventoryStack)
        {
            equipment.InitCachedObject(Manager);
            equipment.SetToLocationDecorationView();
            List<WeaponGenerationView> generationViews = new List<WeaponGenerationView>
            {
                equipment.WeaponContainer.WeaponGenerationView
            };
            List<KeyValuePair<WeaponGenerationView, bool>> list = new List<KeyValuePair<WeaponGenerationView, bool>>();
            foreach (WeaponGenerationView view in generationViews)
            {
                list.Add(new KeyValuePair<WeaponGenerationView, bool>(view, true));
            }
            await BattleController.WeaponGeneration.GenerateWeaponAsync(list, new WeaponGenerationData(weaponInventoryStack, string.Empty), true);
            int layer = LayerMask.NameToLayer("ShadowCasterDynamic");
            foreach (GameObject go in equipment.WeaponContainer.ChangeLayerObjects)
            {
                go.layer = layer;
            }
            _equipment.WeaponContainer.Transform.localPosition = Vector3.zero;
            _equipment.WeaponContainer.Transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            _equipment.transform.rotation = Quaternion.LookRotation(Action.Target.Position - _position.Value);
            _equipment.transform.LookAt(Action.TargetPosition);
        }
    }
}
