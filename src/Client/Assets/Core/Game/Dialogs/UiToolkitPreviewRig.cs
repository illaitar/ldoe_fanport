// PORTED_CLASS: Assets.Core.Game.Dialogs.UiToolkitPreviewRig
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Any.Tween;
using Assets.Core.Extensions;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.UI.Common.Preview;
using Assets.Core.UI.Common.RawImageModel;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class UiToolkitPreviewRig : IPreviewRewardView
    {
        // PORTED_RVA: 0x4d46dd4
        private static readonly Vector3 HolderPosition = new Vector3(0f, 20000f, 0f);
        private readonly GameObject _holder;
        private readonly PreviewRewardView _view;
        private PreviewRewardController _preview;
        private ValueTuple<Vector2, Vector2, Vector2, Vector2> _previewBoxState;

        // PORTED_RVA: 0x4d463e8
        public bool IsDestroyed => _holder == null || _view == null;

        // PORTED_RVA: 0x4d46460
        // PORTED_RVA: 0x4d46468
        public string RewardKey { get; private set; }

        // PORTED_RVA: 0x4d46470
        // PORTED_RVA: 0x4d46478
        public bool Is3d { get; private set; }

        // PORTED_RVA: 0x4d46480
        // PORTED_RVA: 0x4d46488
        public int RewardState { get; private set; }

        // PORTED_RVA: 0x4d46490
        // PORTED_RVA: 0x4d46498
        public Sprite Image { get; private set; }

        // PORTED_RVA: 0x4d464a0
        // PORTED_RVA: 0x4d464a8
        public string ImageAmount { get; private set; }

        // PORTED_RVA: 0x4d466b0
        // PORTED_RVA: 0x4d466bc
        public Vector3 BaseScale { get; private set; }

        // PORTED_RVA: 0x4d46680
        public Transform PreviewRoot => _view.PreviewRoot;

        // PORTED_RVA: 0x4d46698
        private RectTransform PreviewBox => _view.PreviewRoot as RectTransform;

        // PORTED_RVA: 0x4d46b40
        public HeroRotation Rotator => _view.Rotator;

        // PORTED_RVA: 0x4d46b58
        public RotateAnimation StartRotateAnimation => _view.StartRotateAnimation;

        // PORTED_RVA: 0x4d46b70
        public RawImageModelContainer ModelRenderer => _view.ModelRenderer;

        // PORTED_RVA: 0x4d46b88
        public bool NeedStartRotation => _view.NeedStartRotation;

        // PORTED_RVA: 0x4d46ba0
        public bool DrawCharacterPreview => _view.DrawCharacterPreview;

        // PORTED_RVA: 0x4d46bb8
        public bool DrawBikePreview => _view.DrawBikePreview;

        // PORTED_RVA: 0x4d46bd0
        public bool DrawAtvPreview => _view.DrawAtvPreview;

        // PORTED_RVA: 0x4d46be8
        public bool DrawWeaponPreview => _view.DrawWeaponPreview;

        // PORTED_RVA: 0x4d46c00
        public bool DrawFurniturePreview => _view.DrawFurniturePreview;

        // PORTED_RVA: 0x4d46c18
        public bool DrawPuppyPreview => _view.DrawPuppyPreview;

        // PORTED_RVA: 0x4d46c30
        public bool DrawDogEquipmentPreview => _view.DrawDogEquipmentPreview;

        // PORTED_RVA: 0x4d46c48
        public bool DrawBigImage => _view.DrawBigImage;

        // PORTED_RVA: 0x4d46238
        public UiToolkitPreviewRig(GameObject prefab)
        {
            _holder = new GameObject("UiToolkitPreviewRig", typeof(RectTransform), typeof(Canvas));
            _holder.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;
            _holder.SetActive(false);
            UnityEngine.Object.DontDestroyOnLoad(_holder);
            _holder.transform.position = HolderPosition;
            GameObject instance = UnityEngine.Object.Instantiate(prefab, _holder.transform);
            _view = instance.GetComponent<PreviewRewardView>();
            RectTransform previewBox = PreviewBox;
            if (previewBox != null)
            {
                _previewBoxState = new ValueTuple<Vector2, Vector2, Vector2, Vector2>(
                    previewBox.anchorMin,
                    previewBox.anchorMax,
                    previewBox.pivot,
                    previewBox.anchoredPosition);
            }
        }

        // PORTED_RVA: 0x4d464b0
        public void Build(
            GameManager manager,
            SingleRewardInfo rewardInfo,
            IDictionary<string, string> rewardsImages,
            string settingsId,
            bool usePopUpParams,
            string rewardKey)
        {
            Clear();
            RewardKey = rewardKey;
            _preview = new PreviewRewardController(manager, this, rewardInfo, rewardsImages, settingsId, global::Assets.Core.Game.Shop.Constructor.ShopConstructorItemType.Sprite);
            _preview.UsePopUpParams = usePopUpParams;
            _preview.Activate();
            RectTransform previewBox = PreviewBox;
            if (previewBox != null)
            {
                _previewBoxState = new ValueTuple<Vector2, Vector2, Vector2, Vector2>(
                    previewBox.anchorMin,
                    previewBox.anchorMax,
                    previewBox.pivot,
                    previewBox.anchoredPosition);
            }
            if (Is3d)
            {
                BaseScale = PreviewRoot.localScale;
            }
        }

        // PORTED_RVA: 0x4d4670c
        public void SetPreviewPosition(UiToolkitPreviewPosition position)
        {
            RectTransform previewBox = PreviewBox;
            if (!position.IsSet)
            {
                previewBox.anchorMin = _previewBoxState.Item1;
                previewBox.anchorMax = _previewBoxState.Item2;
                previewBox.pivot = _previewBoxState.Item3;
                previewBox.anchoredPosition = _previewBoxState.Item4;
                return;
            }

            float anchorX;
            float offsetX;
            if (position.AlignX == BackgroundPositionKeyword.Right)
            {
                anchorX = 1f;
                offsetX = -position.OffsetX;
            }
            else if (position.AlignX == BackgroundPositionKeyword.Left)
            {
                anchorX = 0f;
                offsetX = position.OffsetX;
            }
            else
            {
                anchorX = 0.5f;
                offsetX = position.OffsetX;
            }

            float anchorY;
            float offsetY;
            if (position.AlignY == BackgroundPositionKeyword.Bottom)
            {
                anchorY = 0f;
                offsetY = position.OffsetY;
            }
            else if (position.AlignY == BackgroundPositionKeyword.Top)
            {
                anchorY = 1f;
                offsetY = -position.OffsetY;
            }
            else
            {
                anchorY = 0.5f;
                offsetY = -position.OffsetY;
            }

            Vector2 anchor = new Vector2(anchorX, anchorY);
            previewBox.anchorMin = anchor;
            previewBox.anchorMax = anchor;
            previewBox.pivot = anchor;
            previewBox.anchoredPosition = new Vector2(offsetX, offsetY);
        }

        // PORTED_RVA: 0x4d468f0
        public void Clear()
        {
            if (_preview != null)
            {
                SetPreviewPosition(default);
                _preview.Deactivate();
            }

            _preview = null;
            RewardKey = null;
        }

        // PORTED_RVA: 0x4d4695c
        public void Destroy()
        {
            Clear();
            UnityEngine.Object.Destroy(_holder);
        }

        // PORTED_RVA: 0x4d469c0
        public void SetActive(bool isActive)
        {
            if (!isActive)
            {
                RawImageModelContainer[] renderers = _holder.GetComponentsInChildren<RawImageModelContainer>(true);
                for (int i = 0; i < renderers.Length; i++)
                {
                    renderers[i].InterruptRender();
                }
            }

            _holder.SetActive(isActive);
        }

        // PORTED_RVA: 0x4d46a84
        public void SetSize(Vector2 size)
        {
            (_holder.GetComponentInChildren<Canvas>()?.transform as RectTransform).sizeDelta = size;
            ((RectTransform)_view.transform).sizeDelta = size;
        }

        // PORTED_RVA: 0x4d46c60
        public void Reset()
        {
            _view.Reset();
            Is3d = true;
            Image = null;
            ImageAmount = string.Empty;
        }

        // PORTED_RVA: 0x4d46cb8
        public void DrawImage(Sprite sprite, string amount)
        {
            _view.DrawImage(sprite, amount);
            Is3d = false;
            Image = sprite;
            ImageAmount = amount;
        }

        // PORTED_RVA: 0x4d46d0c
        public void UpdateCharacterPreview(string skinCategory)
        {
            _view.UpdateCharacterPreview(skinCategory);
        }

        // PORTED_RVA: 0x4d46d24
        public void UpdateBikePreview(float scaleModifier)
        {
            _view.UpdateBikePreview(scaleModifier);
        }

        // PORTED_RVA: 0x4d46d3c
        public void UpdateAtvPreview(float scaleModifier)
        {
            _view.UpdateAtvPreview(scaleModifier);
        }

        // PORTED_RVA: 0x4d46d54
        public void UpdateWeaponPreview(float scale)
        {
            _view.UpdateWeaponPreview(scale);
        }

        // PORTED_RVA: 0x4d46d6c
        public void UpdateFurniturePreview(Vector3 scaleModifier, Vector3 previewRotation)
        {
            _view.UpdateFurniturePreview(scaleModifier, previewRotation);
        }

        // PORTED_RVA: 0x4d46d84
        public void UpdateDogEquipmentPreview(Vector3 scaleModifier, Vector3 previewRotation)
        {
            _view.UpdateDogEquipmentPreview(scaleModifier, previewRotation);
        }

        // PORTED_RVA: 0x4d46d9c
        public void UpdatePuppyPreview()
        {
            _view.UpdatePuppyPreview();
        }

        // PORTED_RVA: 0x4d46db4
        public void UpdateRewardState(int state)
        {
            RewardState = state;
            _view.UpdateRewardState(state);
        }
    }
}
