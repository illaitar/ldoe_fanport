// PORTED_CLASS: Assets.Core.Game.Battle.NotifyMarkers.NotifyMarkerController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.GameCache;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle.NotifyMarkers
{
    public class NotifyMarkerController : SinglePoolItemController
    {
        public bool IsShow;
        public NotifyMarkerContainer Container;
        private Transform _cameraTransform;
        private float _currentCameraDistance;
        private Vector3 _baseNotifyOffset;
        private CameraModelView _cameraModelView;
        private Dictionary<string, CameraModeParamsDescription> _cameraViewModes;

        // PORTED_RVA: 0x4a8002c
        public void Init(GameManager manager, Canvas canvas, Camera targetCamera)
        {
            ManagerInit(manager);
            Manager.ModelView.BuilderModeModelView.OnOpenBuilderMode += OnBuilderModeOpen;
            Manager.ModelView.BuilderModeModelView.OnCloseBuilderMode += OnBuilderModeClose;
            Container.FollowUi.Init(canvas, targetCamera);
            _cameraTransform = targetCamera.transform;
            _currentCameraDistance = _cameraTransform.localPosition.z;
            if (Container.TextLabel != null)
            {
                Container.TextLabel.Prepare();
                Container.TextLabel.enabled = false;
            }
            if (Container.ImageAttention != null)
            {
                Container.ImageAttention.enabled = true;
            }
            if (Container.TextLabel != null)
            {
                Container.TextLabel.enabled = false;
            }
            _cameraModelView = manager.ModelView.CameraModelView;
            var paramsNode = manager.References.ContentViews["camera_parameters"].ParamsNode;
            if (_cameraViewModes.Count == 0)
            {
                foreach (var kv in paramsNode.GetNode("camera_modes"))
                {
                    _cameraViewModes.Add(kv.Key, new CameraModeParamsDescription((IDictionary<string, object>)kv.Value));
                }
            }
        }

        // PORTED_RVA: 0x4a806a8
        private void OnBuilderModeOpen()
        {
            Container.Root.SetSafeActive(false);
        }

        // PORTED_RVA: 0x4a806c8
        private void OnBuilderModeClose()
        {
            Container.Root.SetSafeActive(true);
        }

        // PORTED_RVA: 0x4a806e8
        public void Show(Transform target, float scale, Vector3 offset)
        {
            IsShow = true;
            var localScale = Container.RootTransform.localScale;
            localScale.x = scale;
            Container.RootTransform.localScale = localScale;
            _baseNotifyOffset = offset;
            Container.RootTransform.localPosition = offset;
            Container.Root.SetSafeActive(true);
            Container.FollowUi.Follow(new FollowTransformTarget(target, true));
            if (Container.SwitchAnimation != null)
            {
                Container.SwitchAnimation.enabled = false;
            }
            if (Container.TextLabel != null)
            {
                Container.TextLabel.enabled = false;
            }
            if (Container.ImageAttention != null)
            {
                Container.ImageAttention.enabled = true;
            }
        }

        // PORTED_RVA: 0x4a80910
        public void ShowWithCount(Transform target)
        {
            IsShow = true;
            Container.Root.SetSafeActive(true);
            Container.FollowUi.Follow(new FollowTransformTarget(target, true));
            if (Container.SwitchAnimation != null)
            {
                Container.SwitchAnimation.enabled = true;
            }
        }

        // PORTED_RVA: 0x4a80a2c
        public void SetCount(int count)
        {
            if (Container.TextLabel != null)
            {
                Container.TextLabel.SetText(count.ToString());
            }
        }

        // PORTED_RVA: 0x4a80ad0
        public void SetIcon(Sprite sprite)
        {
            Container.ImageAttention.sprite = sprite;
        }

        // PORTED_RVA: 0x4a80af4
        public void ShowAnimated()
        {
            Container.FadeAnimation.Play(Container.FadeAnimation.IsPlaying);
        }

        // PORTED_RVA: 0x4a80b24
        public void HideAnimated()
        {
            Container.FadeAnimation.PlayInvert(Container.FadeAnimation.IsPlaying);
        }

        // PORTED_RVA: 0x4a80b50
        private void LateUpdate()
        {
            if (!IsShow)
            {
                return;
            }
            if (_cameraViewModes.ContainsKey(_cameraModelView.CurrentCameraModeId) &&
                Math.Abs(_cameraTransform.localPosition.z - _currentCameraDistance) > 0.001f)
            {
                Container.RootTransform.localPosition = -_baseNotifyOffset * (_cameraViewModes[_cameraModelView.CurrentCameraModeId].DefaultDistance / _cameraTransform.localPosition.z);
            }
        }

        // PORTED_RVA: 0x4a80cb4
        public void Hide()
        {
            IsShow = false;
            Container.Root.SetSafeActive(false);
        }

        // PORTED_RVA: 0x4a80cd8
        public override void Prepare()
        {
            IsShow = false;
            Container.FollowUi.StopFollow();
            Container.Root.SetSafeActive(false);
            base.Prepare();
        }

        // PORTED_RVA: 0x4a80d28
        public override void Dispose()
        {
            Manager.ModelView.BuilderModeModelView.OnOpenBuilderMode -= OnBuilderModeOpen;
            Manager.ModelView.BuilderModeModelView.OnCloseBuilderMode -= OnBuilderModeClose;
            base.Dispose();
            if (Container.TextLabel != null)
            {
                Container.TextLabel.Release();
            }
        }

        // PORTED_RVA: 0x4a80e98
        public NotifyMarkerController()
        {
            _cameraViewModes = new Dictionary<string, CameraModeParamsDescription>();
        }
    }
}
