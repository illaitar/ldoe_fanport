// PORTED_CLASS: Assets.Core.Game.GlobalMap.PlayerPoint.GlobalMapPlayerContainer
using Extensions;

namespace Assets.Core.Game.GlobalMap.PlayerPoint
{
    public class GlobalMapPlayerContainer : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.GameObject _root;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Transform _iconTransfrom;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.UI.Image _icon;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Sprite _defaultIcon;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private global::TMPro.CustomText _timeLabel;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.RectTransform _notifyTransform;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Any.FollowPoint _followPoint;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.GlobalMap.MapUI.Buttons.GoInButton.GoInButtonController _goInButtonController;
        private global::UnityEngine.Vector3 _startPosition;
        private global::UnityEngine.Vector3 _targetPosition;
        private global::Assets.Core.Game.GlobalMap.Road.GlobalMapRoad _globalMapRoad;
        private global::UnityEngine.Vector3 _current3DPosition;
        private float _distance;
        private bool _isMove;
        private int _prevTs;
        private global::Assets.Core.Game.GlobalMap.Road.RoadController _roadController;
        private global::Assets.Core.Models.GlobalMapMovementModel.GlobalMapMovement _globalMapMovement;
        private global::Assets.Core.Manager.GameManager _manager;
        private global::Assets.Core.Any.FollowPointer _followPointer;

        public global::Assets.Core.Any.FollowPoint FollowPoint
        {
            // PORTED_RVA: 0x483edf8
            get => _followPoint;
        }

        public global::Assets.Core.Any.FollowPointer FollowPointer
        {
            // PORTED_RVA: 0x483ee00
            get => _followPointer;
        }

        public global::UnityEngine.Vector3 Current3DPosition
        {
            // PORTED_RVA: 0x483ee08
            get => _current3DPosition;
        }

        public global::UnityEngine.RectTransform NotifyTransform
        {
            // PORTED_RVA: 0x483ee14
            get => _notifyTransform;
        }

        public global::Assets.Core.Game.GlobalMap.MapUI.Buttons.GoInButton.GoInButtonController GoInButtonController
        {
            // PORTED_RVA: 0x483ee1c
            get => _goInButtonController;
        }

        // PORTED_RVA: 0x4838d38
        public void Init(global::Assets.Core.Manager.GameManager manager, global::UnityEngine.Canvas canvas, global::UnityEngine.Camera targetCamera, global::Assets.Core.Models.GlobalMapMovementModel.GlobalMapMovement globalMapMovement, global::Assets.Core.Game.GlobalMap.Road.RoadController roadController, global::Assets.Core.Any.FollowPointer followPointer)
        {
            _manager = manager;
            _roadController = roadController;
            _globalMapMovement = globalMapMovement;
            UpdateIcon(_globalMapMovement.IsRide);
            _followPoint.Init(canvas, targetCamera);
            _timeLabel.enabled = false;
            _followPointer = followPointer;
        }

        // PORTED_RVA: 0x4839670
        public void StartMove()
        {
            global::Assets.Core.Game.GlobalMap.Models.GlobalMapEvent.GlobalMapPointsModel mapPoints = _manager.Player.GlobalMapMovement.MapPoints;
            _startPosition = mapPoints.GetPosition(_manager.References, _globalMapMovement.LastGlobalMapPointId);
            _targetPosition = mapPoints.GetPosition(_manager.References, _globalMapMovement.GlobalMapPointId);
            _distance = global::UnityEngine.Vector3.Distance(_startPosition, _targetPosition);
            _roadController.Generate(_startPosition, _targetPosition, _globalMapMovement.SignA, _globalMapMovement.SignB, _globalMapMovement.IsBoosted);
            _globalMapRoad = new global::Assets.Core.Game.GlobalMap.Road.GlobalMapRoad(_roadController.Positions);
            _globalMapRoad.SetCurrentSegment(0f);
            _current3DPosition = _globalMapRoad.GetNextPosition(0f);
            global::UnityEngine.Vector3 scale = global::UnityEngine.Vector3.one;
            scale.x = (_targetPosition - _startPosition).normalized.x > 0f ? 1f : -1f;
            _iconTransfrom.localScale = scale;
            _followPoint.SetPosition(_current3DPosition);
            UpdateIcon(_globalMapMovement.IsRide);
            _timeLabel.enabled = true;
            _isMove = true;
        }

