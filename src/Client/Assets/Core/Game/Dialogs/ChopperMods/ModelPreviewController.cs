// PORTED_CLASS: Assets.Core.Game.Dialogs.ChopperMods.ModelPreviewController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Manager;
using Assets.Core.Models.PaintPatterns.View;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Transport.View;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.ChopperMods
{
    public class ModelPreviewController : ControllerBase
    {
        public ModelPreviewContainer Container;
        private TransportModel _transportModel;
        private TransportView _transportView;
        private string _oldPaint;

        // PORTED_RVA: 0x5270d60
        public void Init(GameManager manager, TransportModel model)
        {
            Dispose();
            CallInited();
            _transportModel = model;
            _oldPaint = _transportModel.PaintPattern;
            _transportView = manager.References.TransportViews[_transportModel.TransportDescription.Id];
            PaintPatternView paintPatternView = _transportView.PaintPatternViews[_oldPaint];
            Container.Preview.Init(manager, _transportModel, Container.DisabledBikeMaterial, paintPatternView.PreviewPrefabAddressables);
            SetPaint(_oldPaint, false);
            AttachModelEvent();
        }

        // PORTED_RVA: 0x5271008
        private void AttachModelEvent()
        {
            _transportModel.OnPaintChanged += OnPaintChanged;
        }

        // PORTED_RVA: 0x5271098
        private void DetachModelEvent()
        {
            _transportModel.OnPaintChanged -= OnPaintChanged;
        }

        // PORTED_RVA: 0x5271128
        private void OnPaintChanged(TransportModel model, string oldPaint, string newPaint)
        {
            SetPaint(newPaint, false);
        }

        // PORTED_RVA: 0x5270ed0
        public void SetPaint(string paint, bool isPaintLocked, Vector3 offset = default)
        {
            PaintPatternView paintPatternView = _transportView.PaintPatternViews[paint];
            string previewPrefabAddressables = paintPatternView.PreviewPrefabAddressables;
            PaintPatternView oldPaintPatternView = _transportView.PaintPatternViews[_oldPaint];
            if (oldPaintPatternView.PreviewPrefabAddressables != previewPrefabAddressables || oldPaintPatternView.ViewKey != paintPatternView.ViewKey)
            {
                Container.Preview.SetupNewModel(previewPrefabAddressables, offset);
                _oldPaint = paint;
            }

            Container.Preview.SetupModelMaterial(paintPatternView.ViewKey, paintPatternView.TextureKey);
        }

        // PORTED_RVA: 0x5271140
        public void SetPreviewScale(string paint)
        {
            PaintPatternView paintPatternView = _transportView.PaintPatternViews[paint];
            Container.Preview.SetupScale(paintPatternView.TooltipPreviewScale);
        }

        // PORTED_RVA: 0x52711c0
        public void SetPreviewScale(float scale)
        {
            Container.Preview.SetupScale(scale);
        }

        // PORTED_RVA: 0x52711e0
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            DetachModelEvent();
            Container.Preview.Dispose();
            CallDisposed();
        }

        // PORTED_RVA: 0x527122c
        public ModelPreviewController()
        {
        }
    }
}
