// PORTED_CLASS: Assets.Core.Game.UI.ScreenScale.UIScreenResolutionScaler
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Manager;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

namespace Assets.Core.Game.UI.ScreenScale
{
    public class UIScreenResolutionScaler : MonoBehaviour
    {
        [SerializeField]
        private OutputController _outputController;
        [SerializeField]
        private CanvasScaler[] _canvases;
        [SerializeField]
        private ScreenScalePreset _desktop;
        [SerializeField]
        private ScreenScalePreset _mobile;
        [SerializeField]
        private ScreenScalePreset _tablet;
        [SerializeField]
        [Tooltip("Mobile screens with long side / short side ratio up to this value use the Tablet preset")]
        private float _tabletMaxAspectRatio = 1.5f;
        private readonly HashSet<CanvasScaler> _scalers = new HashSet<CanvasScaler>();
        private readonly HashSet<PanelSettings> _panels = new HashSet<PanelSettings>();
        private Coroutine _diagnostics;

        // PORTED_RVA: 0x480753c
        // PORTED_RVA: 0x48075d8
        public event Action Applied;

        // PORTED_RVA: 0x4807674
        public void Register(CanvasScaler scaler)
        {
            if (scaler == null)
            {
                return;
            }

            _scalers.Add(scaler);
            Apply(GetPreset(), scaler);
            Canvas.ForceUpdateCanvases();
            RequestDiagnostics("Register(CanvasScaler)");
        }

        // PORTED_RVA: 0x4807928
        public void Unregister(CanvasScaler scaler)
        {
            if (_canvases != null && Array.IndexOf(_canvases, scaler) >= 0)
            {
                return;
            }

            _scalers.Remove(scaler);
            RequestDiagnostics("Unregister(CanvasScaler)");
        }

        // PORTED_RVA: 0x48079cc
        public void Register(PanelSettings panel)
        {
            if (panel == null)
            {
                return;
            }

            _panels.Add(panel);
            Apply(GetPreset(), panel);
        }

        // PORTED_RVA: 0x4807b30
        public void ApplyAll()
        {
            _scalers.RemoveWhere(scaler => scaler == null);
            _panels.RemoveWhere(panel => panel == null);
            ScreenScalePreset preset = GetPreset();
            RequestDiagnostics("ApplyAll");

            foreach (CanvasScaler scaler in _scalers)
            {
                Apply(preset, scaler);
            }

            foreach (PanelSettings panel in _panels)
            {
                Apply(preset, panel);
            }

            Canvas.ForceUpdateCanvases();
            Applied?.Invoke();
        }

        // PORTED_RVA: 0x4807850
        private static void Apply(ScreenScalePreset preset, CanvasScaler scaler)
        {
            if (preset != null)
            {
                preset.Apply(scaler, Screen.width, Screen.height);
            }
        }

        // PORTED_RVA: 0x4807a84
        private static void Apply(ScreenScalePreset preset, PanelSettings panel)
        {
            if (preset != null)
            {
                preset.Apply(panel, Screen.width, Screen.height);
            }
        }

        // PORTED_RVA: 0x48078fc
        private void RequestDiagnostics(string reason)
        {
            GetPreset();
            if (_diagnostics != null)
            {
                StopCoroutine(_diagnostics);
            }
        }

        // PORTED_RVA: 0x4807f24
        private IEnumerator LogSettledDiagnostics()
        {
            yield return new WaitForEndOfFrame();
            LogDiagnostics("endOfFrame");
            yield return new WaitForSecondsRealtime(0.5f);
            yield return new WaitForEndOfFrame();
            LogDiagnostics("settled");
            yield return new WaitForSecondsRealtime(1.5f);
            yield return new WaitForEndOfFrame();
            LogDiagnostics("late");
            _diagnostics = null;
        }

        // PORTED_RVA: 0x4807fb8
        private void LogDiagnostics(string phase)
        {
            ScreenScalePreset preset = GetPreset();
            foreach (CanvasScaler scaler in _scalers)
            {
                if (scaler != null)
                {
                    LogCanvas(scaler.GetComponent<Canvas>(), scaler, preset, phase, true);
                }
            }

            foreach (Camera cam in Camera.allCameras)
            {
                _ = cam.projectionMatrix;
                _ = cam.targetTexture;
            }
        }

        // PORTED_RVA: 0x48081d4
        private static void LogCanvas(Canvas canvas, CanvasScaler scaler, ScreenScalePreset preset, string phase, bool registered)
        {
            if (canvas == null)
            {
                return;
            }

            _ = canvas.transform;
            _ = scaler != null;
        }

        // PORTED_RVA: 0x4807748
        private ScreenScalePreset GetPreset()
        {
            if (Platform.CurrentLdoePlatform == LdoePlatform.Pc)
            {
                return _desktop;
            }

            float aspectRatio = ScreenScalePreset.GetAspectRatio(Screen.width, Screen.height);
            if (_tablet != null && aspectRatio <= _tabletMaxAspectRatio)
            {
                return _tablet;
            }

            return _mobile;
        }

        // PORTED_RVA: 0x4808284
        private void OnEnable()
        {
            _outputController.ResolutionChanged += OnResolutionChanged;
            ApplyAll();
        }

        // PORTED_RVA: 0x480831c
        private void OnDisable()
        {
            _outputController.ResolutionChanged -= OnResolutionChanged;
            RequestDiagnostics("OnDisable");
        }

        // PORTED_RVA: 0x48083c0
        private void OnResolutionChanged(Vector2Int resolution)
        {
            ApplyAll();
        }

        // PORTED_RVA: 0x48083c4
        private void Awake()
        {
            if (_canvases != null)
            {
                for (int i = 0; i < _canvases.Length; i++)
                {
                    Register(_canvases[i]);
                }
            }
        }

        // PORTED_RVA: 0x480842c
        public UIScreenResolutionScaler()
        {
        }
    }
}