        // PORTED_RVA: 0x48394d0
        public void UpdateIcon(bool ride)
        {
            global::Assets.Core.Models.Transport.TransportModel transport = _manager.Player.Transport.GetGlobalMapTransport();
            _icon.sprite = ride ? GetTransportIcon(transport) : _defaultIcon;
            _icon.transform.localScale = ride ? global::UnityEngine.Vector3.one * 0.6f : global::UnityEngine.Vector3.one;
        }

        // PORTED_RVA: 0x483ee24
        private global::UnityEngine.Sprite GetTransportIcon(global::Assets.Core.Models.Transport.TransportModel transport)
        {
            global::Assets.Core.Models.Transport.View.TransportView transportView = _manager.References.TransportViews[transport.TransportDescription.Id];
            return _manager.LoadManager.GetSprite(transportView.GlobalMapIcon);
        }

        // PORTED_RVA: 0x4839108
        public void SetPosition(global::UnityEngine.Vector3 position)
        {
            _current3DPosition = new global::UnityEngine.Vector3(position.x, 0.15f, position.y);
            _followPoint.SetPosition(_current3DPosition);
        }

        // PORTED_RVA: 0x483eec0
        public void BoostMovement(bool isBoosted)
        {
            _roadController.SetState(isBoosted);
        }

        // PORTED_RVA: 0x4839a38
        public void UpdateMovement(double tsNow)
        {
            if (!_isMove)
            {
                return;
            }
            float normalizedPosition = _globalMapMovement.Position;
            if (!_globalMapMovement.IsMoving)
            {
                _timeLabel.enabled = false;
                normalizedPosition = 1f;
                _isMove = false;
            }
            else
            {
                normalizedPosition /= _distance;
            }
            _current3DPosition = _globalMapRoad.GetNextPosition(normalizedPosition);
            _followPoint.UpdatePoint(_current3DPosition);
            UpdateTimeLabel();
        }

        // PORTED_RVA: 0x483eed8
        private void UpdateTimeLabel()
        {
            if (!_isMove)
            {
                return;
            }
            int seconds = (int)_globalMapMovement.TimeLast + 1;
            if (_prevTs == seconds)
            {
                return;
            }
            _prevTs = seconds;
            _timeLabel.text = global::Utils.TextHelper.ParsTimeDigits(seconds, false);
        }

        // PORTED_RVA: 0x48390a8
        public void SetActive(bool value)
        {
            _root.SetSafeActive(value);
            _timeLabel.enabled = false;
            _isMove = false;
            _followPoint.Stop();
        }

        public void SetOpenWorldPose(global::UnityEngine.Vector3 worldPos, bool isRide, bool flipLeft, bool showTimer, int remainingSeconds)
        {
            if (_root != null && !_root.activeSelf)
            {
                _root.SetActive(true);
            }
            if (!gameObject.activeSelf)
            {
                gameObject.SetActive(true);
            }
            _isMove = false;
            _current3DPosition = worldPos;
            if (_followPoint != null)
            {
                _followPoint.Follow(worldPos);
            }
            if (_iconTransfrom != null)
            {
                global::UnityEngine.Vector3 sc = global::UnityEngine.Vector3.one;
                sc.x = flipLeft ? -1f : 1f;
                _iconTransfrom.localScale = sc;
            }
            if (_manager != null && _icon != null)
            {
                UpdateIcon(isRide);
            }
            if (_timeLabel != null)
            {
                _timeLabel.enabled = showTimer && remainingSeconds > 0;
                if (_timeLabel.enabled)
                {
                    _timeLabel.text = global::Utils.TextHelper.ParsTimeDigits(remainingSeconds, false);
                }
            }
        }

        // PORTED_RVA: 0x483ef9c
        public GlobalMapPlayerContainer()
        {
        }
    }
}
