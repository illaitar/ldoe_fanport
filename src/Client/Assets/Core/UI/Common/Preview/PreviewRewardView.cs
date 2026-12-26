using Assets.Core.Any.Tween;
using Assets.Core.Extensions;
using Assets.Core.Game.UI.State;
using Assets.Core.Models.Characters.Views;
using Assets.Core.UI.Common.RawImageModel;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Extensions;

namespace Assets.Core.UI.Common.Preview
{
    public class PreviewRewardView : ViewBase, IPreviewRewardView
    {
        [SerializeField]
        private Transform _previewRoot;
        [SerializeField]
        private float _startAnimationRotationDiff = 15f;
        [SerializeField]
        private StateElementBase _previewState;
        [Space]
        [SerializeField]
        private Vector3 _characterScale;
        [SerializeField]
        private Vector3 _backpackRotation = Vector3.zero;
        [SerializeField]
        private Vector3 _underwearRotation = new Vector3(0f, 180f, 0f);
        [Space]
        [SerializeField]
        private Vector3 _bikeScale;
        [SerializeField]
        private Vector3 _bikeStartRotation;
        [Space]
        [SerializeField]
        private float _weaponScale = 0.375f;
        [Space]
        [SerializeField]
        private Vector3 _furnitureScale;
        [Space]
        [SerializeField]
        private Vector3 _puppyScale;
        [SerializeField]
        private Vector3 _puppyStartRotation = new Vector3(0f, 150f, 0f);
        [SerializeField]
        private Vector3 _atvScale;
        [SerializeField]
        private Vector3 _atvStartRotation = new Vector3(0f, 150f, 0f);
        [Space]
        [SerializeField]
        private Vector3 _dogEquipmentScale;
        [Space]
        [SerializeField]
        private GameObject _imageRoot;
        [SerializeField]
        private Image _image;
        [SerializeField]
        private CustomText _amountText;

        // PORTED_RVA: 0x53efa2c
        public Transform PreviewRoot => _previewRoot;

        // PORTED_RVA: 0x53efa34
        // PORTED_RVA: 0x53efa3c
        [field: SerializeField]
        public HeroRotation Rotator { get; private set; }

        // PORTED_RVA: 0x53efa44
        // PORTED_RVA: 0x53efa4c
        [field: SerializeField]
        public RotateAnimation StartRotateAnimation { get; private set; }

        // PORTED_RVA: 0x53efa54
        // PORTED_RVA: 0x53efa5c
        [field: SerializeField]
        public bool NeedStartRotation { get; private set; }

        // PORTED_RVA: 0x53efa64
        // PORTED_RVA: 0x53efa6c
        [field: SerializeField]
        public RawImageModelContainer ModelRenderer { get; private set; }

        // PORTED_RVA: 0x53efa74
        // PORTED_RVA: 0x53efa7c
        [field: SerializeField]
        public bool DrawCharacterPreview { get; private set; }

        // PORTED_RVA: 0x53efa84
        // PORTED_RVA: 0x53efa8c
        [field: SerializeField]
        public bool DrawBikePreview { get; private set; }

        // PORTED_RVA: 0x53efa94
        // PORTED_RVA: 0x53efa9c
        [field: SerializeField]
        public bool DrawWeaponPreview { get; private set; }

        // PORTED_RVA: 0x53efaa4
        // PORTED_RVA: 0x53efaac
        [field: SerializeField]
        public bool DrawFurniturePreview { get; private set; }

        // PORTED_RVA: 0x53efab4
        // PORTED_RVA: 0x53efabc
        [field: SerializeField]
        public bool DrawPuppyPreview { get; private set; }

        // PORTED_RVA: 0x53efac4
        // PORTED_RVA: 0x53efacc
        [field: SerializeField]
        public bool DrawAtvPreview { get; private set; }

        // PORTED_RVA: 0x53efad4
        // PORTED_RVA: 0x53efadc
        [field: SerializeField]
        public bool DrawDogEquipmentPreview { get; private set; }

        // PORTED_RVA: 0x53efae4
        // PORTED_RVA: 0x53efaec
        [field: SerializeField]
        public bool DrawBigImage { get; private set; }

