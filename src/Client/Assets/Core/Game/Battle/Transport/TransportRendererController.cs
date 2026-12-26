// PORTED_CLASS: Assets.Core.Game.Battle.Transport.TransportRendererController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Transport
{
    public abstract class TransportRendererController : global::Assets.Core.Game.ControllerBase
    {
        [global::UnityEngine.SerializeField]
        protected global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Transport.IdentifiedRenderer> _additionalRenderers;
        [global::UnityEngine.SerializeField]
        protected global::UnityEngine.SkinnedMeshRenderer _renderer;
        protected global::Assets.Core.Game.Battle.Transport.TransportAssetsContainerSo _viewContainer;
        protected readonly global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Game.Battle.Transport.IdentifiedRenderer> _additionalRenderersDictionary;
        protected global::UnityEngine.MaterialPropertyBlock _materialPropertyBlock;
        protected global::Assets.Core.Models.Transport.TransportModel _model;
        protected global::Assets.Core.Manager.GameManager _manager;
        private string _viewKey;

        // PORTED_RVA: 0x4a57ab0
        public global::UnityEngine.SkinnedMeshRenderer Renderer => _renderer;

        // PORTED_RVA: 0x4a57ab8
        // PORTED_RVA: 0x4a57ac0
        public global::System.Collections.Generic.List<global::UnityEngine.Renderer> AdditionalRenderers { get; private set; }

        // PORTED_RVA: 0x4a506fc
        public void Init(global::Assets.Core.Models.Transport.TransportModel model, global::Assets.Core.Manager.GameManager manager)
        {
            if (InitedController)
            {
                return;
            }

            CallInited();
            _model = model;
            _viewContainer = manager.References.TransportAssetsContainer;
            _manager = manager;
            _materialPropertyBlock = new global::UnityEngine.MaterialPropertyBlock();
            InitAdditionalRenderers();
            OnInit();
        }

        // PORTED_RVA: 0x4a55a00
        public void SetTransportView(string viewKey, string textureId)
        {
            _viewKey = viewKey;
            OnSetTransportView(viewKey, textureId);
        }

        public abstract void OnSetTransportView(string viewKey, string textureId);
        protected abstract void OnInit();

        // PORTED_RVA: 0x4a57ac8
        private void InitAdditionalRenderers()
        {
            AdditionalRenderers = new global::System.Collections.Generic.List<global::UnityEngine.Renderer>();
            foreach (global::Assets.Core.Game.Battle.Transport.IdentifiedRenderer entry in _additionalRenderers)
            {
                _additionalRenderersDictionary.Add(entry.Id, entry);
                AdditionalRenderers.Add(entry.Renderer);
            }
        }

        // PORTED_RVA: 0x4a57d14
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            CallDisposed();
            if (!string.IsNullOrEmpty(_viewKey))
            {
                _viewContainer.ReleaseTransportViewAsset(_manager.LoadManager, _viewKey);
            }

            _additionalRenderersDictionary.Clear();
        }

        // PORTED_RVA: 0x4a57db0
        protected TransportRendererController()
        {
            _additionalRenderers = new global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Transport.IdentifiedRenderer>();
            _additionalRenderersDictionary = new global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Game.Battle.Transport.IdentifiedRenderer>();
        }
    }
}
