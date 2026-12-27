// PORTED_CLASS: Assets.Core.Game.Dialogs.Expeditions.MercenariesTransportViewController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Extensions;

namespace Assets.Core.Game.Dialogs.Expeditions
{
    public class MercenariesTransportViewController : global::Assets.Core.Game.ControllerBase
    {
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Transform _rootPlacer;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.UI.Common.RawImageModel.RawImageModelContainer _modelRenderer;
        [global::UnityEngine.SerializeField]
        private float _scale;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Vector3 _startOffset;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Vector3 _startRotation;
        private global::Assets.Core.Manager.GameManager _manager;
        private global::UnityEngine.GameObject _previewModelGameObject;
        // PORTED_RVA: 0x5190cb8
        public void Init(global::Assets.Core.Manager.GameManager manager)
        {
            if (InitedController)
            {
                return;
            }

            CallInited();
            _manager = manager;
        }

        // PORTED_RVA: 0x5192134
        public void SetupNewModel(global::Assets.Core.Game.Dialogs.BattlerGarage.BattlerTransportPreviewDescription preview)
        {
            DisposeCurrentModel();
            InstantiateModel(preview);
            _modelRenderer.StartRender(false, null);
        }

        // PORTED_RVA: 0x5194390
        private void InstantiateModel(global::Assets.Core.Game.Dialogs.BattlerGarage.BattlerTransportPreviewDescription preview)
        {
            if (!InitedController)
            {
                return;
            }

            global::UnityEngine.GameObject prefab = _manager.LoadManager.GetLoader(global::Assets.Core.Manager.LoaderType.Other)
                .Get<global::UnityEngine.GameObject>(preview.PreviewPrefab);
            _previewModelGameObject = global::UnityEngine.Object.Instantiate(prefab, _rootPlacer, false);
            _previewModelGameObject.transform.localPosition += _startOffset;
            _previewModelGameObject.transform.localScale = global::UnityEngine.Vector3.one * _scale;
            _previewModelGameObject.transform.eulerAngles = _startRotation;
            global::Extensions.GameObjectExtension.SetLayerRecursive(_previewModelGameObject, global::UnityEngine.LayerMask.NameToLayer("UIRenderTexture"));
            _previewModelGameObject.GetComponent<global::Assets.Core.Game.Battle.Location.BusContainer>().UpdateGradeView(preview.GradeView);
        }

        // PORTED_RVA: 0x51945c8
        private void OnEnable()
        {
            if (!InitedController || _previewModelGameObject == null)
            {
                return;
            }

            _modelRenderer.StartRender(false, null);
        }

        // PORTED_RVA: 0x519465c
        private void OnDisable()
        {
            if (!InitedController)
            {
                return;
            }

            _modelRenderer.InterruptRender();
        }

        // PORTED_RVA: 0x5194324
        private void DisposeCurrentModel()
        {
            global::UnityEngine.Object.Destroy(_previewModelGameObject);
            _previewModelGameObject = null;
        }

        // PORTED_RVA: 0x5194680
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            _modelRenderer.InterruptRender();
            CallDisposed();
            DisposeCurrentModel();
        }

        // PORTED_RVA: 0x51946c4
        public MercenariesTransportViewController()
        {
            _scale = 140f;
            _startOffset = global::UnityEngine.Vector3.zero;
            _startRotation = global::UnityEngine.Vector3.zero;
        }
    }
}
