// PORTED_CLASS: Assets.Core.Game.GlobalMap.MapUI.Pointers.MapFollowUiPointer
using Assets.Core.Any;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.GlobalMap.MapUI.Pointers
{
    public class MapFollowUiPointer : FollowUiPointer
    {
        [Space]
        public Button Button;

        [Space]
        public Image Icon;

        public RectTransform IconTransform;

        private bool _focus;

        private Transform _cameraTransform;

        private CameraDrag _mapCameraDrag;

        // PORTED_RVA: 0x48513cc
        public override void Init(Canvas canvas)
        {
            base.Init(canvas);
            Button.onClick.AddListener(OnFocusButtonClick);
        }

        // PORTED_RVA: 0x4851470
        public void Setup(Transform cameraTransform, CameraDrag mapCameraDrag)
        {
            _mapCameraDrag = mapCameraDrag;
            _cameraTransform = cameraTransform;
        }

        // PORTED_RVA: 0x48514a4
        private void OnFocusButtonClick()
        {
            if (_cameraTransform != null)
            {
                if (_mapCameraDrag != null)
                {
                    _mapCameraDrag.SetEnable(false);
                }
                _focus = true;
            }
        }

        // PORTED_RVA: 0x4851554
        protected override void OnLateUpdate()
        {
            base.OnLateUpdate();
            if (!_focus)
            {
                return;
            }
            Vector3 position = _cameraTransform.position;
            Vector3 position2 = _followTarget.GetPosition();
            Vector3 vector = new Vector3(position2.x, position.y, position2.z);
            Vector3 vector2 = Vector3.MoveTowards(position, vector, Time.deltaTime * 100f);
            _cameraTransform.position = vector2;
            if (vector2 == vector)
            {
                if (_mapCameraDrag != null)
                {
                    _mapCameraDrag.SetEnable(true);
                }
                _focus = false;
            }
        }

        // PORTED_RVA: 0x4851784
        protected override void ActivateIcons(bool state)
        {
            base.ActivateIcons(state);
            Icon.enabled = state;
        }

        // PORTED_RVA: 0x48517bc
        protected override void OnUpdatePosition()
        {
            base.OnUpdatePosition();
            IconTransform.rotation = Quaternion.identity;
        }

        // PORTED_RVA: 0x4851828
        public override void Dispose()
        {
            Button.onClick.RemoveListener(OnFocusButtonClick);
            base.Dispose();
        }

        // PORTED_RVA: 0x48518c4
        public MapFollowUiPointer()
        {
        }
    }
}
