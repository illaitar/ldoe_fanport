// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.TerminalAttackLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.Resources;
using Assets.Core.Sync.Views.Battle.SelectArea;
using Models.Maths;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    internal class TerminalAttackLocationActionView : WeaponAttackLocationActionView
    {
        private const float UnitPerAreaViewWidth = 2f;
        private const float UnitPerAreaViewLength = 10f;
        private readonly TerminalAttackLocationAction _attackAction;
        private LineSelectAreaView _areaView;
        private IResource _healthResource;

        // PORTED_RVA: 0x4654870
        public TerminalAttackLocationActionView(GameManager manager, BattleController battleController, IWeaponAttackLocationAction action)
            : base(manager, battleController, action)
        {
            _attackAction = (TerminalAttackLocationAction)action;
            _attackAction.OnStartAttack += OnStartAttack;
        }

        // PORTED_RVA: 0x4654eac
        private void OnStartAttack()
        {
            Character.CharacterContainer.AnimatorController.Attack(Action.HitState);
        }

        // PORTED_RVA: 0x4654f78
        protected override void OnStart()
        {
            _areaView = CreateAreaView(ViewDescription.AreaColor);
            _areaView.DestroyAfterDispose();
            _areaView.Play(_attackAction.Description.FxTime, 10.5f);
            _healthResource = Character.Model.Stats["health"];
            _healthResource.AmountChanged += OnHealthAmountChanged;
            Character.PlaySound(_attackAction.Description.CastSound);
        }

        // PORTED_RVA: 0x46551c0
        private LineSelectAreaView CreateAreaView(Color color)
        {
            LineSelectAreaView prefab = Manager.LoadManager.GetLoader(LoaderType.Other).Get<GameObject>(ViewDescription.AreaPrefabId).GetComponent<LineSelectAreaView>();
            LineSelectAreaView areaView = Object.Instantiate(prefab, Character.CachedTransform, false);
            areaView.Init(Manager.CacheManager);
            areaView.SetPosition(Vector2D.Zero);
            areaView.SetRotation(-90f);
            areaView.SetColor(color);
            areaView.SetLength(0f);
            areaView.SetWidth(1f);
            areaView.SetPropertyBlock();
            areaView.transform.localScale = new Vector3(
                _attackAction.Description.Distance / UnitPerAreaViewLength,
                1f,
                (_attackAction.Description.Radius + _attackAction.Description.Radius) * 0.5f);
            return areaView;
        }

        // PORTED_RVA: 0x4655404
        private void OnHealthAmountChanged(IResource resource, double oldvalue, double newvalue)
        {
            if (resource.GetAmount() <= 0.0)
            {
                DetachAll();
            }
        }

        // PORTED_RVA: 0x4655628
        protected override void OnActionComplete(ILocationAction action)
        {
            base.OnActionComplete(action);
            Manager.SoundManager.PlaySound(_attackAction.Description.AttackSound, Character.CharacterContainer.Transfrom, false);
            if (Character.CharacterContainer.DeathSplashSfx != null)
            {
                Character.CharacterContainer.DeathSplashSfx.Stop(0f);
            }
            DetachAll();
        }

        // PORTED_RVA: 0x4655768
        protected override void OnDispose()
        {
            base.OnDispose();
            DetachAll();
            if (_areaView != null)
            {
                _areaView.Dispose();
            }
        }

        // PORTED_RVA: 0x46554c4
        private void DetachAll()
        {
            _attackAction.OnStartAttack -= OnStartAttack;
            _healthResource.AmountChanged -= OnHealthAmountChanged;
        }
    }
}
