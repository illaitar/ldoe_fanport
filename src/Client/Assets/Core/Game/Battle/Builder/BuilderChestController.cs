// PORTED_CLASS: Assets.Core.Game.Battle.Builder.BuilderChestController
using System.Collections.Generic;
using Assets.Core.Game.Battle.NotifyMarkers;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Content;
using UnityEngine;

namespace Assets.Core.Game.Battle.Builder
{
    public class BuilderChestController : FurnitureStructureController
    {
        [SerializeField]
        private GradebleBuilderChestAssistent _chestIconAssistent;
        private BuilderChestStructureContainer _container;
        private ChestPaintViews _chestColors;
        private MaterialPropertyBlock _materialPropertyBlock;
        private NotifyMarkerController _hackedNotify;
        private string _contentCategory;
        private bool _updateChestIcon;
        private float _updateChestIconTimer;
        private string _colorId;

        // PORTED_RVA: 0x4bf23f8
        // PORTED_RVA: 0x4bf2400
        public IContainerFurnitureBuilding Chest { get; private set; }

        // PORTED_RVA: 0x4bf2410
        protected virtual Vector3 LidClosedRotation => Vector3.zero;

        // PORTED_RVA: 0x4bf2454
        protected override void OnInit()
        {
            base.OnInit();
            _container = (BuilderChestStructureContainer)Container;
            _chestColors = new ChestPaintViews(Manager.References.ContentViews["chest_colors"].ParamsNode);
        }

        // PORTED_RVA: 0x4bf25b0
        protected override void OnAttach()
        {
            base.OnAttach();
            Chest = (IContainerFurnitureBuilding)FurnitureBuilding;
            Chest.Changed += ChestOnChanged;
            Chest.UnlockModel.OnChanged += OnUnlockModelChanged;
            _contentCategory = GetContentCategory();
            _materialPropertyBlock = new MaterialPropertyBlock();
            SetChestColor(Chest.ColorId);
            UpdateLidOpen(Chest.UnlockModel.IsUnlocked);
            if (_container.ChestViewStateController)
            {
                _container.ChestViewStateController.Init(Manager, this, StructureView.ChestViewStatesDescription, Chest);
            }
        }

        // PORTED_RVA: 0x4bf3274
        public override void UpdateView()
        {
            if (_container.ChestViewStateController)
            {
                _container.ChestViewStateController.UpdateChestViewState();
            }
        }

        // PORTED_RVA: 0x4bf3304
        private void Update()
        {
            if (!_updateChestIcon)
            {
                return;
            }

            if (DecreaseUpdateIconTimer(Time.deltaTime) < 0f)
            {
                string contentCategory = GetContentCategory();
                if (contentCategory != _contentCategory)
                {
                    _contentCategory = contentCategory;
                    UpdateChestIcon();
                }
            }
        }

        // PORTED_RVA: 0x4bf3388
        private float DecreaseUpdateIconTimer(float delta)
        {
            _updateChestIconTimer -= delta;
            return _updateChestIconTimer;
        }

        // PORTED_RVA: 0x4bf2988
        private string GetContentCategory()
        {
            var counts = new Dictionary<string, int>();
            foreach (var inventory in Chest.Inventories.InventoryParts)
            {
                foreach (var cell in inventory.Cells)
                {
                    if (!cell.IsEmpty())
                    {
                        string tag = cell.Stack.GetDescription().ContentCategoryTag;
                        if (counts.ContainsKey(tag))
                        {
                            counts[tag] = counts[tag] + 1;
                        }
                        else
                        {
                            counts[tag] = 1;
                        }
                    }
                }
            }

            string result = string.Empty;
            int max = -1;
            foreach (var pair in counts)
            {
                if (!string.IsNullOrEmpty(pair.Key) && pair.Value > max)
                {
                    result = pair.Key;
                    max = pair.Value;
                }
            }

            return result;
        }

        // PORTED_RVA: 0x4bf3398
        private void OnUnlockModelChanged(bool state)
        {
            UpdateLidOpen(state);
        }

        // PORTED_RVA: 0x4bf3104
        private void UpdateLidOpen(bool state)
        {
            if (_container.LidTransform != null)
            {
                _container.LidTransform.localRotation = Quaternion.Euler(state ? _container.LidOpenRotation : LidClosedRotation);
            }

            if (_container.LidUnlockState != null)
            {
                _container.LidUnlockState.State = state ? 1 : 0;
            }

            if (BuilderController.BattleController.IsHome)
            {
                ShowNotify(state);
            }
        }

        // PORTED_RVA: 0x4bf339c
        protected void ShowNotify(bool state)
        {
            if (!state)
            {
                if (_hackedNotify != null)
                {
                    _hackedNotify.Dispose();
                }

                _hackedNotify = null;
                return;
            }

            var battleUi = BuilderController.BattleController.BattleUiController;
            _hackedNotify = Manager.CacheManager.Take<NotifyMarkerController>(CacheType.Object, "chest_hacked_notify");
            _hackedNotify.Init(Manager, battleUi.MainCanvas, battleUi.Container.MainCamera);
            _hackedNotify.Show(CachedTransform, 1f, Vector3.up * 130f + Vector3.left * 45f);
        }

        // PORTED_RVA: 0x4bf35c0
        private void ChestOnChanged(IBuilding building)
        {
            if (_colorId != Chest.ColorId)
            {
                SetChestColor(Chest.ColorId);
            }

            ScheduleUpdateContentIcon();
            UpdateView();
        }

        // PORTED_RVA: 0x4bf372c
        private void ScheduleUpdateContentIcon()
        {
            if (!_updateChestIcon)
            {
                _updateChestIcon = true;
                _updateChestIconTimer = 0.25f;
            }
        }

        // PORTED_RVA: 0x4bf374c
        protected virtual void UpdateChestIcon()
        {
            if (!BattleController.IsHome)
            {
                return;
            }

            _updateChestIcon = false;
            _chestIconAssistent.ChangeState(_contentCategory, _colorId);
        }

        // PORTED_RVA: 0x4bf3790
        protected virtual void SetChestColor(string colorId)
        {
            _colorId = colorId;
            if (string.IsNullOrEmpty(colorId))
            {
                return;
            }

            _materialPropertyBlock.SetColor("_Color", _chestColors[_colorId].Color32);
            foreach (var renderer in Container.Renderers)
            {
                renderer.SetPropertyBlock(_materialPropertyBlock);
            }

            UpdateChestIcon();
        }

        // PORTED_RVA: 0x4bf39a0
        public override void Dispose()
        {
            ShowNotify(false);
            if (Chest != null)
            {
                Chest.Changed -= ChestOnChanged;
                Chest.UnlockModel.OnChanged -= OnUnlockModelChanged;
            }

            if (_container.ChestViewStateController)
            {
                _container.ChestViewStateController.Dispose();
            }

            base.Dispose();
        }

        // PORTED_RVA: 0x4bf3be0
        public BuilderChestController()
        {
        }
    }
}
