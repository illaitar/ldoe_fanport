using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Assets.Core.Manager
{
    [RequireComponent(typeof(Camera))]
    public class LoadingCameraController : MonoBehaviour
    {
        [SerializeField]
        private Camera _camera;
        private int _hideCounter;

        public void AttachToStack(Camera camera)
        {
            if (camera == null || _camera == null)
            {
                return;
            }
            _camera.GetUniversalAdditionalCameraData().renderType = CameraRenderType.Overlay;
            UniversalAdditionalCameraData baseData = camera.GetUniversalAdditionalCameraData();
            if (!baseData.cameraStack.Contains(_camera))
            {
                baseData.cameraStack.Add(_camera);
            }
        }

        public void DetachFromStack(Camera camera)
        {
            if (camera != null)
            {
                camera.GetUniversalAdditionalCameraData().cameraStack.Remove(_camera);
            }
            if (_camera != null)
            {
                _camera.GetUniversalAdditionalCameraData().renderType = CameraRenderType.Base;
            }
        }

        public void Show()
        {
            _hideCounter++;
            _camera.enabled = true;
        }

        public void Hide()
        {
            _hideCounter--;
            if (_hideCounter <= 0)
            {
                _camera.enabled = false;
                _hideCounter = 0;
            }
        }

        public LoadingCameraController()
        {
        }
    }
}
