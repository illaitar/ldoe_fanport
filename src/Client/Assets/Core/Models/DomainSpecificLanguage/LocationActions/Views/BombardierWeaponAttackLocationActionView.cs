// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.BombardierWeaponAttackLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.AreaField;
using Assets.Core.Manager;
using Assets.Core.Models.Resources;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class BombardierWeaponAttackLocationActionView : WeaponAttackLocationActionView, ITelegraphAbility
    {
        private readonly BombardierWeaponAttackLocationAction _attackAction;
        private IResource _health;
        private List<IAreaTelegraph> _telegraphs;

        // PORTED_RVA: 0x45ee538
        public BombardierWeaponAttackLocationActionView(GameManager manager, BattleController battleController, IWeaponAttackLocationAction action)
            : base(manager, battleController, action)
        {
            _attackAction = (BombardierWeaponAttackLocationAction)Action;
        }

        // PORTED_RVA: 0x45ee614
        protected override void OnStart()
        {
            if (!ViewDescription.HideTelegraphs)
            {
                InitTelegraph();
            }
            if (ViewDescription.UseAttackSplashSfx && Character.CharacterContainer.AttackSplashSfx != null)
            {
                Character.CharacterContainer.AttackSplashSfx.Play();
            }
            _health = Character.Model.Stats["health"];
            _health.AmountChanged += OnHealthAmountChanged;
            BaseAttack();
        }

        // PORTED_RVA: 0x45eec54
        private void OnHealthAmountChanged(IResource resource, double oldValue, double newValue)
        {
            if (resource.GetAmount() <= 0.0)
            {
                DetachAll();
            }
        }

        // PORTED_RVA: 0x45eed14
        private void DetachAll()
        {
            if (_telegraphs != null)
            {
                foreach (IAreaTelegraph telegraph in _telegraphs)
                {
                    telegraph.Dispose();
                }
                _telegraphs.Clear();
                _telegraphs = null;
            }
            _health.AmountChanged -= OnHealthAmountChanged;
        }

        // PORTED_RVA: 0x45eefd8
        protected override void OnDispose()
        {
            base.OnDispose();
            DetachAll();
        }

        // PORTED_RVA: 0x45ee86c
        public void InitTelegraph()
        {
            _telegraphs = new List<IAreaTelegraph>();
            foreach (Vector3 zone in _attackAction.Zones)
            {
                IAreaTelegraph telegraph = Manager.CacheManager.Take<IAreaTelegraph>(CacheType.Object, "circle_area_field");
                telegraph.Init(BattleController.BattleContext, zone, Vector3.zero, _attackAction.AttackDamageTime, _attackAction.Description.ShellRadius, 360f);
                _telegraphs.Add(telegraph);
            }
        }
    }
}