        // PORTED_RVA: 0x53efaf4
        public void Reset()
        {
            _imageRoot.SetSafeActive(false);
        }

        // PORTED_RVA: 0x53efb04
        public void DrawImage(Sprite sprite, string amount)
        {
            _imageRoot.SetSafeActive(true);
            _image.sprite = sprite;
            _amountText.text = amount;
        }

        // PORTED_RVA: 0x53efb5c
        public void UpdateCharacterPreview(string skinCategory)
        {
            _previewRoot.localScale = _characterScale;
            Vector3 rotation = skinCategory == SkinCategories.BACKPACK ? _backpackRotation : _underwearRotation;
            Rotator.Root.localRotation = Quaternion.Euler(rotation);
            PrepareStartRotation(rotation);
        }

        // PORTED_RVA: 0x53efd38
        public void UpdateBikePreview(float scaleModifier)
        {
            _previewRoot.localScale = _bikeScale * scaleModifier;
            Rotator.Root.localRotation = Quaternion.Euler(_bikeStartRotation);
            PrepareStartRotation(_bikeStartRotation);
        }

        // PORTED_RVA: 0x53efde4
        public void UpdateAtvPreview(float scaleModifier)
        {
            _previewRoot.localScale = _atvScale * scaleModifier;
            Rotator.Root.localRotation = Quaternion.Euler(_atvStartRotation);
            PrepareStartRotation(_atvStartRotation);
        }

        // PORTED_RVA: 0x53efe90
        public void UpdateWeaponPreview(float scale)
        {
            _previewRoot.localScale = Vector3.one * (_weaponScale * scale);
            Rotator.Root.localRotation = Quaternion.Euler(Vector3.zero);
            PrepareStartRotation(Vector3.zero);
        }

        // PORTED_RVA: 0x53effbc
        public void UpdateFurniturePreview(Vector3 scaleModifier, Vector3 previewRotation)
        {
            _previewRoot.localScale = Vector3.Scale(_furnitureScale, scaleModifier);
            Vector3 rotation = new Vector3(0f, previewRotation.y, 0f);
            Rotator.Root.localRotation = Quaternion.Euler(rotation);
            PrepareStartRotation(rotation);
        }

        // PORTED_RVA: 0x53f0064
        public void UpdateDogEquipmentPreview(Vector3 scaleModifier, Vector3 previewRotation)
        {
            _previewRoot.localScale = Vector3.Scale(_dogEquipmentScale, scaleModifier);
            Vector3 rotation = new Vector3(0f, previewRotation.y, 0f);
            Rotator.Root.localRotation = Quaternion.Euler(rotation);
            PrepareStartRotation(rotation);
        }

        // PORTED_RVA: 0x53f010c
        public void UpdatePuppyPreview()
        {
            _previewRoot.localScale = _puppyScale;
            Rotator.Root.localRotation = Quaternion.Euler(_puppyStartRotation);
            PrepareStartRotation(_puppyStartRotation);
        }

        // PORTED_RVA: 0x53efc8c
        private void PrepareStartRotation(Vector3 rotationVector)
        {
            StartRotateAnimation.From = rotationVector - Vector3.up * _startAnimationRotationDiff;
            StartRotateAnimation.To = rotationVector;
        }

        // PORTED_RVA: 0x53f01ac
        public void UpdateRewardState(int state)
        {
            _previewState.State = state;
        }

        // PORTED_RVA: 0x53f01c8
        public void UpdateWithCustomPosition(Vector2 anchorPosition, Vector3 rotation, Vector3 scale)
        {
            RectTransform rectTransform = _previewRoot as RectTransform;
            if (rectTransform == null)
            {
                return;
            }
            rectTransform.anchoredPosition = anchorPosition;
            rectTransform.localRotation = Quaternion.Euler(rotation);
            rectTransform.localScale = scale;
        }

        // PORTED_RVA: 0x53f0314
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x53f0318
        protected override void OnDispose()
        {
        }

        // PORTED_RVA: 0x53f031c
        public PreviewRewardView()
        {
        }
    }
}
