// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.CompanionAbilityButtonController
using Assets.Core.Game.Battle.Gui.MainUI.Dpad;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Companions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.Users;
using UnityEngine;
using UnityEngine.AI;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons
{
    public class CompanionAbilityButtonController : CompanionCommandButtonController
    {
        private const string DpadId = "companion_ability";
        private const float MaxOffsetFromNavmesh = 0.4f;
        private const string ObstacleLayer = "AttackCollider";
        private const float AimCheckMinInterval = 0.1f;
        private const float AimCheckMaxInterval = 0.5f;
        private const float AimCheckMoveSquared = 0.0625f;
        private const int ReadyState = 0;
        private const int NoStaminaState = 1;
        private const int CooldownState = 2;
        private const int LockedState = 3;

        private QuickButtonDpadController _dpadController;
        private CompanionAimCircle _aimArea;
        private CompanionAimCircle _aimMarker;
        private CompanionAimInput _aimInput;
        private CompanionThrowAim _throwAim;
        private bool _areAimCirclesCreated;
        private bool? _isAimColorAvailable;
        private int _obstacleMask;
        private bool _isAiming;
        private bool _isTap;
        private bool _isCanceled;
        private bool _isAimPointValid;
        private bool _areAimControlsVisible;
        private CompanionEntryViewDescription _commandView;
        private Vector3 _aimPoint;
        private Vector3 _checkedAimPoint;
        private float _aimCheckedAt;

        // PORTED_RVA: 0x4cff5d8
        public override string KeyId => "companion_ability_button";

        // PORTED_RVA: 0x4cff618
        // PORTED_RVA: 0x4cff670
        public static bool ShowAimTrajectory { get; set; }

        // PORTED_RVA: 0x4d01dd4
        static CompanionAbilityButtonController()
        {
            ShowAimTrajectory = true;
        }

        // PORTED_RVA: 0x4d01dcc
        public CompanionAbilityButtonController()
        {
        }

        // PORTED_RVA: 0x4cff6d0
        protected override string GetCommandId(CompanionDescription description)
        {
            return description.AbilityCommand;
        }

        // PORTED_RVA: 0x4cff6e4
        protected override int GetState(CompanionCommandResult result, bool canRestore)
        {
            switch (result)
            {
                case CompanionCommandResult.Accepted:
                case CompanionCommandResult.Busy:
                    return ReadyState;
                case CompanionCommandResult.Cooldown:
                    return CooldownState;
                case CompanionCommandResult.Exhausted:
                case CompanionCommandResult.NotEnoughStamina:
                    return canRestore ? NoStaminaState : LockedState;
                default:
                    return LockedState;
            }
        }

        // PORTED_RVA: 0x4cff764
        protected override void OnHudInit()
        {
            _obstacleMask = LayerMask.GetMask(ObstacleLayer);
            _aimInput = new CompanionAimInput((RectTransform)HudContainer.transform);
            _dpadController = HudContainer.InitDpad(Manager.EntityContext);
            if (_dpadController != null)
            {
                _dpadController.Init(Manager, new QuickButtonDpadProducer(Manager, DpadId));
            }
        }

        // PORTED_RVA: 0x4cffb9c
        protected override void StateActivated()
        {
            if (!TryGetFieldCommand(out string companionId, out CompanionCommandDescription command) || !CanAim(companionId, command))
            {
                return;
            }

            _isAiming = true;
            _commandView = TryGetView(companionId, out CompanionViewDescription view)
                ? view.GetCommand(command)
                : null;
            _isAimPointValid = false;
            _isTap = true;
            _isCanceled = false;
            _aimCheckedAt = float.MinValue;
            _aimInput.Begin();
        }

        // PORTED_RVA: 0x4cffd94
        protected override void StateDeactivated()
        {
            bool isCanceled;
            bool isAimPointValid;
            bool isTap;
            if (_isAiming)
            {
                isCanceled = _isCanceled;
                isAimPointValid = _isAimPointValid;
                isTap = _isTap;
                StopAiming();
                if (isCanceled)
                {
                    return;
                }
            }
            else
            {
                isAimPointValid = _isAimPointValid;
                StopAiming();
                isTap = true;
            }

            if (!TryGetFieldCommand(out string companionId, out CompanionCommandDescription command)
                || TryHandleMissingStamina(companionId, command))
            {
                return;
            }

            CompanionCommandResult result;
            if (!isTap && !isAimPointValid)
            {
                result = CompanionCommandResult.CantReach;
            }
            else
            {
                CompanionCommand order = isTap
                    ? CompanionCommand.Auto(command.Id)
                    : CompanionCommand.AtPoint(command.Id, _aimPoint);
                Manager.SoundManager.PlaySound(ClickSound);
                result = Companions.Commands.TryIssue(companionId, order);
            }

            ShowHintTerm(CompanionCommandFeedback.GetTerm(result));
        }

        // PORTED_RVA: 0x4d001ac
        protected override void OnCancel()
        {
            StopAiming();
            base.OnCancel();
        }

        // PORTED_RVA: 0x4d001e0
        protected override void OnCommandUpdate(string companionId, CompanionCommandDescription command)
        {
            if (_isAiming)
            {
                UpdateAim(companionId, command);
            }
        }

        // PORTED_RVA: 0x4d00568
        protected override void OnNoCommand()
        {
            StopAiming();
        }

        // PORTED_RVA: 0x4d0056c
        protected override void SelfOnDisable()
        {
            StopAiming();
            base.SelfOnDisable();
        }

        // PORTED_RVA: 0x4d005b0
        protected override void OnDispose()
        {
            StopAiming();
            _aimInput?.Dispose();
            if (_dpadController != null)
            {
                _dpadController.Dispose();
            }
            base.OnDispose();
        }

        // PORTED_RVA: 0x4d001f0
        private void UpdateAim(string companionId, CompanionCommandDescription command)
        {
            if (!_isPressed)
            {
                StopAiming();
                return;
            }

            if (!_aimInput.IsTracking)
            {
                return;
            }

            _isTap = !_aimInput.IsDragged;
            if (!_aimInput.IsDragged)
            {
                return;
            }

            ShowAimControls();
            HudContainer.SetDpadStick(_aimInput.Stick);
            _isCanceled = _aimInput.IsFingerOver(HudContainer.CancelZone);
            HudContainer.SetCancelZoneHighlighted(_isCanceled);
            if (_isCanceled || !(SceneController is BattleController battleController))
            {
                _isAimPointValid = false;
                _aimCheckedAt = float.MinValue;
                ClearAimVisuals();
                return;
            }

            if (_throwAim == null && _commandView != null)
            {
                string trajectoryPrefab = ShowAimTrajectory ? _commandView.AimTrajectory : null;
                _throwAim = CompanionThrowAim.TryCreate(Manager, battleController.LocationController.transform, _commandView.AimAreaAction, trajectoryPrefab);
            }

            bool hasBody = Companions.Spawner.TryGetBody(companionId, out CharacterModel body);
            Vector3 playerPos = Manager.Player.Character.Position;
            Vector3 throwerPos = hasBody ? body.Position : playerPos;
            _aimPoint = GetAimPoint(battleController.CameraSystemController.LocationCamera, companionId, command, playerPos);
            if (ShouldCheckAimPoint())
            {
                _isAimPointValid = hasBody && CheckAimPoint(body, Companions.GetCommandRange(companionId, command.Id), _aimPoint);
            }

            ShowAimCircles(battleController);
            _throwAim?.Show(throwerPos, _aimPoint);
        }

        // PORTED_RVA: 0x4d00988
        private void ShowAimControls()
        {
            if (_areAimControlsVisible)
            {
                return;
            }

            _areAimControlsVisible = true;
            HudContainer.SetDpadVisible(true);
            HudContainer.SetCancelZoneVisible(true);
        }

        // PORTED_RVA: 0x4d00e34
        private Vector3 GetAimPoint(Camera camera, string companionId, CompanionCommandDescription command, Vector3 origin)
        {
            float range = Companions.GetCommandRange(companionId, command.Id);
            Vector3 point = _aimInput.GetPoint(camera, origin, range);
            LocationModel location = Manager.EntityContext.Location;
            if (location != null)
            {
                point = Game.Battle.Location.Generation.LocationTerrain.LocationGrounding.TryPutOnTheGround(
                    Manager.References.LocationsView[location.ViewDescription.Id], point);
            }
            return point;
        }

        // PORTED_RVA: 0x4d00fa4
        private bool ShouldCheckAimPoint()
        {
            float unscaledTime = Time.unscaledTime;
            float elapsed = unscaledTime - _aimCheckedAt;
            if (elapsed < AimCheckMinInterval)
            {
                return false;
            }
            if (elapsed < AimCheckMaxInterval && (_aimPoint - _checkedAimPoint).sqrMagnitude < AimCheckMoveSquared)
            {
                return false;
            }

            _aimCheckedAt = unscaledTime;
            _checkedAimPoint = _aimPoint;
            return true;
        }

        // PORTED_RVA: 0x4d01040
        private bool CheckAimPoint(CharacterModel thrower, float distance, Vector3 point)
        {
            LocationModel location = Manager.EntityContext.Location;
            if (location == null)
            {
                return false;
            }

            if (_throwAim == null)
            {
                return UseDroneActiveSkill.CheckPoint(location, thrower.Position, point, MaxOffsetFromNavmesh, _obstacleMask);
            }

            int areaMask = thrower.AvatarDescription.AreaMask;
            if (!NavMesh.SamplePosition(point, out _, MaxOffsetFromNavmesh, areaMask))
            {
                return false;
            }

            return _throwAim.Reach.CanReach(thrower.Position, areaMask, point, distance);
        }

        // PORTED_RVA: 0x4d01198
        private void ShowAimCircles(BattleController battleController)
        {
            if (_commandView == null)
            {
                return;
            }

            float y = Mathf.Max(_aimPoint.y, battleController.BattleContext.LocationModel.ViewDescription.GroundMarkersMinHeight);
            Vector3 pos = new Vector3(_aimPoint.x, y, _aimPoint.z);
            if (!_areAimCirclesCreated)
            {
                _areAimCirclesCreated = true;
                _aimArea = CompanionAimCircle.TryCreate(Manager, battleController, _commandView.AimArea, GetAimAreaRadius(), pos);
                _aimMarker = CompanionAimCircle.TryCreate(Manager, battleController, _commandView.AimMarker, _commandView.AimMarkerRadius, pos);
            }

            _aimArea?.Show(pos);
            _aimMarker?.Show(pos);
            if (_isAimColorAvailable.HasValue && _isAimPointValid == _isAimColorAvailable.Value)
            {
                return;
            }

            _isAimColorAvailable = _isAimPointValid;
            Color color = _isAimPointValid ? _commandView.AimColor : _commandView.AimBlockedColor;
            _aimArea?.SetColor(color);
            _aimMarker?.SetColor(color);
            _throwAim?.SetColor(color);
        }

        // PORTED_RVA: 0x4d01a34
        private float GetAimAreaRadius()
        {
            string actionId = _commandView.AimAreaAction;
            if (string.IsNullOrEmpty(actionId))
            {
                return 0f;
            }

            return Manager.References.LocationActionsView.Get<NpcThrowItemLocationActionViewDescription>(actionId).Radius;
        }

        // PORTED_RVA: 0x4cfff20
        private void StopAiming()
        {
            if (!_isAiming)
            {
                return;
            }

            _isAiming = false;
            _isCanceled = false;
            _isAimPointValid = false;
            _areAimControlsVisible = false;
            _commandView = null;
            _aimInput.End();
            HudContainer.SetDpadVisible(false);
            HudContainer.SetCancelZoneVisible(false);
            ClearAimVisuals();
        }

        // PORTED_RVA: 0x4d00cd4
        private void ClearAimVisuals()
        {
            if (_throwAim != null)
            {
                _throwAim.Destroy();
                _throwAim = null;
            }
            _aimArea?.Destroy();
            _aimArea = null;
            _aimMarker?.Destroy();
            _aimMarker = null;
            _areAimCirclesCreated = false;
            _isAimColorAvailable = null;
        }

        // PORTED_RVA: 0x4cffcc0
        private bool CanAim(string companionId, CompanionCommandDescription command)
        {
            if (command.TargetKind != CompanionCommandTargetKind.Point)
            {
                return false;
            }
            if (Companions.GetCommandRange(companionId, command.Id) <= 0f)
            {
                return false;
            }
            return Companions.Commands.Check(companionId, command.Id) == CompanionCommandResult.Accepted;
        }
    }
}
