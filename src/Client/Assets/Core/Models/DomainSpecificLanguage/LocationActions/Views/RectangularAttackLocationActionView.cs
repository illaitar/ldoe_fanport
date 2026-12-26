// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.RectangularAttackLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.AreaField;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class RectangularAttackLocationActionView : WeaponAttackLocationActionView, ITelegraphAbility
    {
        protected readonly RectangularAttackLocationAction _attackAction;
        private IAreaTelegraph _telegraph;
        private RectangularAttackLocationActionViewDescription _viewDescription;
        private const float UnitPerAreaViewLength = 10f;
        private const float UnitPerAreaViewWidth = 2f;

        // PORTED_RVA: 0x4644584
        public RectangularAttackLocationActionView(GameManager manager, BattleController battleController, RectangularAttackLocationAction action)
            : base(manager, battleController, action)
        {
            _attackAction = action;
            _viewDescription = ViewDescription as RectangularAttackLocationActionViewDescription;
            Attach();
        }

        // PORTED_RVA: 0x4644698
        private void Attach()
        {
            Action.OnComplete += OnComplete;
        }

        // PORTED_RVA: 0x464478c
        private void Detach()
        {
            Action.OnComplete -= OnComplete;
        }

        // PORTED_RVA: 0x4644880
        protected override void OnStart()
        {
            CreateAreaView();
            BaseAttack();
            PlayEffectSfx(ViewDescription.StartSfx, ViewDescription.EffectStartSfxOffset, ViewDescription.EffectStartSfxRotation, ViewDescription.UseStartEffectRotation);
        }

        // PORTED_RVA: 0x464489c
        private void CreateAreaView()
        {
            if (!ViewDescription.HideTelegraphs)
            {
                InitTelegraph();
            }
        }

        // PORTED_RVA: 0x4644b90
        protected void OnComplete(ILocationAction locationAction)
        {
            DetachAll();
        }

        // PORTED_RVA: 0x4644ba8
        private void DetachAll()
        {
            TryReleaseTelegraph();
            Detach();
        }

        // PORTED_RVA: 0x4644bc0
        private void TryReleaseTelegraph()
        {
            if (_telegraph != null)
            {
                _telegraph.Dispose();
                _telegraph = null;
            }
        }

        // PORTED_RVA: 0x4644c7c
        protected override void OnDispose()
        {
            base.OnDispose();
            DetachAll();
        }

        // PORTED_RVA: 0x46448f8
        public void InitTelegraph()
        {
            _telegraph = Manager.CacheManager.Take<IAreaTelegraph>(CacheType.Object, ViewDescription.AreaPrefabId);
            _telegraph.Init(BattleController.BattleContext, _attackAction.AttackStartPosition, _attackAction.AttackRotation, _attackAction.Weapon.AttackDamageTime, new Vector2(_attackAction.Description.Thickness * 2f, _attackAction.Description.MaxDistance));
            if (_viewDescription != null && _viewDescription.ModifyTelegraphScale)
            {
                _telegraph.transform.localScale = new Vector3(_attackAction.Description.MaxDistance / UnitPerAreaViewLength, 1f, _attackAction.Description.Thickness * 2f / UnitPerAreaViewWidth);
            }
        }
    }
}
