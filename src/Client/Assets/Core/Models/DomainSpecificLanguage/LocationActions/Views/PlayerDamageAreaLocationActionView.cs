// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.PlayerDamageAreaLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class PlayerDamageAreaLocationActionView : LocationActionView<PlayerDamageAreaLocationAction, PlayerDamageAreaLocationActionViewDescription>
    {
        private readonly CharacterModel _owner;
        private readonly GameObject _effect;

        // PORTED_RVA: 0x4640350
        public PlayerDamageAreaLocationActionView(GameManager manager, BattleController battleController, PlayerDamageAreaLocationAction action)
            : base(manager, battleController, action)
        {
            _owner = action.Owner;
            action.OnUpdate += Update;
            GameObject prefab = Manager.LoadManager.GetLoader(LoaderType.Sfx).Get<GameObject>(ViewDescription.EffectPath);
            _effect = global::UnityEngine.Object.Instantiate(prefab, battleController.LocationController.transform);
            UpdateEffectLocation();
            CharacterController characterController = battleController.Characters[_owner];
            characterController.CharacterContainer.AnimatorController.Attack(ViewDescription.Animation);
            _owner.CallAnimationStop();
            if (!string.IsNullOrEmpty(ViewDescription.Sound))
            {
                characterController.PlaySound(ViewDescription.Sound);
            }
        }

        // PORTED_RVA: 0x4640790
        private void Update(double deltaTime)
        {
            UpdateEffectLocation();
        }

        // PORTED_RVA: 0x4640628
        private void UpdateEffectLocation()
        {
            Vector3 ownerPos = _owner.Position;
            Quaternion rotation = Quaternion.Euler(0f, _owner.Rotation.y, 0f);
            _effect.transform.position = new Vector3(ownerPos.x, ViewDescription.Height, ownerPos.z) + rotation * ViewDescription.EffectOffset;
            _effect.transform.rotation = rotation;
        }

        // PORTED_RVA: 0x4640794
        protected override void OnActionComplete(ILocationAction action)
        {
            global::UnityEngine.Object.Destroy(_effect);
            action.OnUpdate -= Update;
        }
    }
}
