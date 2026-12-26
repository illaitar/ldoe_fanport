// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.WeaponAttackLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Any.Addressable;
using Assets.Core.Any.HpHud;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Manager;
using Assets.Core.Manager.Audio;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.Weapon.Views;
using I2.Loc;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class WeaponAttackLocationActionView : LocationActionView<IWeaponAttackLocationAction, WeaponAttackLocationActionViewDescription>
    {
        private readonly UiHpHudManager _hudsManager;
        private ISoundUnit _sound;

        // PORTED_RVA: 0x466405c
        public CharacterController Character { get; }

        // PORTED_RVA: 0x46549bc
        public WeaponAttackLocationActionView(GameManager manager, BattleController battleController, IWeaponAttackLocationAction action)
            : base(manager, battleController, action)
        {
            Character = battleController.Characters[action.Character];
            _hudsManager = new UiHpHudManager(manager);
            Action.OnMissRound += OnMissRound;
            Action.OnHit += OnHit;
            Action.OnBreakWeapon += OnBreakWeapon;
            Action.OnUpdate += OnUpdate;
            Action.OnCancelled += OnCancelled;
        }

        // PORTED_RVA: 0x4664064
        protected override void OnInit()
        {
            base.OnInit();
            Character.CharacterContainer.AnimatorController.EnableTrail();
            OnStart();
            PlayStartSound();
        }

        // PORTED_RVA: 0x4657b18
        protected virtual void OnStart()
        {
            BaseAttack();
            PlayEffectSfx(ViewDescription.StartSfx, ViewDescription.EffectStartSfxOffset, ViewDescription.EffectStartSfxRotation, ViewDescription.UseStartEffectRotation);
        }

        // PORTED_RVA: 0x4664610
        protected virtual void AttackAnimation()
        {
            float attackSpeed = (float)Character.Model.Stats["attack_speed_modifier"].GetAmount() * Action.GetAttackSpeedModifier();
            Character.CharacterContainer.AnimatorController.SetAttackSpeed(attackSpeed);
            Character.CharacterContainer.AnimatorController.Attack(Action.HitState);
        }

        // PORTED_RVA: 0x4664870
        private void StopSound()
        {
            if (_sound != null)
            {
                _sound.Stop(0.2f);
            }
        }

        // PORTED_RVA: 0x46640f0
        protected void BaseAttack()
        {
            Character.UpdateCurrentWeapon(false, true, false);
            if (!ViewDescription.IsAnimateAfterDelay)
            {
                AttackAnimation();
            }
            else
            {
                Character.CharacterContainer.AnimatorController.Attack(-1);
            }

            if (Action.Target != null && BattleController.Characters.ContainsKey(Action.Target))
            {
                Character.SetTarget(BattleController.Characters[Action.Target]);
            }
        }

        // PORTED_RVA: 0x4664924
        protected virtual void OnUpdate(double deltaTime)
        {
            Character.UpdateSpeed();
        }

        // PORTED_RVA: 0x466493c
        protected virtual void PlayStartSound()
        {
            WeaponView weaponView = Manager.References.WeaponViews[Action.Weapon.Id];
            if (Action.CurrentIndexState < weaponView.HitSoundsCount)
            {
                string sound = Action.HasAnyTarget
                    ? weaponView.GetHitSounds(Action.WeaponStack, Action.CurrentIndexState)
                    : weaponView.GetHitEmptySounds(Action.WeaponStack, Action.CurrentIndexState);
                if (!string.IsNullOrEmpty(sound))
                {
                    _sound = Character.PlaySound(sound);
                }
            }
        }

        // PORTED_RVA: 0x464d0d0
        protected void PlaySound(string sound)
        {
            _sound = Character.PlaySound(sound);
        }

        // PORTED_RVA: 0x4664d04
        private void OnMissRound()
        {
            if (Action.Target == null || !BattleController.Characters.ContainsKey(Action.Target))
            {
                return;
            }

            CharacterController target = BattleController.Characters[Action.Target];
            _hudsManager.ShowHud(
                LocalizationManager.GetTermTranslation("weapon_miss"),
                HpHudType.Miss,
                target.CharacterContainer.Transfrom,
                BattleController.BattleUiController.Container.MainCanvas,
                BattleController.CameraSystemController.LocationCamera);
        }

        // PORTED_RVA: 0x465572c
        protected override void OnActionComplete(ILocationAction action)
        {
            Detach();
            SetNullTarget();
            Character.CharacterContainer.AnimatorController.DisableTrail();
        }

        // PORTED_RVA: 0x46653d4
        private void SetNullTarget()
        {
            if (Character != null)
            {
                Character.SetTarget(null);
            }
        }

        // PORTED_RVA: 0x466545c
        private void OnBreakWeapon()
        {
            Manager.SoundManager.PlaySound("sounds_other_take_loot");
        }

        // PORTED_RVA: 0x4657c5c
        protected virtual void OnHit(bool critical, bool blankShot)
        {
            if (ViewDescription.IsAnimateAfterDelay)
            {
                Character.CharacterContainer.AnimatorController.StopActionStance(false);
                AttackAnimation();
            }

            if (ViewDescription.Kamikaze && Character.CharacterContainer.DeathSplashSfx != null)
            {
                Character.CharacterContainer.DeathSplashSfx.Play();
            }

            PlayEffectSfx(ViewDescription.EffectSfx, ViewDescription.EffectSfxOffset, ViewDescription.EffectSfxRotation, ViewDescription.UseEffectRotation);
            Character.TargetHit(Action.HitState, blankShot, GetRicochetType());
        }

        // PORTED_RVA: 0x466440c
        protected void PlayEffectSfx(string sfxId, Vector3 offset, Vector3 rotation, bool useRotation = false)
        {
            if (string.IsNullOrEmpty(sfxId))
            {
                return;
            }

            GameObject prefab = Manager.LoadManager.GetLoader(LoaderType.Sfx).Get<GameObject>(sfxId);
            GameObject instance = Object.Instantiate(prefab, BattleController.LocationController.LocationContainer.LocationTransform);
            SfxInstanceController sfx = instance.GetComponent<SfxInstanceController>();
            sfx.transform.position = GetHitEffectSfxPosition(offset);
            if (useRotation)
            {
                sfx.transform.eulerAngles = GetEffectSfxRotation(rotation);
            }

            sfx.SetSelfDestruction(true);
            sfx.Play();
        }

        // PORTED_RVA: 0x46655e0
        protected virtual Vector3 GetEffectSfxRotation(Vector3 rotation)
        {
            return rotation + Character.Model.Rotation;
        }

        // PORTED_RVA: 0x4665630
        protected virtual Vector3 GetHitEffectSfxPosition(Vector3 offset)
        {
            return Character.CharacterContainer.transform.position + Quaternion.Euler(Character.Model.Rotation) * offset;
        }

        // PORTED_RVA: 0x46654b8
        protected string GetRicochetType()
        {
            if (!NeedRicochet())
            {
                return string.Empty;
            }

            return Manager.References.WeaponViews.TryGetValue(Action.Weapon.Id, out WeaponView weaponView)
                ? weaponView.RicochetType
                : string.Empty;
        }

        // PORTED_RVA: 0x466570c
        private bool NeedRicochet()
        {
            if (Action.Target == null || Action.Character == null)
            {
                return false;
            }

            return Action.Target.ElementalArmor.Value.CheckProtected(Action.Character.ElementalAttack);
        }

        // PORTED_RVA: 0x4665998
        private void OnCancelled()
        {
            if (!Action.CastCompleted)
            {
                StopSound();
            }

            Character.CharacterContainer.AnimatorController.DisableTrail();
            Character.CharacterContainer.AnimatorController.StopAnyAttackAnimation();
        }

        // PORTED_RVA: 0x466505c
        private void Detach()
        {
            Action.OnMissRound -= OnMissRound;
            Action.OnHit -= OnHit;
            Action.OnBreakWeapon -= OnBreakWeapon;
            Action.OnUpdate -= OnUpdate;
            Action.OnCancelled -= OnCancelled;
        }

        // PORTED_RVA: 0x4655800
        protected override void OnDispose()
        {
            _hudsManager.Dispose();
            Detach();
            base.OnDispose();
        }
    }
}
