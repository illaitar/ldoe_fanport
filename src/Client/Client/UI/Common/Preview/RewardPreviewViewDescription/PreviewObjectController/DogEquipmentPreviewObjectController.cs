using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Common.ReactCore;
using Extensions;
using UnityEngine;

namespace Client.UI.Common.Preview.RewardPreviewViewDescription.PreviewObjectController
{
    public class DogEquipmentPreviewObjectController : BaseCoreController, IPreviewObjectController, IController
    {
        private readonly GameManager _manager;
        private readonly Transform _root;
        private readonly FurniturePreviewViewDescription _previewDescription;
        private GameObject _dogEquipmentPreviewGameObject;

        public (Vector3, Vector3) PreviewTransformData => (_previewDescription.PreviewScale, _previewDescription.PreviewRotation);

        public DogEquipmentPreviewObjectController(GameManager manager, string stack, Transform root, bool usePopUpParams = false)
        {
            _manager = manager;
            _root = root;
            InventoryStackView stackView = _manager.References.InventoryStackViews[stack];
            _previewDescription = usePopUpParams ? stackView.PopUpPreview : stackView.Preview;
        }

        protected override void OnActivate()
        {
            GameObject prefab = _manager.LoadManager.GetLoader(LoaderType.Builder).Get<GameObject>(_previewDescription.PreviewPrefabBundle);
            _dogEquipmentPreviewGameObject = Object.Instantiate(prefab, _root, false);
            _dogEquipmentPreviewGameObject.ChangeLayers(_root.gameObject.layer);
            _dogEquipmentPreviewGameObject.transform.localPosition = _previewDescription.PreviewOffset;
        }

        protected override void OnDeactivate()
        {
            Object.Destroy(_dogEquipmentPreviewGameObject);
        }
    }
}
