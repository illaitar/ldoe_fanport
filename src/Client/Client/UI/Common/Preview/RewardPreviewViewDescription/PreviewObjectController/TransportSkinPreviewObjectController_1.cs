// PORTED_CLASS: Client.UI.Common.Preview.RewardPreviewViewDescription.PreviewObjectController.TransportSkinPreviewObjectController`1
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Game.Battle.Transport;
using Assets.Core.Game.Start.SingleSyncSwitchScreen;
using Assets.Core.Manager;
using Assets.Core.Models.PaintPatterns;
using Assets.Core.Models.PaintPatterns.View;
using Assets.Core.Models.Transport;
using UnityEngine;

namespace Client.UI.Common.Preview.RewardPreviewViewDescription.PreviewObjectController
{
    public class TransportSkinPreviewObjectController<T> : BaseCoreController, IPreviewObjectController, global::Common.ReactCore.IController where T : TransportRendererController
    {
        private readonly GameManager _manager;
        private readonly Transform _root;
        private readonly TransportModel _transportModel;
        private readonly PaintPatternView _patternView;
        private T _rendererController;

        // PORTED_RVA: 0x7c6c200
        public float PreviewScale => _patternView.TooltipPreviewScale;

        // PORTED_RVA: 0x7c6c218
        public TransportSkinPreviewObjectController(GameManager manager, string skinId, Transform root)
        {
            _manager = manager;
            _root = root;
            TransportPattern pattern = _manager.Player.Transport.TransportPatterns.GetPattern(skinId);
            _transportModel = _manager.Player.Transport.Get<TransportModel>(pattern.TransportId);
            _patternView = pattern.ViewDescription;
        }

        // PORTED_RVA: 0x7c6c320
        protected override void OnActivate()
        {
            _rendererController = PreviewHelper.GetTransportPreview<T>(_manager, _transportModel, _patternView, _root);
            _rendererController.Init(_transportModel, _manager);
            _rendererController.SetTransportView(_patternView.ViewKey, _patternView.TextureKey);
        }

        // PORTED_RVA: 0x7c6c3a0
        protected override void OnDeactivate()
        {
            _rendererController.Dispose();
            Object.Destroy(_rendererController.gameObject);
        }
    }
}
