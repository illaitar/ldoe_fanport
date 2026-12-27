// PORTED_CLASS: Assets.Core.Game.Dialogs.BattlerGarage.TransportModel.BattlerTransportViewController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle.Location;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Dialogs.Mercenaries.Descriptions;
using Assets.Core.Manager;
using Assets.Core.UI.Common.RawImageModel;
using Extensions;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Models.Model.Battler.Transport.Data;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.BattlerGarage.TransportModel
{
    public class BattlerTransportViewController : ControllerBase
    {
        [SerializeField]
        private Transform _rootPlacer;
        [SerializeField]
        private RawImageModelContainer _modelRenderer;
        private GameManager _manager;
        private GameObject _previewModelGameObject;
        private BattlerTransportViewModel _battlerGarageViewModel;

        // PORTED_RVA: 0x52ab7d8
        public void Init(GameManager manager, BattlerTransportViewModel barracksMercenaryViewModel)
        {
            if (InitedController)
            {
                return;
            }

            CallInited();
            _manager = manager;
            _battlerGarageViewModel = barracksMercenaryViewModel;
            _battlerGarageViewModel.TransportSelection.Selected += OnTransportSelected;
            _manager.Player.NewMercenaries.TransportUpdated += OnTransportCollectionUpdated;
        }

        // PORTED_RVA: 0x52ae4c4
        private void OnTransportCollectionUpdated()
        {
            DisposeCurrentModel();
            InstantiateModel(_battlerGarageViewModel.TransportSelection.Item);
        }

        // PORTED_RVA: 0x52ae9e0
        private void OnTransportSelected(Selection<NewMercenaryTransportDescription> self, NewMercenaryTransportDescription olditem, NewMercenaryTransportDescription newitem)
        {
            DisposeCurrentModel();
            InstantiateModel(newitem);
        }

        // PORTED_RVA: 0x52ae520
        private void DisposeCurrentModel()
        {
            _modelRenderer.InterruptRender();
            if (_previewModelGameObject != null)
            {
                Destroy(_previewModelGameObject);
                _previewModelGameObject = null;
            }
        }

        // PORTED_RVA: 0x52ae5d4
        private void InstantiateModel(NewMercenaryTransportDescription transportDescription)
        {
            if (transportDescription == null)
            {
                return;
            }

            IEither<IValue, IBattlerTransport> transport = _manager.Player.NewMercenaries.Transports.Get(transportDescription.Id);
            BattlerTransportPreviewDescription preview = transport.IsRight
                ? transportDescription.GetCurrentPreview(transport.AsRight)
                : transportDescription.Previews[0];

            GameObject prefab = _manager.LoadManager.GetLoader(LoaderType.Other).Get<GameObject>(preview.PreviewPrefab);
            _previewModelGameObject = Instantiate(prefab, _rootPlacer, false);
            _previewModelGameObject.transform.localPosition += preview.OffsetPosition;
            _previewModelGameObject.transform.localScale = Vector3.one * preview.Scale;
            _previewModelGameObject.transform.eulerAngles = preview.Rotation;
            _previewModelGameObject.SetLayerRecursive(LayerMask.NameToLayer("UIRenderTexture"));
            _previewModelGameObject.GetComponent<BusContainer>().UpdateGradeView(preview.GradeView);
            if (gameObject.activeInHierarchy)
            {
                _modelRenderer.StartRender(true, _manager.RenderTexturePool);
            }
        }

        // PORTED_RVA: 0x52aea08
        private void OnEnable()
        {
            if (InitedController && _previewModelGameObject != null)
            {
                _modelRenderer.StartRender(true, _manager.RenderTexturePool);
            }
        }

        // PORTED_RVA: 0x52aeaa4
        private void OnDisable()
        {
            if (InitedController)
            {
                _modelRenderer.InterruptRender();
            }
        }

        // PORTED_RVA: 0x52aeac8
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            CallDisposed();
            _battlerGarageViewModel.TransportSelection.Selected -= OnTransportSelected;
            _manager.Player.NewMercenaries.TransportUpdated -= OnTransportCollectionUpdated;
            _modelRenderer.InterruptRender();
            if (_previewModelGameObject != null)
            {
                Destroy(_previewModelGameObject);
                _previewModelGameObject = null;
            }
        }
    }
}
