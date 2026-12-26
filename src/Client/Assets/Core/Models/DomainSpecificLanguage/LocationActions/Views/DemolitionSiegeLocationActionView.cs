// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.DemolitionSiegeLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.AreaField;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.Location;
using Assets.Core.Models.Weapon;
using Assets.Core.Models.WeaponStatAmount;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class DemolitionSiegeLocationActionView : LocationActionView<DemolitionSiegeLocationAction, WeaponAttackLocationActionViewDescription>, ITelegraphAbility
    {
        private readonly CharacterController _characterController;
        private readonly IWeaponStatAmount _weaponSpeedAmount;
        private readonly BlastCharacterContainer _blastContainer;
        private IAreaTelegraph _telegraph;
        private AnimationCurve _blendCurve;
        private float _blendCounter;
        private bool _animateMeshBlend;

        // PORTED_RVA: 0x45ff548
        public DemolitionSiegeLocationActionView(GameManager manager, BattleController battleController, DemolitionSiegeLocationAction action)
            : base(manager, battleController, action)
        {
            _characterController = battleController.Characters[action.Character];
            _weaponSpeedAmount = manager.References.WeaponStatAmounts["attack_speed"];
            _blastContainer = _characterController.CharacterContainer as BlastCharacterContainer;
            action.Attack += OnAttack;
            action.OnExplode += OnExplode;
            action.OnUpdate += OnUpdate;
        }

        // PORTED_RVA: 0x45ff880
        private void OnAttack()
        {
            WeaponDescription weapon = Action.Character.Weapon;
            if (weapon == null || weapon.HitStates.HitStates.Count == 0)
            {
                return;
            }

            int hitState = weapon.HitStates.HitStates[Random.Range(0, weapon.HitStates.HitStates.Count)];
            float attackSpeed = _weaponSpeedAmount.Generate(Manager.Player, weapon, Action.Character.WeaponStack);
            double speedModifier = Action.Character.Stats["attack_speed_modifier"].GetAmount();
            _characterController.UpdateCurrentWeapon(false, true, false);
            _characterController.CharacterContainer.AnimatorController.SetAttackSpeed((float)(speedModifier * attackSpeed));
            _characterController.CharacterContainer.AnimatorController.Attack(hitState);
            if (!ViewDescription.HideTelegraphs)
            {
                InitTelegraph();
            }

            if (_blastContainer == null)
            {
                return;
            }

            _blendCurve = _blastContainer.BlendShapeAnimationCurve;
            _animateMeshBlend = true;
            _blendCounter = Action.AttackDamageTime;
            if (_blastContainer.BurnSfx != null)
            {
                _blastContainer.BurnSfx.Play();
            }
        }

        // PORTED_RVA: 0x45ffed4
        private void OnUpdate(double deltaTime)
        {
            if (!_animateMeshBlend || _blastContainer == null)
            {
                return;
            }

            if (_blendCounter <= 0f)
            {
                _animateMeshBlend = false;
                return;
            }

            float blendValue = _blendCurve.Evaluate(1f - _blendCounter / Action.AttackDamageTime);
            if (_blastContainer.MeshRenderer.sharedMesh.blendShapeCount > 0)
            {
                _blastContainer.MeshRenderer.SetBlendShapeWeight(0, blendValue * 100f);
            }

            _blendCounter -= Time.deltaTime;
        }

        // PORTED_RVA: 0x45ffff8
        private void OnExplode()
        {
            _animateMeshBlend = false;
            if (ViewDescription.UseAttackSplashSfx && _characterController.CharacterContainer.AttackSplashSfx != null)
            {
                _characterController.CharacterContainer.AttackSplashSfx.Play();
            }

            if (ViewDescription.Kamikaze && _characterController.CharacterContainer.DeathSplashSfx != null)
            {
                _characterController.CharacterContainer.DeathSplashSfx.Play();
            }

            TryReleaseTelegraph();
        }

        // PORTED_RVA: 0x45ffc70
        public void InitTelegraph()
        {
            LocationViewDescription locationView = Manager.References.LocationsView[BattleController.Location.Description.Id];
            string customConfigId = locationView.GroundType == LocationGroundType.LegacySwamp ? "circle_area_effect_swamp_config" : null;
            _telegraph = Manager.CacheManager.Take<IAreaTelegraph>(CacheType.Object, "circle_area_field");
            _telegraph.Init(BattleController.BattleContext, Action.AttackStartPosition, Vector3.zero, Action.AttackDamageTime, Action.Radius, 360f, null, customConfigId);
        }

        // PORTED_RVA: 0x4600130
        private void TryReleaseTelegraph()
        {
            if (_telegraph == null)
            {
                return;
            }

            _telegraph.Dispose();
            _telegraph = null;
        }

        // PORTED_RVA: 0x46001ec
        protected override void OnActionComplete(ILocationAction action)
        {
            TryReleaseTelegraph();
        }

        // PORTED_RVA: 0x46001f0
        protected override void OnDispose()
        {
            base.OnDispose();
            Action.Attack -= OnAttack;
            Action.OnExplode -= OnExplode;
            Action.OnUpdate -= OnUpdate;
            TryReleaseTelegraph();
        }
    }
}
