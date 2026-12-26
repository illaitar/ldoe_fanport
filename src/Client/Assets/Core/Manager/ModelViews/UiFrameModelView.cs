// PORTED_CLASS: Assets.Core.Manager.ModelViews.UiFrameModelView
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Assets.Core.Manager.ModelViews
{
    public class UiFrameModelView
    {
        private bool _drawOnlyUi;
        private int _applyAfterFrame = -1;

        // PORTED_RVA: 0x5854d40
        // PORTED_RVA: 0x5854ddc
        public event Action OnDrawOnlyUpperUi;

        // PORTED_RVA: 0x5854e78
        // PORTED_RVA: 0x5854f14
        public event Action OnDrawAll;

        // PORTED_RVA: 0x5854fb0
        public bool DrawAll => !_drawOnlyUi;

        // PORTED_RVA: 0x5854fc0
        // PORTED_RVA: 0x5854fc8
        public bool FullFrameMode { get; private set; }

        // PORTED_RVA: 0x5854fd0
        // PORTED_RVA: 0x5854fd8
        public bool UiCameraMode { get; private set; }

        // PORTED_RVA: 0x5854fe0
        public void ResetFrameMode()
        {
            CancelScheduledApply();
            if (_drawOnlyUi)
            {
                OnDrawAll?.Invoke();
            }

            FullFrameMode = false;
            UiCameraMode = false;
            _drawOnlyUi = false;
        }

        // PORTED_RVA: 0x58550a8
        public void SetFrameMode(bool drawOnlyUpperUi, bool setUiCameraMode)
        {
            if (FullFrameMode)
            {
                return;
            }

            _drawOnlyUi = drawOnlyUpperUi;
            UiCameraMode = setUiCameraMode;
            FullFrameMode = true;
            if (drawOnlyUpperUi)
            {
                _applyAfterFrame = Time.frameCount + 1;
                RenderPipelineManager.endContextRendering += ApplyAfterContextRendering;
            }
        }

        // PORTED_RVA: 0x5855174
        private void ApplyAfterContextRendering(ScriptableRenderContext context, List<Camera> cameras)
        {
            if (Time.frameCount < _applyAfterFrame)
            {
                return;
            }

            CancelScheduledApply();
            if (!FullFrameMode || !_drawOnlyUi)
            {
                return;
            }

            OnDrawOnlyUpperUi?.Invoke();
        }

        // PORTED_RVA: 0x585501c
        private void CancelScheduledApply()
        {
            if (_applyAfterFrame >= 0)
            {
                RenderPipelineManager.endContextRendering -= ApplyAfterContextRendering;
                _applyAfterFrame = -1;
            }
        }

        // PORTED_RVA: 0x58551cc
        public UiFrameModelView()
        {
        }
    }
}
