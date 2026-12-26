// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.AtvHarpoonShotLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Any.NotifyHud;
using Assets.Core.Any.Tween;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Location;
using Assets.Core.Game.Battle.Transport;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    internal class AtvHarpoonShotLocationActionView : AtvHarpoonSelectorAssociatedLocationActionView<AtvHarpoonShotLocationAction, AtvHarpoonShotLocationActionViewDescription>
    {
        private const float PivotOffset = 3f;
        private readonly CameraModelView _camera;
        private HarpoonTargetSelector _selector;
        private LineAnimation _tween;
        private RopeComponent _rope;
        private SpringJoint _joint;
        private bool _playWinch;

        // PORTED_RVA: 0x45ebda4
        public AtvHarpoonShotLocationActionView(GameManager manager, BattleController battleController, AtvHarpoonShotLocationAction action)
            : base(manager, battleController, action)
        {
            Action.Miss += OnMiss;
            Action.OnUpdate += OnUpdate;
            Action.TargetHit += OnTargetHit;
            Action.Progress += OnProgress;
            _camera = Action.Context.ManagerModelView.CameraModelView;
        }

        // PORTED_RVA: 0x45ebfc4
        protected override void OnInit()
        {
            if (!CheckStack() || !TryResolveSelector(out _selector))
            {
                return;
            }
            Action.Forward = _selector.transform.forward;
            Action.ToTarget = (Action.HarpoonTarget.Collider.bounds.center - _selector.transform.position).normalized;
        }

        // PORTED_RVA: 0x45ec21c
        private void OnUpdate(double time)
        {
            Action.Forward = _selector.transform.forward;
            Action.ToTarget = (Action.Hit.point - _selector.transform.position).normalized;
            SetRopeLength();
        }

        // PORTED_RVA: 0x45ec510
        private void OnTargetHit(RaycastHit hit)
        {
            if (_selector != null)
            {
                _selector.Suspend();
                PlayShot(hit);
            }
        }

        // PORTED_RVA: 0x45ec930
        private void OnProgress()
        {
            _camera.Shake(new CameraModelView.ShakeParams(2f, 0.15f, 20f, 0.1f));
        }

        // PORTED_RVA: 0x45ec98c
        private void OnMiss()
        {
            BattleController.BattleUiController.FollowNotify(LocalizationManager.GetTermTranslation(ViewDescription.UnachievableMessage), NotifyHudType.Bad, true);
        }

        // PORTED_RVA: 0x45ec5bc
        private void PlayShot(RaycastHit hit)
        {
            if (!TryGetRoot(out AtvHarpoonContainer root))
            {
                return;
            }
            Manager.SoundManager.PlaySound(ViewDescription.ShotSound);
            _playWinch = true;
            RopeComponent rope = root.GetComponentInChildren<RopeComponent>(true);
            if (rope != null)
            {
                _rope = rope;
                _rope.gameObject.SetActive(true);
                SetRopeLength();
                _rope.ResetRope();
            }
            LineAnimation tween = root.GetComponentInChildren<LineAnimation>(true);
            if (tween == null)
            {
                return;
            }
            _tween = tween;
            _tween.transform.LookAt(hit.point);
            _tween.transform.SetParent(hit.transform);
            _tween.transform.position = root.transform.position;
            _tween.From = root.transform.position;
            _tween.To = hit.point;
            _tween.Play();
            // PORTED_RVA: 0x45ececc
            _tween.AddOnFinish(_ =>
            {
                Rigidbody rb = tween.gameObject.GetComponentInChildren<Rigidbody>(true);
                _joint = _atvContainer.gameObject.AddComponent<SpringJoint>();
                _joint.autoConfigureConnectedAnchor = false;
                _joint.connectedBody = rb;
                _joint.connectedAnchor = Vector3.zero;
                _joint.maxDistance = Action.Description.PullDistance;
                _joint.spring = 10000f;
                _joint.damper = 20f;
                _joint.massScale = 1000f;
                _joint.connectedMassScale = 1000f;
            });
        }

        // PORTED_RVA: 0x45ec3b4
        private void SetRopeLength()
        {
            _rope.Length = Mathf.Clamp(Vector3.Distance(Action.Hit.point, _selector.transform.position), 1f, Action.Description.PullDistance - PivotOffset);
        }

        // PORTED_RVA: 0x45eca58
        protected override void OnActionComplete(ILocationAction action)
        {
            if (_playWinch)
            {
                Manager.SoundManager.PlaySound(ViewDescription.WinchSound);
            }
            if (_joint != null)
            {
                Object.Destroy(_joint);
            }
            if (_tween != null)
            {
                TryGetRoot(out AtvHarpoonContainer root);
                _tween.StopAndReset();
                _tween.transform.SetParent(root.ArrowRootTransform != null ? root.ArrowRootTransform : root.transform);
                _tween.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
            }
            if (_rope != null)
            {
                _rope.ResetRope();
                _rope.gameObject.SetActive(false);
            }
            Action.Miss -= OnMiss;
            Action.OnUpdate -= OnUpdate;
            Action.TargetHit -= OnTargetHit;
            Action.Progress -= OnProgress;
            if (_selector != null)
            {
                _selector.Resume();
            }
        }
    }
}
