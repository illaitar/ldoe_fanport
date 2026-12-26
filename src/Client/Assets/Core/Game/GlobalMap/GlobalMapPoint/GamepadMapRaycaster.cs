// PORTED_CLASS: Assets.Core.Game.GlobalMap.GlobalMapPoint.GamepadMapRaycaster
using System;
using System.Collections.Generic;
using Assets.Core.Game.Battle.InputModule;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.GlobalMap.GlobalMapPoint
{
    public sealed class GamepadMapRaycaster : PhysicsRaycaster
    {
        public Func<bool> CanRaycast;

        private readonly List<RaycastResult> _hits = new List<RaycastResult>();

        private InputModel _inputModel;

        private bool _listening;

        // PORTED_RVA: 0x4856240
        public static void InstallOnCameraStack(Camera rootCamera, Func<bool> canRaycast, InputModel inputModel)
        {
            Camera[] componentsInChildren = rootCamera.GetComponentsInChildren<Camera>(true);
            foreach (Camera camera in componentsInChildren)
            {
                GamepadMapRaycaster gamepadMapRaycaster = camera.GetComponent<GamepadMapRaycaster>();
                if (gamepadMapRaycaster == null)
                {
                    gamepadMapRaycaster = camera.gameObject.AddComponent<GamepadMapRaycaster>();
                }
                gamepadMapRaycaster.CanRaycast = canRaycast;
                gamepadMapRaycaster.BindInputModel(inputModel);
            }
        }

        // PORTED_RVA: 0x48563a8
        private void BindInputModel(InputModel inputModel)
        {
            if (_inputModel != null)
            {
                _inputModel.VirtualModeChanged -= OnCursorModeChanged;
            }
            _inputModel = inputModel;
            _listening = false;
            if (gameObject.activeInHierarchy)
            {
                ListenToCursorMode();
            }
            else
            {
                enabled = true;
            }
        }

        // PORTED_RVA: 0x4856600
        protected override void OnEnable()
        {
            base.OnEnable();
            if (_inputModel != null)
            {
                ListenToCursorMode();
            }
        }

        // PORTED_RVA: 0x48564f4
        private void ListenToCursorMode()
        {
            if (!_listening)
            {
                _inputModel.VirtualModeChanged += OnCursorModeChanged;
                _listening = true;
            }
            enabled = _inputModel.VirtualCursorMode;
        }

        // PORTED_RVA: 0x485662c
        private void OnCursorModeChanged(bool active)
        {
            enabled = active;
        }

        // PORTED_RVA: 0x4856634
        protected override void OnDestroy()
        {
            if (_inputModel != null)
            {
                _inputModel.VirtualModeChanged -= OnCursorModeChanged;
            }
            base.OnDestroy();
        }

        // PORTED_RVA: 0x4856720
        public override void Raycast(PointerEventData eventData, List<RaycastResult> resultAppendList)
        {
            if (eventData.pointerId != -100 || eventCamera == null || !eventCamera.isActiveAndEnabled || (CanRaycast != null && !CanRaycast()))
            {
                return;
            }
            if (m_MaxRayIntersections < 1)
            {
                m_MaxRayIntersections = 16;
            }
            while (true)
            {
                _hits.Clear();
                base.Raycast(eventData, _hits);
                if (_hits.Count < m_MaxRayIntersections)
                {
                    break;
                }
                m_MaxRayIntersections <<= 1;
            }
            foreach (RaycastResult hit in _hits)
            {
                ColliderButton componentInParent = hit.gameObject.GetComponentInParent<ColliderButton>();
                if (componentInParent != null && componentInParent.isActiveAndEnabled)
                {
                    resultAppendList.Add(hit);
                }
            }
        }

        // PORTED_RVA: 0x4856b10
        public GamepadMapRaycaster()
        {
        }
    }
}
