// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.WeaponPerkGrenadeAttackLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Any.Addressable;
using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class WeaponPerkGrenadeAttackLocationActionView : GrenadeLauncherWeaponAttackLocationActionView
    {
        private double _delay;
        private double _elapsedTime;
        private bool _soundPlay;

        // PORTED_RVA: 0x4665b80
        public WeaponPerkGrenadeAttackLocationActionView(GameManager manager, BattleController battleController, IWeaponAttackLocationAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x4665b88
        protected override void OnInit()
        {
            Character.UpdateCurrentWeapon(false, true, false);
            AttackAnimation();
            if (Action.Target != null && BattleController.Characters.ContainsKey(Action.Target))
            {
                Character.SetTarget(BattleController.Characters[Action.Target]);
            }

            _delay = ((IWeaponPerkAction)Action).Delay;
            base.OnStart();
        }

        // PORTED_RVA: 0x4665f00
        protected override void AttackAnimation()
        {
            WeaponPerkLocationActionViewDescription perkDescription = (WeaponPerkLocationActionViewDescription)ViewDescription;
            Character.CharacterContainer.AnimatorController.SpecialAttack(0, perkDescription.SpecialIndex, false);
            if (perkDescription.RunWeaponAnimation)
            {
                Character.CharacterContainer.AnimatorController.RunWeaponAnimation(perkDescription.WeaponAnimationTrigger);
            }
        }

        // PORTED_RVA: 0x4665ff0
        protected override void OnHit(bool critical, bool blankShot)
        {
            if (ViewDescription.Kamikaze && Character.CharacterContainer.DeathSplashSfx != null)
            {
                Character.CharacterContainer.DeathSplashSfx.Play();
            }

            if (!blankShot)
            {
                if (!_radiusAttackAction.ShellDrown)
                {
                    GameObject prefab = Manager.LoadManager.GetLoader(LoaderType.Sfx).Get<GameObject>(_sfxPrefabId);
                    GameObject sfxObj = Object.Instantiate(prefab, BattleController.LocationController.LocationContainer.LocationTransform);
                    SfxInstanceController sfx = sfxObj.GetComponent<SfxInstanceController>();
                    sfx.transform.position = _radiusAttackAction.StartPoint + new Vector3(0f, 0.5f, 0f);
                    sfx.SetSelfDestruction(true);
                    sfx.Play();
                    if (ViewDescription.UseAttackSplashSfx && Character.CharacterContainer.AttackSplashSfx != null)
                    {
                        Character.CharacterContainer.AttackSplashSfx.Play();
                    }

                    ShakeCamera(1.5f);
                    Manager.SoundManager.PlaySound(_sfxSound, sfxObj.transform);
                }
                else
                {
                    GameObject prefab = Manager.LoadManager.GetLoader(LoaderType.Sfx).Get<GameObject>(_drownSfxPrefabId);
                    GameObject sfxObj = Object.Instantiate(prefab, BattleController.LocationController.LocationContainer.LocationTransform);
                    SfxInstanceController sfx = sfxObj.GetComponent<SfxInstanceController>();
                    sfx.SetSelfDestruction(true);
                    sfx.Play(_radiusAttackAction.StartPoint + new Vector3(0f, 0.2f, 0f), Quaternion.identity, null);
                    if (ViewDescription.UseAttackSplashSfx && Character.CharacterContainer.AttackSplashSfx != null)
                    {
                        Character.CharacterContainer.AttackSplashSfx.Play();
                    }

                    Manager.SoundManager.PlaySound(_drownSfxSound, sfxObj.transform);
                }

                if (Character.CharacterContainer.AnimatorController.IsWeaponControllerActivated &&
                    Character.CharacterContainer.AnimatorController.WeaponContainer.WeaponSpellSfx != null)
                {
                    Character.CharacterContainer.AnimatorController.WeaponContainer.WeaponSpellSfx.Activate(false, Vector3.zero, Vector3.zero);
                }
            }
        }

        // PORTED_RVA: 0x4666518
        protected override void OnUpdate(double deltaTime)
        {
            base.OnUpdate(deltaTime);
            _elapsedTime += deltaTime;
            if (!_soundPlay && _elapsedTime > _delay)
            {
                _soundPlay = true;
                PlayShotSound();
            }
        }

        // PORTED_RVA: 0x4666574
        private void PlayShotSound()
        {
            Character.PlaySound(((WeaponPerkLocationActionViewDescription)ViewDescription).Sound);
        }
    }
}
