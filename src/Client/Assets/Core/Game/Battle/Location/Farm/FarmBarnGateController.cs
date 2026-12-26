// PORTED_CLASS: Assets.Core.Game.Battle.Location.Farm.FarmBarnGateController
using System.Collections;
using Assets.Core.Game.Battle.Location.Generation;
using Assets.Core.Manager;
using Assets.Core.Models.DecorObjects.Views;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Farm
{
    public class FarmBarnGateController : LocationDecorController
    {
        private int _hitAnim = Animator.StringToHash("hit");
        private int _doubleHitAnim = Animator.StringToHash("doublehit");
        private int _openAnim = Animator.StringToHash("open");
        private int _openedAnim = Animator.StringToHash("opened");
        private FarmBarnGateView _view;
        private Coroutine _animateCoroutine;
        private FarmBarnGateContainer _container;

        // PORTED_RVA: 0x4b70588
        public override void Init(GameManager manager, BattleController battleController, LocationModel location, LocationDecorObjectView view)
        {
            _container = (FarmBarnGateContainer)Container;
            base.Init(manager, battleController, location, view);
            _view = (FarmBarnGateView)View;
            LocationModel.TriggerChanged += LocationOnTriggerChanged;
            bool opened = LocationModel.CheckTrigger(_view.OpenTriggerId);
            _container.LockColliderGo.SetSafeActive(!opened);
            SetMiniMapIcon(opened);
            if (opened)
            {
                _container.GateAnimator.SetTrigger(_openedAnim);
                SetMiniMapIcon(true);
            }
            else if (LocationModel.CheckTrigger(_view.TriggerId))
            {
                StartHitAnimation();
            }
        }

        // PORTED_RVA: 0x4b707f0
        private void SetMiniMapIcon(bool opened)
        {
            _container.MiniMapIconLive.SetSafeActive(!opened);
            _container.MiniMapIconLoot.SetSafeActive(opened);
        }

        // PORTED_RVA: 0x4b70840
        private void StartHitAnimation()
        {
            if (_animateCoroutine == null)
            {
                _animateCoroutine = StartCoroutine(HitAnimation());
            }
        }

        // PORTED_RVA: 0x4b708fc
        private void StopHitAnimation()
        {
            if (_animateCoroutine != null)
            {
                StopCoroutine(_animateCoroutine);
                _animateCoroutine = null;
            }
        }

        // PORTED_RVA: 0x4b70890
        private IEnumerator HitAnimation()
        {
            while (true)
            {
                yield return new WaitForSeconds(Random.Range(1.5f, 3f));
                if (Random.value > 0.3f)
                {
                    _container.GateAnimator.SetTrigger(_hitAnim);
                    GameManager.SoundManager.PlaySound(_view.Sound, Container.Transform);
                }
                else
                {
                    _container.GateAnimator.SetTrigger(_doubleHitAnim);
                    GameManager.SoundManager.PlaySound(_view.SoundDoubleHit, Container.Transform);
                }
            }
        }

        // PORTED_RVA: 0x4b70968
        private void LocationOnTriggerChanged(string triggerid, bool value)
        {
            if (triggerid == _view.OpenTriggerId && value)
            {
                StopHitAnimation();
                _container.GateAnimator.SetTrigger(_openAnim);
                GameManager.SoundManager.PlaySound(View.ActivationSound, Container.Transform);
                _container.LockColliderGo.SetSafeActive(false);
                SetMiniMapIcon(true);
            }
            else if (triggerid == _view.TriggerId)
            {
                if (value)
                {
                    StartHitAnimation();
                }
                else
                {
                    StopHitAnimation();
                }
            }
        }

        // PORTED_RVA: 0x4b70a70
        protected override void PlaySoundOnInit()
        {
        }

        // PORTED_RVA: 0x4b70a74
        public override void Dispose()
        {
            StopHitAnimation();
            if (LocationModel != null)
            {
                LocationModel.TriggerChanged -= LocationOnTriggerChanged;
            }

            base.Dispose();
        }

        // PORTED_RVA: 0x4b70b0c
        public FarmBarnGateController()
        {
        }
    }
}
