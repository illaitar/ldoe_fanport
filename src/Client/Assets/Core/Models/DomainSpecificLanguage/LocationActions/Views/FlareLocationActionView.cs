// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.FlareLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Location.MovingObjects;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class FlareLocationActionView : LocationActionView<FlareLocationAction, FlareLocationActionViewDescription>
    {
        private Transform _transform;
        private FlareController _flareBullet;
        private bool _hited;

        // PORTED_RVA: 0x4607d48
        public FlareLocationActionView(GameManager manager, BattleController battleController, FlareLocationAction action)
            : base(manager, battleController, action)
        {
            action.OnHit += OnHit;
            action.OnChangePosition += OnArrowPositionChanged;
            _flareBullet = manager.CacheManager.Take<FlareController>(CacheType.Object, "flare");
            _flareBullet.Init(manager);
            _transform = _flareBullet.Container.CurrrenTransform;
            _flareBullet.Container.Bullet.Play();
            _transform.LookAt(action.TargetPosition());
        }

        // PORTED_RVA: 0x4607f54
        private void OnHit(bool critical, bool blankShot)
        {
            _flareBullet.Container.Bullet.Stop();
            _hited = true;
            _transform.eulerAngles = Vector3.zero;
            Manager.SoundManager.PlaySound("sounds_weapons_flaregun_fire", _transform, true);
            if (!blankShot)
            {
                if (!BattleController.Characters.ContainsKey(Action.Target) || !BattleController.Characters.ContainsKey(Action.Owner))
                {
                    return;
                }
                CharacterController target = BattleController.Characters[Action.Target];
                CharacterController owner = BattleController.Characters[Action.Owner];
                target.CharacterContainer.DeathSplashSfx.Play(target.CharacterContainer.Transfrom.position, owner.CharacterContainer.Transfrom.position);
                _flareBullet.Container.Hitting.Play();
                ParticleSystem.EmissionModule emission = _flareBullet.Container.HittingFire.emission;
                emission.enabled = true;
            }
            else
            {
                ParticleSystem.EmissionModule emission = _flareBullet.Container.MissFire.emission;
                emission.enabled = true;
            }
        }

        // PORTED_RVA: 0x4608360
        private void OnArrowPositionChanged(Vector3 position)
        {
            _transform.position = position;
            if (!_hited)
            {
                _transform.LookAt(Action.TargetPosition());
            }
            else
            {
                _transform.rotation = Quaternion.Euler(Vector3.zero);
            }
        }

        // PORTED_RVA: 0x4608404
        protected override void OnActionComplete(ILocationAction action)
        {
        }

        // PORTED_RVA: 0x4608408
        protected override void OnDispose()
        {
            Action.OnHit -= OnHit;
            Action.OnChangePosition -= OnArrowPositionChanged;
            _flareBullet.Dispose();
        }
    }
}
