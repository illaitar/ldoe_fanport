using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Assets.Core.Manager
{
    [RequireComponent(typeof(Camera))]
    public class LoadingCameraController : MonoBehaviour
    {
        private static readonly Dictionary<Camera, HashSet<Camera>> _attachedBases = new Dictionary<Camera, HashSet<Camera>>();

        [SerializeField]
        private Camera _camera;
        private int _hideCounter;

        public void AttachToStack(Camera camera)
        {
            if (camera == null || _camera == null)
            {
                return;
            }
            UniversalAdditionalCameraData loadingData = _camera.GetUniversalAdditionalCameraData();
            loadingData.renderType = CameraRenderType.Overlay;
            loadingData.renderShadows = false;
            loadingData.requiresDepthOption = CameraOverrideOption.Off;
            loadingData.requiresColorOption = CameraOverrideOption.Off;
            _camera.allowHDR = false;
            _camera.allowMSAA = false;
            UniversalAdditionalCameraData baseData = camera.GetUniversalAdditionalCameraData();
            if (!baseData.cameraStack.Contains(_camera))
            {
                baseData.cameraStack.Add(_camera);
            }
            if (!_attachedBases.TryGetValue(_camera, out HashSet<Camera> bases))
            {
                bases = new HashSet<Camera>();
                _attachedBases[_camera] = bases;
            }
            bases.Add(camera);
            if (_hideCounter <= 0)
            {
                _camera.enabled = false;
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
                bool stillAttached = false;
                if (_attachedBases.TryGetValue(_camera, out HashSet<Camera> bases))
                {
                    if (camera != null)
                    {
                        bases.Remove(camera);
                    }
                    bases.RemoveWhere(c => c == null);
                    stillAttached = bases.Count > 0;
                    if (!stillAttached)
                    {
                        _attachedBases.Remove(_camera);
                    }
                }
                if (!stillAttached)
                {
                    _camera.GetUniversalAdditionalCameraData().renderType = CameraRenderType.Base;
                }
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

        public void ForceHide()
        {
            _hideCounter = 0;
            if (_camera != null)
            {
                _camera.enabled = false;
            }
        }

        public LoadingCameraController()
        {
        }
    }
}
