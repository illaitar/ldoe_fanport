// PORTED_CLASS: Assets.Core.Game.Battle.Builder.BuilderController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Game.Battle.AnimationViews.GatheringActionViewNotify;
using Assets.Core.Game.Battle.Gui.BuilderUI.BuildButtons;
using Assets.Core.Game.Battle.Gui.BuilderUI.CategoryControllers;
using Assets.Core.Game.Battle.Gui.BuilderUI.Tabs;
using Assets.Core.Game.Battle.InputModule;
using Assets.Core.Game.Battle.Location.Generation.LocationTerrain;
using Assets.Core.Game.Battle.Location.MiniMap;
using Assets.Core.Game.Battle.Touch;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder;
using Assets.Core.Models.Builder.BuilderCategories.Descriptions;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Building.Views;
using Assets.Core.Models.Builder.BuildingCollections.GradableBuildings;
using Assets.Core.Models.Companions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.Price;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users;
using Client.Game.Visual;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace Assets.Core.Game.Battle.Builder
{
    public class BuilderController : ControllerBase
    {
        private readonly struct RoofTileHandles
        {
            public readonly RepeatedMeshRenderer.Handle Roof;
            public readonly RepeatedMeshRenderer.Handle MinimapIcon;

            // PORTED_RVA: 0x4c0443c
            public RoofTileHandles(RepeatedMeshRenderer.Handle roof, RepeatedMeshRenderer.Handle minimapIcon)
            {
                Roof = roof;
                MinimapIcon = minimapIcon;
            }
        }

        public BuilderContainer BuilderContainer;
        [Space]
        public Renderer FoundationGridRenderer;
        public Transform FoundationGridTransform;
        [Space]
        public Vector2 CameraScrollSpeed;
        private GameManager _manager;
        private LocationController _locationController;
        private static readonly int MainTexSt;
        private static readonly int SecondTexMask;
        private static readonly int SecondTexMaskTexelSize;
        private const byte MaskValueDisabled = 0;
        private const byte MaskValueLocked = 128;
        private const byte MaskValueNormal = 255;
        private Texture2D _foundationGridMask;
        private readonly Dictionary<StructureType, BuilderGrid> _grids;
        private Vector3 _followPosition;
        private Vector2 _swipeVector;
        private Vector2 _gridScale;
        private int _builderLayerMask;
        private Plane _groundPlane;
        private BuilderCellCoords? _startCoords;
        private BuilderCellCoords _selectCoords;
        private BuilderCellCoords? _movedSourceCoords;
        private int _movedSourceRotation;
        private BuilderStructureControllerBase _draftStructureController;
        private BuilderStructureControllerBase _selectedStructureController;
        private BuilderStructureControllerBase _movedSourceStructureController;
        private float _pinchStartDistanceValue;
        private readonly Vector2 _screenCenter;
        private const float RoofRenderCellSize = 10f;
        private Dictionary<(int, int), BuilderCellCoords> _roof;
        private readonly Dictionary<(int, int), RoofTileHandles> _roofTiles;
        private readonly List<(int, int)> _removedRoofKeys;
        private RepeatedMeshRenderer _roofRenderer;
        private MinimapIconController _roofMinimapIconTemplate;
        private int _roofGroup;
        private int _roofBatch;
        private int _roofMinimapGroup;
        private int _roofMinimapBatch;
        private bool _updateRoofProcess;
        private bool _updateRoofRequest;
        private bool _showRoofMinimap;
        private bool _showRoof;
        private bool _roofHiddenByPlayerInside;
        private ILocationAction _delayBuilder;
        private HashSet<string> _buildingFilterList;
        private BuilderRoofChecker _roofJob;
        private Selection<BuilderUiTabControllerBase> _builderTabSelection;
        private bool _canDragCamera;
        private IRequirementObserver _showRoofMinimapIconRequirementObserver;
        private bool _showRoofMinimapIconRequirementResult;

        // PORTED_RVA: 0x4bf3d80
        // PORTED_RVA: 0x4bf3e20
        public event Action BuilderModeChange;

        // PORTED_RVA: 0x4bf3ec0
        // PORTED_RVA: 0x4bf3f60
        public event Action BuilderCategoryChanged;

        // PORTED_RVA: 0x4bf4000
        // PORTED_RVA: 0x4bf40b0
        public event Action<BuilderSelector> BuilderItemSelected;

        // PORTED_RVA: 0x4bf4160
        // PORTED_RVA: 0x4bf4210
        public event Action<ECheckBuilding> DraftCreated;

        // PORTED_RVA: 0x4bf42c0
        // PORTED_RVA: 0x4bf4370
        public event Action<ECheckBuilding> DraftChanged;

        // PORTED_RVA: 0x4bf4328
        // PORTED_RVA: 0x4bf43d8
        public event Action DraftDestroyed;

        public Vector2 DynamicCameraScrollSpeed
        {
            // PORTED_RVA: 0x4bf43c8
            get => CameraScrollSpeed * BattleController.CameraSystemController.CameraDistance / 35f;
        }

        public bool HasDraft
        {
            // PORTED_RVA: 0x4bf4404
            get => _draftStructureController != null;
        }

        public bool HasMovedStructure
        {
            // PORTED_RVA: 0x4bf4464
            get => _movedSourceStructureController != null;
        }

        public bool IsRootShow
        {
            // PORTED_RVA: 0x4bf44c4
            get => _showRoof;
        }

        public bool IsRoofVisuallyEnabled
        {
            get => _roofRenderer != null && _roofGroup >= 0 && _roofRenderer.IsGroupEnabled(_roofGroup);
        }

        public bool BuilderMode { get; private set; }

        public BuilderStructureControllerBase DraftStructureController
        {
            // PORTED_RVA: 0x4bf44dc
            get => _draftStructureController;
        }

        public BuilderStructureControllerBase SelectedStructureController
        {
            // PORTED_RVA: 0x4bf44e4
            get => _selectedStructureController;
        }

        public BuilderStructureControllerBase MovedSourceStructureController
        {
            // PORTED_RVA: 0x4bf44ec
            get => _movedSourceStructureController;
        }

        public BattleController BattleController { get; private set; }
        public LocationModel LocationModel { get; private set; }
        public BuilderGridWall BuilderGridWall { get; private set; }
        public BuilderGridWallDecor BuilderGridWallDecor { get; private set; }
        public BuilderGridFurniture BuilderGridFurniture { get; private set; }
        public BuilderGridFoundation BuilderGridFoundation { get; private set; }

        public bool IsPlacingStructureState
        {
            // PORTED_RVA: 0x4bf4554
            get => _draftStructureController != null || _selectedStructureController != null || _movedSourceStructureController != null;
        }

        public string PlacingStructureId
        {
            // PORTED_RVA: 0x4bf4614
            get
            {
                if (_draftStructureController != null)
                {
                    return _draftStructureController.StructureView.Id;
                }
                if (_selectedStructureController != null)
                {
                    return _selectedStructureController.StructureView.Id;
                }
                if (_movedSourceStructureController != null)
                {
                    return _movedSourceStructureController.StructureView.Id;
                }
                return null;
            }
        }

        public BuilderCellCoords SelectCoords
        {
            // PORTED_RVA: 0x4bf4660
            get => _selectCoords;
        }

        // PORTED_RVA: 0x4c0436c
        static BuilderController()
        {
            MainTexSt = Shader.PropertyToID("_MainTex_ST");
            SecondTexMask = Shader.PropertyToID("_SecondTexMask");
            SecondTexMaskTexelSize = Shader.PropertyToID("_SecondTexMask_TexelSize");
        }

        // PORTED_RVA: 0x4c04170
        public BuilderController()
        {
            CameraScrollSpeed = new Vector2(35f, 50f);
            _grids = new Dictionary<StructureType, BuilderGrid>();
            _screenCenter = new Vector2(0.5f, 0.6f);
            _roof = new Dictionary<(int, int), BuilderCellCoords>();
            _roofTiles = new Dictionary<(int, int), RoofTileHandles>();
            _removedRoofKeys = new List<(int, int)>();
            _roofGroup = -1;
            _roofBatch = -1;
            _roofMinimapGroup = -1;
            _roofMinimapBatch = -1;
            _buildingFilterList = new HashSet<string>();
            _canDragCamera = true;
            _showRoofMinimapIconRequirementResult = true;
        }

        // PORTED_RVA: 0x4bf466c
        public IEnumerator Init(GameManager manager, BattleController battleController, LocationModel location, LocationController locationController)
        {
            _manager = manager;
            BattleController = battleController;
            LocationModel = location;
            _locationController = locationController;

            BuilderGridFoundation = new BuilderGridFoundation(LocationModel.BuilderModel.Description.DefaultFoundation);
            BuilderGridFoundation.Init(_manager, this, LocationModel, _locationController);
            BuilderGridWall = new BuilderGridWall();
            BuilderGridWall.Init(_manager, this, LocationModel, _locationController, BuilderGridFoundation);
            BuilderGridWallDecor = new BuilderGridWallDecor();
            BuilderGridWallDecor.Init(_manager, this, LocationModel, _locationController, BuilderGridWall);
            BuilderGridFurniture = new BuilderGridFurniture();
            BuilderGridFurniture.Init(_manager, this, LocationModel, _locationController, BuilderGridFoundation);

            _grids.Add(StructureType.Foundation, BuilderGridFoundation);
            _grids.Add(StructureType.Wall, BuilderGridWall);
            _grids.Add(StructureType.WallDecor, BuilderGridWallDecor);
            _grids.Add(StructureType.Furniture, BuilderGridFurniture);

            _builderTabSelection = BattleController.BattleUiController.Container.BuilderUiController.SelectedTab;
            PrepareFoundationGridVisual();
            UpdateGridHeightByTab(_builderTabSelection?.Item);

            _builderLayerMask = 1 << LayerMask.NameToLayer("BuilderCollider");
            _groundPlane = new Plane(Vector3.up, Vector3.zero);
            _showRoofMinimap = LocationModel.Description.ShowRoofMinimap;

            LoadBuilderSetup();
            _locationController.BlockedSlots.Init();
            InitRoofRenderer("ShadowCasterDynamic");

            LocationModel.BuilderModel.OnAddFurniture += BuilderModelOnAddFurniture;
            LocationModel.BuilderModel.OnRemoveFurniture += BuilderModelOnRemoveFurniture;
            LocationModel.BuilderModel.OnAddGradeBuilding += BuilderModelOnAddGradeBuilding;
            LocationModel.BuilderModel.OnRemoveGradeBuilding += BuilderModelOnRemoveGradeBuilding;
            LocationModel.BuilderModel.OnAddWallDecor += BuilderModelOnAddWallDecor;
            LocationModel.BuilderModel.OnRemoveWallDecor += BuilderModelOnRemoveWallDecor;
            LocationModel.BuilderModel.OnCellUnlocked += BuilderModelOnCellUnlocked;

            _manager.ModelView.BuilderModeModelView.SetBuilderMode(false);
            BattleController.BattleUiModelView.UiSelection.Selected += OnSelectedUI;
            if (_builderTabSelection != null)
            {
                _builderTabSelection.Selected += OnBuilderTabSelected;
                if (_builderTabSelection.Item != null)
                {
                    AttachBuilderTab(_builderTabSelection.Item);
                }
            }

            AttachRoofMinimapIconRequirementObserver();
            CallInited();
            yield break;
        }

        // PORTED_RVA: 0x4bf4740
        private void BuildBuildingsCommunications()
        {
            if (LocationModel?.BuilderModel == null)
            {
                return;
            }

            foreach (IBuilding building in LocationModel.BuilderModel.IterateBuildings())
            {
                building.InitCommunications();
            }
        }

        // PORTED_RVA: 0x4bf4b48
        private void AttachBuilderTab(BuilderUiTabControllerBase tab)
        {
            if (tab != null)
            {
                tab.SelectedSubsection.Selected += OnBuilderSectionSelected;
                UpdateGridHeightByTab(tab);
            }
        }

        // PORTED_RVA: 0x4bf4c4c
        private void DetachBuilderTab(BuilderUiTabControllerBase tab)
        {
            if (tab != null)
            {
                tab.SelectedSubsection.Selected -= OnBuilderSectionSelected;
            }
        }

        // PORTED_RVA: 0x4bf4d50
        private void OnSelectedUI(Selection<UiState> self, UiState olditem, UiState newitem)
        {
            ChangeBuilderMode(newitem == UiState.Builder);
        }

        // PORTED_RVA: 0x4bf5454
        private void BuilderModelOnRemoveFurniture(IFurnitureBuilding furniture, int x, int y, bool useSfx)
        {
            var coords = new BuilderCellCoords(x, y);
            BuilderStructureControllerBase controller = BuilderGridFurniture.GetBuilderStructure(coords);
            if (controller != null)
            {
                FlexGrass(controller.StructureView, coords, furniture.RotationIndex, false);
                if (AffectsRoof(controller.StructureView))
                {
                    MarkToUpdateRoof();
                }
            }
            BuilderGridFurniture.RemoveStructure(coords, useSfx);
        }

        // PORTED_RVA: 0x4bf5738
        private void BuilderModelOnAddFurniture(IFurnitureBuilding building, int x, int y)
        {
            StructureView structureView = GetBuildingStructureView(building);
            var coords = new BuilderCellCoords(x, y);
            BuilderGridFurniture.AddStructure(building, structureView, coords, building.RotationIndex);
            FlexGrass(structureView, coords, building.RotationIndex, true);
            if (AffectsRoof(structureView))
            {
                MarkToUpdateRoof();
            }
        }

        // PORTED_RVA: 0x4bf5a68
        private void BuilderModelOnRemoveGradeBuilding(IGradableBuilding building, int x, int y, bool useSfx)
        {
            var coords = new BuilderCellCoords(x, y);
            StructureView structureView = GetBuildingStructureView(building);
            BuilderGrid grid = _grids[structureView.StructureType];
            if (structureView.StructureType == StructureType.Foundation)
            {
                FlexGrass(coords, false);
            }
            grid.RemoveStructure(coords, useSfx);

            if (AffectsRoof(structureView))
            {
                MarkToUpdateRoof();
            }
        }

        // PORTED_RVA: 0x4bf5c68
        private void BuilderModelOnAddWallDecor(IFurnitureBuilding building, int x, int y)
        {
            StructureView structureView = GetBuildingStructureView(building);
            BuilderGridWallDecor.AddStructure(building, structureView, new BuilderCellCoords(x, y));
        }

        // PORTED_RVA: 0x4bf5df4
        private void BuilderModelOnRemoveWallDecor(IFurnitureBuilding wallDecor, int x, int y, bool useSfx)
        {
            BuilderGridWallDecor.RemoveStructure(new BuilderCellCoords(x, y), useSfx);
        }

        // PORTED_RVA: 0x4bf5f84
        private void AwardDisassembleReward(IBuilding building)
        {
            var args = new Arguments();
            args.AddEntity("building", building);
            args.AddEntity("character", BattleController.Character);

            IReward reward = building.Description.RemoveReward;
            if (reward == null)
            {
                return;
            }

            IRewardResult result = reward.Award(BattleController.Character, args);
            if (result == null)
            {
                return;
            }

            if (result.Type == "empty")
            {
                string term = LocalizationManager.GetTermTranslation("ui_notify_looted_nothing");
                BattleController.BattleUiController.FollowNotify(term, Any.NotifyHud.NotifyHudType.Neutral);
                return;
            }

            if (result.Type == "none")
            {
                return;
            }

            FactoryManager.Factory.Build<IGatheringActionViewNotify>(result.Type, result, args, _manager.References, BattleController.BattleUiController)?.Show();
        }

        // PORTED_RVA: 0x4bf65c4
        private void ShowPickUpReward(IBuilding building)
        {
            if (building == null || !building.ReturnStackOnRemove)
            {
                return;
            }

            string id = building.Description.Id;
            var rewardResult = new LimitedInventoryStackRewardResult("limited_inventory_stack", id, 1, 0);
            FactoryManager.Factory.Build<IGatheringActionViewNotify>("limited_inventory_stack", "limited_inventory_stack", rewardResult, _manager.References, BattleController.BattleUiController)?.Show();
        }

        // PORTED_RVA: 0x4bf69a0
        private void BuilderModelOnAddGradeBuilding(IGradableBuilding building, int x, int y)
        {
            StructureView structureView = GetBuildingStructureView(building);
            var coords = new BuilderCellCoords(x, y);
            BuilderGrid grid = _grids[structureView.StructureType];
            grid.AddStructure(building, structureView, coords);
            if (structureView.StructureType == StructureType.Foundation)
            {
                FlexGrass(coords, true);
            }

            if (AffectsRoof(structureView))
            {
                MarkToUpdateRoof();
            }
        }

        // PORTED_RVA: 0x4bf6b28
        private void PrepareFoundationGridVisual()
        {
            FoundationGridRenderer.enabled = false;

            int gridSizeX = BuilderGridFoundation.GridSizeX;
            int gridSizeZ = BuilderGridFoundation.GridSizeZ;
            int cellSizeX = BuilderGridFoundation.CellSize;
            int cellSizeZ = BuilderGridFoundation.CellSize;

            _gridScale = new Vector2(gridSizeX * cellSizeX, gridSizeZ * cellSizeZ);
            FoundationGridTransform.localScale = new Vector3(gridSizeX * cellSizeX, gridSizeZ * cellSizeZ, 1f);
            FoundationGridTransform.localPosition += LocationModel.Description.GetGridCenterPosition();

            bool hasLockMechanism = LocationModel.BuilderModel.HasLockMechanism;
            if (BuilderContainer.GridMaterialSate != null)
            {
                BuilderContainer.GridMaterialSate.State = hasLockMechanism ? 1 : 0;
            }

            MaterialPropertyBlock mpb = new MaterialPropertyBlock();
            mpb.SetVector(MainTexSt, new Vector4(gridSizeX, gridSizeZ, 0f, 0f));
            if (hasLockMechanism)
            {
                CreateFoundationGridMask(gridSizeX, gridSizeZ);
                mpb.SetTexture(SecondTexMask, _foundationGridMask);
                mpb.SetVector(SecondTexMaskTexelSize, new Vector4(1f / gridSizeX, 1f / gridSizeZ, gridSizeX, gridSizeZ));
            }
            FoundationGridRenderer.SetPropertyBlock(mpb);
        }

        // PORTED_RVA: 0x4bf6e40
        private void CreateFoundationGridMask(int gridSizeX, int gridSizeZ)
        {
            DisposeFoundationGridMask();
            _foundationGridMask = new Texture2D(gridSizeX, gridSizeZ, TextureFormat.RGBA32, false, true)
            {
                name = "FoundationGridMask",
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };

            Color32[] pixels = new Color32[gridSizeX * gridSizeZ];
            IBuilderModel builderModel = LocationModel.BuilderModel;
            int index = 0;
            for (int y = 0; y < gridSizeZ; y++)
            {
                for (int x = 0; x < gridSizeX; x++)
                {
                    pixels[index++] = GetCellMaskColor(builderModel, x, y);
                }
            }

            _foundationGridMask.SetPixels32(pixels);
            _foundationGridMask.Apply(false, false);
        }

        // PORTED_RVA: 0x4bf7030
        private static Color32 GetCellMaskColor(IBuilderModel builderModel, int x, int y)
        {
            byte value = MaskValueNormal;
            if (builderModel.IsCellDisabled(x, y))
            {
                value = MaskValueDisabled;
            }
            else if (builderModel.IsCellLocked(x, y))
            {
                value = MaskValueLocked;
            }
            return new Color32(value, value, value, value);
        }

        // PORTED_RVA: 0x4bf7168
        private void BuilderModelOnCellUnlocked(int x, int y)
        {
            if (_foundationGridMask == null || !BuilderGridFoundation.CheckCellCoordsInBorders(new BuilderCellCoords(x, y)))
            {
                return;
            }

            Color32 color = GetCellMaskColor(LocationModel.BuilderModel, x, y);
            _foundationGridMask.SetPixel(x, y, color);
            _foundationGridMask.Apply(false, false);
        }

        // PORTED_RVA: 0x4bf72d4
        private void DisposeFoundationGridMask()
        {
            if (_foundationGridMask != null)
            {
                Object.Destroy(_foundationGridMask);
                _foundationGridMask = null;
            }
        }

        // PORTED_RVA: 0x4bf7374
        private void AddListeners()
        {
            TouchController.OnPinchProceed += OnPinchProceed;
            TouchController.OnSimpleTap += OnSimpleTap;
            TouchController.OnSwipe += OnSwipe;
            TouchController.OnSwipeEnd += OnSwipeEnd;
        }

        // PORTED_RVA: 0x4bf752c
        private void OnPinchStart(TouchControllerPinch pinch)
        {
            _pinchStartDistanceValue = pinch.TotalMagnitudePinch;
        }

        // PORTED_RVA: 0x4bf7554
        private void OnPinchProceed(TouchControllerPinch pinch)
        {
            BattleController.CameraSystemController.AddCameraDistance(-pinch.TotalMagnitudePinch);
        }

        // PORTED_RVA: 0x4bf75a0
        private void RemoveListeners()
        {
            TouchController.OnPinchProceed -= OnPinchProceed;
            TouchController.OnSimpleTap -= OnSimpleTap;
            TouchController.OnSwipe -= OnSwipe;
            TouchController.OnSwipeEnd -= OnSwipeEnd;
        }

        // PORTED_RVA: 0x4bf7758
        private void OnSwipe(TouchControllerGesture gesture)
        {
            if (!TouchController.IsAnyFingerOverUIElement())
            {
                if (_canDragCamera)
                {
                    _swipeVector = gesture.SwipeVector / Screen.height;
                }
            }
            else
            {
                _canDragCamera = false;
            }
        }

        // PORTED_RVA: 0x4bf77f4
        private void OnSwipeEnd(TouchControllerGesture gesture)
        {
            _canDragCamera = true;
            _swipeVector = Vector2.zero;
        }

        // PORTED_RVA: 0x4bf7848
        private void OnSimpleTap(TouchControllerGesture gesture)
        {
            if (TouchController.IsFingerOverUIElement(gesture.FingerId))
            {
                return;
            }

            if (gesture.TouchInfo != null && gesture.TouchInfo.StartedOverUI)
            {
                return;
            }

            bool useOriginalGridType = _draftStructureController != null
                && _draftStructureController.StructureView.StructureType == StructureType.WallDecor;

            BuilderSelector selector = ScreenSelection(gesture.Position, GetSelectionType(), GetRaycastType(), useOriginalGridType);

            switch (selector.Type)
            {
                case StructureType.None:
                    DeselectStructure(true);
                    if (selector.DirectCoords.HasValue)
                    {
                        _startCoords = selector.DirectCoords;
                        if (_draftStructureController != null)
                        {
                            _selectCoords = _startCoords.Value;
                            MoveDraft(_selectCoords);
                        }
                    }
                    break;
                case StructureType.Foundation:
                    if (selector.DirectCoords.HasValue)
                    {
                        _selectCoords = selector.DirectCoords.Value;
                        SelectStructure(_selectCoords, BuilderGridFoundation);
                        SetFollowPosition(_selectCoords, BuilderGridFoundation);
                    }
                    break;
                case StructureType.Wall:
                    if (selector.DirectCoords.HasValue)
                    {
                        _selectCoords = selector.DirectCoords.Value;
                        SelectStructure(_selectCoords, BuilderGridWall);
                        SetFollowPosition(_selectCoords, BuilderGridWall);
                    }
                    break;
                case StructureType.Furniture:
                    if (selector.DirectCoords.HasValue)
                    {
                        _selectCoords = selector.DirectCoords.Value;
                        SelectStructure(_selectCoords, BuilderGridFurniture);
                        SetFollowPosition(_selectCoords, BuilderGridFurniture);
                    }
                    break;
                case StructureType.WallDecor:
                    if (selector.DirectCoords.HasValue)
                    {
                        _selectCoords = selector.DirectCoords.Value;
                        if (!MoveDraft(_selectCoords))
                        {
                            SelectStructure(_selectCoords, BuilderGridWallDecor);
                            SetFollowPosition(_selectCoords, BuilderGridWallDecor);
                        }
                    }
                    break;
            }

            BuilderItemSelected?.Invoke(selector);
        }

        // PORTED_RVA: 0x4bf851c
        public void Update()
        {
            _roofRenderer?.Render();

            if (_updateRoofRequest && !_updateRoofProcess)
            {
                StartCoroutine(UpdateRoofProcess());
                _updateRoofRequest = false;
            }

            if (!BuilderMode)
            {
                UpdateRoofPlayerVisibility();
                return;
            }

            if (!TouchController.IsAnyFingerOverUIElement())
            {
                float scrollDeltaY = Input.mouseScrollDelta.y;
                if (scrollDeltaY != 0f)
                {
                    BattleController.CameraSystemController.AddCameraDistance(scrollDeltaY * -2f);
                }

                Vector2 dynamicScroll = DynamicCameraScrollSpeed;
                Vector3 swipeDelta = Quaternion.Euler(0f, 45f, 0f) * new Vector3(dynamicScroll.x * _swipeVector.x, 0f, dynamicScroll.y * _swipeVector.y);
                _followPosition.x -= swipeDelta.x;
                _followPosition.z -= swipeDelta.z;
            }

            GameManager instance = GameManager.Instance;
            if (instance != null && instance.Context != null && _manager.InputController.Inited && !instance.Context.InputModel.VirtualCursorMode)
            {
                Vector2 stickInput = instance.Context.InputModel.Movement;
                Vector3 gamepadMove = Quaternion.Euler(0f, 45f, 0f) * new Vector3(
                    stickInput.x * CameraScrollSpeed.x / 6f,
                    0f,
                    stickInput.y * CameraScrollSpeed.y / 6f);
                _followPosition.x += gamepadMove.x;
                _followPosition.z += gamepadMove.z;
            }

            if (GamepadMapNavigation.TryReadBuilderCamera(_manager.InputController, out Vector2 pan, out float zoom))
            {
                var cameraSystem = BattleController.CameraSystemController;
                GamepadSettings settings = _manager.References.GamepadSettings;
                Vector3 worldDelta = GamepadMapNavigation.WorldDelta(cameraSystem.LocationCamera, pan, Time.deltaTime, settings.MapPanSpeed);
                _followPosition.x += worldDelta.x;
                _followPosition.z += worldDelta.z;

                if (zoom != 0f)
                {
                    float range = cameraSystem.MaximumCameraDistance - cameraSystem.MinimumCameraDistance;
                    cameraSystem.AddCameraDistance(zoom * settings.MapZoomSpeed * Time.deltaTime * range);
                }
            }

            Vector3 gridCenter = LocationModel.Description.GetGridCenterPosition();
            float halfW = _gridScale.x * 0.5f;
            float halfH = _gridScale.y * 0.5f;
            float minX = gridCenter.x - halfW;
            float maxX = gridCenter.x + halfW;
            float minZ = gridCenter.z - halfH;
            float maxZ = gridCenter.z + halfH;

            if (_followPosition.x > maxX)
            {
                _followPosition.x = maxX;
            }
            if (_followPosition.x < minX)
            {
                _followPosition.x = minX;
            }
            if (_followPosition.z > maxZ)
            {
                _followPosition.z = maxZ;
            }
            if (_followPosition.z < minZ)
            {
                _followPosition.z = minZ;
            }

            BattleController.CameraSystemController.FollowPosition = _followPosition;

            var minimapEither = BattleController.BattleUiController.Container.MainUiController.TryGetUiItem<MiniMapRenderer>("mini_map_renderer");
            if (minimapEither.IsRight)
            {
                minimapEither.AsRight.FollowPosition = BattleController.CameraSystemController.Transform.position;
            }
        }

        // PORTED_RVA: 0x4bf8a74
        public BuilderStructureControllerBase GetStructureByCoordinates(StructureType type, int x, int z)
        {
            if (type == StructureType.Furniture)
            {
                return BuilderGridFurniture.GetBuilderStructure(new BuilderCellCoords(x, z));
            }
            if (type == StructureType.Wall)
            {
                return BuilderGridWall.GetBuilderStructure(new BuilderCellCoords(x, z));
            }
            if (type == StructureType.Foundation)
            {
                return BuilderGridFoundation.GetBuilderStructure(new BuilderCellCoords(x, z));
            }
            return null;
        }

        // PORTED_RVA: 0x4bf4dc4
        public void ChangeBuilderMode(bool builderMode)
        {
            if (!InitedController || BuilderMode == builderMode)
            {
                return;
            }

            BuilderMode = builderMode;
            LogBuilderState(builderMode ? "ChangeBuilderMode(enter)" : "ChangeBuilderMode(exit)");
            ChangeBuilderModeInModel(builderMode);

            var cameraSystem = BattleController.CameraSystemController;
            cameraSystem.PitchAngle = BuilderMode ? 65f : 55f;
            cameraSystem.SetCameraDistance(BuilderMode ? 35f : 25f);

            BattleController.BattleUiController.Container.EmotionsController.gameObject.SetSafeActive(!BuilderMode);

            var minimapEither = BattleController.BattleUiController.Container.MainUiController.TryGetUiItem<MiniMapRenderer>("mini_map_renderer");
            if (minimapEither.IsRight)
            {
                minimapEither.AsRight.FollowCharacter = !BuilderMode;
            }

            Vector3 camTargetPos = cameraSystem.Transform.position;
            _followPosition = new Vector3(camTargetPos.x, 0f, camTargetPos.z);

            FoundationGridRenderer.enabled = BuilderMode;
            CancelMoving();
            DestroyDraft();
            DeselectStructure(true);

            if (BuilderMode)
            {
                _swipeVector = Vector2.zero;
                _manager.ModelView.DialogsModel.HideAllOverlayDialogs();
                StartBuildAnimation();
                SetStartBuildPosition();
                AddListeners();
            }
            else
            {
                DetachDelayBuilder();
                var delayDesc = _manager.References.LocationActions.Get<global::Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.LocationActionDescriptionBase>("delay_builder");
                _delayBuilder = FactoryManager.Factory.Build<ILocationAction>(delayDesc.Type, delayDesc, BattleController.BattleContext, _manager.Player.Character, null);
                _delayBuilder.OnComplete += OnDelayBuilderComplete;
                LocationModel.Actions.AddAction(_delayBuilder);

                StopBuildAnimation();
                ChangeCategorySelectable((_, __) => SelectableType.Show);
                RestoreAllStructuresVisualState();
                RemoveListeners();
            }

            BuilderModeChange?.Invoke();
            LogBuilderState(builderMode ? "ChangeBuilderMode(enter-done)" : "ChangeBuilderMode(exit-done)");
        }

        private void RestoreAllStructuresVisualState()
        {
            BuilderGrid[] allGrids =
            {
                BuilderGridFoundation,
                BuilderGridWall,
                BuilderGridFurniture,
                BuilderGridWallDecor
            };

            for (int i = 0; i < allGrids.Length; i++)
            {
                BuilderGrid grid = allGrids[i];
                if (grid?.Grid == null)
                {
                    continue;
                }

                foreach (BuilderStructureControllerBase structure in grid.Grid.Values)
                {
                    if (structure == null || structure.Container == null)
                    {
                        continue;
                    }

                    structure.ShowStructure();
                    structure.SetVisible(true);
                    if (!structure.CanBeSelected()
                        && structure.Container.SelectorCollider != null
                        && structure.Container.SelectorCollider.TriggerCollider != null)
                    {
                        structure.Container.SelectorCollider.TriggerCollider.enabled = false;
                    }
                }
            }

            bool effectiveRoof = _showRoof && !_roofHiddenByPlayerInside;
            HideFurnitureUnderRoof(effectiveRoof);
        }

        internal void LogBuilderState(string reason)
        {
            var dialogs = _manager?.ModelView?.DialogsModel;
            string currentDialog = dialogs != null ? dialogs.CurrentDialogId : "";
            string currentOverlay = dialogs != null ? dialogs.CurrentOverlayDialogId : "";
            int overlayCount = dialogs != null ? dialogs.OpenedOverlayDialogsCount : 0;
            var uiState = BattleController?.BattleUiModelView?.UiSelection?.Item;
            var builderUi = BattleController?.BattleUiController?.Container?.BuilderUiController;
            var closeBtn = builderUi?.Container?.CloseButton;
            bool closeActive = closeBtn != null && closeBtn.gameObject.activeInHierarchy;
            bool closeInteractable = closeBtn != null && closeBtn.interactable;
            string tabId = _builderTabSelection?.Item?.Description?.Id ?? "none";

            RuntimeFileLogger.WriteEvent(
                "BUILDER",
                $"{reason} | mode={BuilderMode} ui={uiState} tab={tabId} dlg='{currentDialog}' overlay='{currentOverlay}'({overlayCount}) closeBtn=({closeActive},{closeInteractable}) draft={HasDraft} sel={_selectedStructureController != null} moved={HasMovedStructure} roof=(show={_showRoof},inside={_roofHiddenByPlayerInside},tiles={_roof?.Count ?? 0})");
        }

        // PORTED_RVA: 0x4bf9304
        private void SetStartBuildPosition()
        {
            if (LocationModel.Description.BuilderInitialPositions.ContainsKey("default"))
            {
                Vector3 initialPos = LocationModel.Description.GetInitialBuilderPosition(LocationModel, _manager.EntityContext.Arguments);
                _followPosition = new Vector3(initialPos.x - 0.75f, initialPos.y, initialPos.z - 0.75f);
            }
        }

        // PORTED_RVA: 0x4bf9210
        private void StartBuildAnimation()
        {
            if (BattleController.Characters.TryGetValue(BattleController.Character, out var characterController))
            {
                characterController.CharacterContainer.AnimatorController.Build();
            }
        }

        // PORTED_RVA: 0x4bf9504
        private void StopBuildAnimation()
        {
            if (BattleController.Characters.TryGetValue(BattleController.Character, out var characterController))
            {
                characterController.CharacterContainer.AnimatorController.StopBuild();
            }
        }

        // PORTED_RVA: 0x4bf8ad8
        private void ChangeBuilderModeInModel(bool builderMode)
        {
            _manager.ModelView.BuilderModeModelView.SetBuilderMode(builderMode);
            _manager.Context.InputModel.SetDisableBattleInput(builderMode);
            BattleController.BattleUiController.EnableUi(!builderMode);
            _manager.ModelView.CameraModelView.FollowTransform = !builderMode;
        }

        // PORTED_RVA: 0x4bf99ac
        private void OnDelayBuilderComplete(ILocationAction obj)
        {
            LocationModel.BuilderModel.UpdateBrokenBuildings(_manager.Player, LocationModel);
        }

        // PORTED_RVA: 0x4bf9404
        private void DetachDelayBuilder()
        {
            if (_delayBuilder != null)
            {
                _delayBuilder.OnComplete -= OnDelayBuilderComplete;
            }
            _delayBuilder = null;
        }

        private static BuilderStructureControllerBase ResolveStructureController(Collider collider)
        {
            if (collider == null)
            {
                return null;
            }
            BuilderCollider builderCollider = collider.GetComponent<BuilderCollider>();
            if (builderCollider != null && builderCollider.Controller != null)
            {
                return builderCollider.Controller;
            }
            return collider.GetComponentInParent<BuilderStructureControllerBase>();
        }

        // PORTED_RVA: 0x4bf7cd0
        private BuilderSelector ScreenSelection(Vector2 screenPosition, StructureType gridType, StructureType raycastType = 0, bool useOriginalGridType = false)
        {
            RaycastHit? hit = ScreenRaycast(screenPosition, raycastType);
            if (hit.HasValue && CheckToSelect(hit))
            {
                BuilderStructureControllerBase controller = ResolveStructureController(hit.Value.collider);
                if (controller != null)
                {
                    StructureType resolvedType = useOriginalGridType ? gridType : controller.StructureView.StructureType;
                    if (_grids.TryGetValue(resolvedType, out BuilderGrid grid))
                    {
                        BuilderCellCoords cellCoords = grid.GetGridCellCoords(controller.Container.UseTransform.position);
                        bool needCheckFreeSpace = gridType == StructureType.WallDecor && _draftStructureController != null;
                        BuilderCellCoords? directCoords = grid.GetDirectCellCoords(cellCoords, needCheckFreeSpace, _movedSourceCoords);
                        BuilderCellCoords? freeCoords = grid.GetFreeCellCoords(cellCoords);
                        return new BuilderSelector(resolvedType, directCoords, freeCoords);
                    }
                }
            }

            return ScreenToGroundPlane(screenPosition, gridType);
        }

        // PORTED_RVA: 0x4bf9d14
        private bool CheckToSelect(RaycastHit? resultHit)
        {
            if (!resultHit.HasValue)
            {
                return false;
            }

            BuilderStructureControllerBase structure = ResolveStructureController(resultHit.Value.collider);
            if (structure == null || structure.Building == null || structure.Building.Description == null)
            {
                return false;
            }

            if (_buildingFilterList == null || _buildingFilterList.Count == 0)
            {
                return true;
            }

            return _buildingFilterList.Contains(structure.Building.Description.Id);
        }

        // PORTED_RVA: 0x4bfa02c
        public bool CheckBuildingFilterContainsItem(string id)
        {
            return _buildingFilterList != null && _buildingFilterList.Contains(id);
        }

        // PORTED_RVA: 0x4bf9ef0
        private BuilderSelector ScreenToGroundPlane(Vector2 screenPosition, StructureType gridType)
        {
            if ((int)gridType < 2 || !_grids.TryGetValue(gridType, out BuilderGrid grid))
            {
                return new BuilderSelector(StructureType.None, null, null);
            }

            Vector3 groundPoint = GetScreenPointOnGround(screenPosition);
            BuilderCellCoords cellCoords = grid.GetGridCellCoords(groundPoint);
            BuilderCellCoords? directCoords = grid.GetDirectCellCoords(cellCoords, true, _movedSourceCoords);
            BuilderCellCoords? freeCoords = grid.GetFreeCellCoords(cellCoords);
            return new BuilderSelector(StructureType.None, directCoords, freeCoords);
        }

        // PORTED_RVA: 0x4bfa084
        public Vector3 GetScreenPointOnGround(Vector2 screenPosition)
        {
            Ray ray = BattleController.CameraSystemController.LocationCamera.ScreenPointToRay(screenPosition);
            if (_groundPlane.Raycast(ray, out float enter))
            {
                return ray.GetPoint(enter);
            }
            return Vector3.zero;
        }

        // PORTED_RVA: 0x4bf82d8
        private void SelectStructure(BuilderCellCoords cellCoords, BuilderGrid grid)
        {
            DeselectStructure(true);
            BuilderStructureControllerBase structure = grid.GetBuilderStructure(cellCoords);
            SetSelectedStructure(structure);
            if (_selectedStructureController == null)
            {
                return;
            }

            SetSelectedStructureView(true);
            DestroyDraft();

            BattleController.BattleUiController.Container.FollowPointer.Follow(
                new FollowTransformTarget(_selectedStructureController.Container.UseTransform, true));

            BuildButtons editType = _selectedStructureController.Building.IsBroken
                ? BuildButtons.Destroy
                : _selectedStructureController.StructureView.EditType;

            BattleController.BattleUiController.Container.BuildButtonsController.Show(_selectedStructureController, editType);
        }

        // PORTED_RVA: 0x4bf7f60
        public void DeselectStructure(bool deselectView = true)
        {
            if (_selectedStructureController == null)
            {
                return;
            }

            BattleController.BattleUiController.Container.FollowPointer.StopFollow();
            BattleController.BattleUiController.Container.BuildButtonsController.Hide();

            if (deselectView)
            {
                SetSelectedStructureView(false);
            }

            SetSelectedStructure(null);
        }

        // PORTED_RVA: 0x4bfa28c
        private void SetSelectedStructureView(bool selected)
        {
            if (_selectedStructureController == null)
            {
                return;
            }

            BuilderStructureContainer container = _selectedStructureController.Container;
            if (selected)
            {
                BuilderContainer.Selector.Show(container.UseTransform, container.SelectorOffset, container.SelectorSize);
            }
            else
            {
                BuilderContainer.Selector.Hide();
            }
        }

        // PORTED_RVA: 0x4bfa1c8
        private void SetSelectedStructure(BuilderStructureControllerBase newStructure)
        {
            _selectedStructureController = newStructure;
            _manager.ModelView.BuilderModeModelView.SelectedBuilding.Item =
                _selectedStructureController != null ? _selectedStructureController.Building : null;
        }

        // PORTED_RVA: 0x4bf7b80
        private StructureType GetSelectionType()
        {
            if (_draftStructureController != null)
            {
                return _draftStructureController.StructureView.StructureType;
            }

            if (_selectedStructureController != null)
            {
                return _selectedStructureController.StructureView.StructureType;
            }

            return StructureType.None;
        }

        // PORTED_RVA: 0x4bf7c3c
        private StructureType GetRaycastType()
        {
            if (_draftStructureController == null)
            {
                return StructureType.All;
            }

            return _draftStructureController.StructureView.StructureType == StructureType.WallDecor
                ? StructureType.Wall
                : StructureType.None;
        }

        // PORTED_RVA: 0x4bf95f8
        private void ChangeCategorySelectable(Func<string, string, SelectableType> selectableRule)
        {
            BuilderGridFoundation.SetSelectable(id => selectableRule("foundation", id), _buildingFilterList);
            BuilderGridWall.SetSelectable(id => selectableRule("wall", id), _buildingFilterList);
            BuilderGridFurniture.SetSelectable(id => selectableRule("furniture", id), _buildingFilterList);
            BuilderGridWallDecor.SetSelectable(id => selectableRule("wall_decor", id), _buildingFilterList);

            BattleController.LocationController.SetResourcesAndDecorsLocationObjectsVisible(selectableRule("resources_and_decors_location_objects", "") != SelectableType.Hide, id => selectableRule("resources_and_decors_location_objects", id));
            BattleController.LocationController.SetLyingLocationObjectsVisible(id => selectableRule("lying_location_objects", id));
            BattleController.LocationController.SetLootLocationObjectsVisible(id => selectableRule("loot_location_objects", id));
            BattleController.LocationController.EnableGrass(selectableRule("grass", "") != SelectableType.Hide);
        }

        // PORTED_RVA: 0x4bfa330
        public void SetBuilderCategoriesBuildings(IEnumerable<string> buildingsList)
        {
            _buildingFilterList.Clear();
            if (buildingsList != null)
            {
                foreach (string id in buildingsList)
                {
                    _buildingFilterList.Add(id);
                }
            }
        }

        // PORTED_RVA: 0x4bfa3b4
        private void OnBuilderTabSelected(Selection<BuilderUiTabControllerBase> self, BuilderUiTabControllerBase olditem, BuilderUiTabControllerBase newitem)
        {
            if (olditem != null)
            {
                DetachBuilderTab(olditem);
            }
            if (newitem != null)
            {
                AttachBuilderTab(newitem);
            }
            else
            {
                UpdateGridHeightByTab(null);
            }
        }

        // PORTED_RVA: 0x4bfa69c
        private void OnBuilderSectionSelected(Selection<ICategorySubsectionController> self, ICategorySubsectionController oldItem, ICategorySubsectionController newItem)
        {
            UpdateGridHeightByTab(_builderTabSelection?.Item);
        }

        // PORTED_RVA: 0x4bfa3ec
        private void UpdateGridHeightByTab(BuilderUiTabControllerBase tab)
        {
            string tabId = tab != null ? tab.Description.Id : "empty";
            string sectionId = tab?.SelectedSubsection?.Item != null ? tab.SelectedSubsection.Item.Description.Id : "empty";
            float height = LocationModel.Description.GetGridHeightByTab(tabId, sectionId);
            Vector3 pos = FoundationGridTransform.localPosition;
            pos.y = height;
            FoundationGridTransform.localPosition = pos;
        }

        // PORTED_RVA: 0x4bfa6e8
        public void PrepareMoving()
        {
            if (_selectedStructureController == null)
            {
                return;
            }

            _selectedStructureController.SetVisible(false);
            _movedSourceStructureController = _selectedStructureController;
            SetSelectedStructure(null);
            _movedSourceCoords = _selectCoords;
            _movedSourceRotation = _movedSourceStructureController.Building.RotationIndex;

            CreateDraft(_movedSourceStructureController.StructureView, _selectCoords, _movedSourceStructureController.Building, 0);
            RotateDraft(_movedSourceStructureController.Container.RotationIndex);
        }

        // PORTED_RVA: 0x4bfadfc
        public void CompleteMoving()
        {
            if (_movedSourceStructureController == null || !_movedSourceCoords.HasValue)
            {
                return;
            }

            BuilderGrid grid = _grids[_movedSourceStructureController.StructureView.StructureType];
            grid.MoveStructure(_movedSourceCoords.Value, _selectCoords);
            SetSelectedStructure(_movedSourceStructureController);
            _selectedStructureController.SetVisible(true);
            _selectedStructureController.SetPosition(grid.GetGridCellPosition(_selectCoords));

            int newRotation = _draftStructureController != null
                ? _draftStructureController.Container.RotationIndex
                : _movedSourceRotation;
            RotateStructure(_selectedStructureController.Container, newRotation, true);
            TryRotateModel(_selectedStructureController.Building, newRotation);

            DestroyDraft();

            FlexGrass(_movedSourceStructureController.StructureView, _movedSourceCoords.Value, _movedSourceRotation, false);
            FlexGrass(_movedSourceStructureController.StructureView, _selectCoords, _movedSourceStructureController.Building.RotationIndex, true);

            if (AffectsRoof(_movedSourceStructureController.StructureView))
            {
                MarkToUpdateRoof();
            }

            _movedSourceStructureController = null;
            _movedSourceCoords = null;

            BuildButtons editType = _selectedStructureController.Building.IsBroken
                ? BuildButtons.Destroy
                : _selectedStructureController.StructureView.EditType;

            BattleController.BattleUiController.Container.FollowPointer.Follow(
                new FollowTransformTarget(_selectedStructureController.Container.UseTransform, true));
            BattleController.BattleUiController.Container.BuildButtonsController.Show(_selectedStructureController, editType);
        }

        // PORTED_RVA: 0x4bfb720
        public bool CheckIntersections(BuilderStructureControllerBase controller)
        {
            Bounds bounds = controller.Container.Collider.bounds;
            if (BattleController.Characters.TryGetValue(BattleController.Character, out var character) &&
                character.CharacterContainer.GetBounds().Intersects(bounds))
            {
                return true;
            }
            return IntersectsCompanion(bounds);
        }

        // PORTED_RVA: 0x4bfbbdc
        private bool IntersectsCompanion(Bounds bounds)
        {
            CompanionService companions = _manager.Player.Companions;
            foreach (CompanionDescription companion in companions.All)
            {
                if (companions.Spawner.TryGetBody(companion.Id, out var body) &&
                    BattleController.Characters.TryGetValue(body, out var controller) &&
                    controller.CharacterContainer.GetBounds().Intersects(bounds))
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x4bf8b80
        public void CancelMoving()
        {
            if (_movedSourceStructureController == null || !_movedSourceCoords.HasValue)
            {
                return;
            }

            BuilderCellCoords sourceCoords = _movedSourceCoords.Value;
            _selectCoords = sourceCoords;
            SetSelectedStructure(_movedSourceStructureController);
            _selectedStructureController.SetVisible(true);
            MoveDraft(sourceCoords);

            BuilderGrid grid = _grids[_draftStructureController.StructureView.StructureType];
            int rotationIndex = _movedSourceStructureController.Building != null
                ? _movedSourceStructureController.Building.RotationIndex
                : _draftStructureController.Container.RotationIndex;

            Quaternion gridRot = grid.GetGridCellRotation(sourceCoords);
            Quaternion targetRot = gridRot * GetStructureRotation(_draftStructureController.Container, rotationIndex);
            _selectedStructureController.Container.RotatorController.SetRotation(targetRot.eulerAngles.y, true, 5f);

            DestroyDraft();
            _movedSourceStructureController = null;
            _movedSourceCoords = null;

            BattleController.BattleUiController.Container.FollowPointer.Follow(
                new FollowTransformTarget(_selectedStructureController.Container.UseTransform, true));

            BuildButtons editType = _selectedStructureController.Building.IsBroken
                ? BuildButtons.Destroy
                : _selectedStructureController.StructureView.EditType;

            BattleController.BattleUiController.Container.BuildButtonsController.Show(_selectedStructureController, editType);
        }

        // PORTED_RVA: 0x4bfbfa4
        public void ChangeStructureCategory(Func<string, string, SelectableType> checkBuildingType, bool changeEnabled = true)
        {
            if (changeEnabled)
            {
                ChangeCategorySelectable(checkBuildingType);
            }
            BuilderCategoryChanged?.Invoke();
        }

        // PORTED_RVA: 0x4bfbfe8
        public void StartBuilding(StructureView structureView, bool firstTime)
        {
            DeselectStructure(true);
            if (!BuilderMode || structureView == null)
            {
                return;
            }

            if (firstTime)
            {
                Vector2 screenPixel = new Vector2(_screenCenter.x * Screen.width, _screenCenter.y * Screen.height);
                BuilderSelector selector = ScreenSelection(screenPixel, structureView.StructureType, StructureType.None, false);
                _startCoords = selector.FreeCoords;
            }

            if (!_startCoords.HasValue)
            {
                return;
            }

            BuilderGrid grid = _grids[structureView.StructureType];
            var suitable = grid.GetSuitableCellCoordsAndRotation(structureView, _startCoords.Value);
            BuilderCellCoords? targetCoords = suitable.IsRight
                ? (BuilderCellCoords?)suitable.AsRight.Item1
                : grid.GetFreeCellCoords(_startCoords.Value);
            int rotationIndex = suitable.IsRight ? suitable.AsRight.Item2 : 0;

            if (!targetCoords.HasValue)
            {
                return;
            }

            _selectCoords = targetCoords.Value;
            DestroyDraft();
            CreateDraft(structureView, _selectCoords, null, rotationIndex);
        }

        // PORTED_RVA: 0x4bfc398
        public void CompleteBuilding(IBuilding model, StructureView structureView, int rotationIndex = 0)
        {
            BuilderGrid grid = _grids[structureView.StructureType];
            grid.AddStructure(model, structureView, _selectCoords, rotationIndex);
            DestroyDraft();
            FlexGrass(structureView, _selectCoords, rotationIndex, true);
            if (AffectsRoof(structureView))
            {
                MarkToUpdateRoof();
            }
        }

        // PORTED_RVA: 0x4bf5984
        public void CompleteBuildingByCoords(IBuilding model, StructureView structureView, BuilderCellCoords coords, int rotationIndex = 0)
        {
            BuilderGrid grid = _grids[structureView.StructureType];
            grid.AddStructure(model, structureView, coords, rotationIndex);
            FlexGrass(structureView, coords, rotationIndex, true);
            if (AffectsRoof(structureView))
            {
                MarkToUpdateRoof();
            }
        }

        // PORTED_RVA: 0x4bfc3a8
        public void RotateBuilding()
        {
            if (HasDraft)
            {
                TurnDraft();
            }
            else if (_selectedStructureController != null)
            {
                TurnStructure(_selectedStructureController.Container, false);
                TryRotateModel(_selectedStructureController.Building, _selectedStructureController.Container.RotationIndex);
            }
        }

        // PORTED_RVA: 0x4bfa32c
        public void CancelBuilding()
        {
            DestroyDraft();
        }

        // PORTED_RVA: 0x4bfc6c8
        public void UpgradeBuilding(BuilderStructureControllerBase selectedStructureController)
        {
            if (selectedStructureController == null || selectedStructureController.Building == null)
            {
                return;
            }

            StructureView currentView = selectedStructureController.GetCurrentStructureView();
            if (currentView == null)
            {
                return;
            }

            BuilderCellCoords coords = GetViewCoords(selectedStructureController.Building);
            int rotationIndex = selectedStructureController.Container.RotationIndex;
            BuilderGrid grid = _grids[selectedStructureController.StructureView.StructureType];
            grid.RemoveStructure(coords, false);
            grid.AddStructure(selectedStructureController.Building, currentView, coords, rotationIndex);
            SelectStructure(coords, grid);
            _manager.ModelView.BuilderModeModelView.CallBuildingUpgrade(selectedStructureController.Building.Description.Id);
        }

        // PORTED_RVA: 0x4bfc9c0
        public void UpdateWall()
        {
            MarkToUpdateRoof();
        }

        // PORTED_RVA: 0x4bfc9c4
        public void DestroyCurrentBuilding(BuilderStructureControllerBase selectedStructureController, bool useSfx = true)
        {
            if (selectedStructureController == null)
            {
                return;
            }

            BuilderCellCoords coords = GetViewCoords(selectedStructureController.Building);
            DestroyBuilding(selectedStructureController.StructureView, coords, selectedStructureController.Container.RotationIndex, useSfx);
        }

        // PORTED_RVA: 0x4bf564c
        public void DestroyBuilding(StructureView structureView, BuilderCellCoords coords, int rotationIndex, bool useSfx = true)
        {
            if (AffectsRoof(structureView))
            {
                MarkToUpdateRoof();
            }

            SetSelectedStructureView(false);
            FlexGrass(structureView, coords, rotationIndex, false);
            BuilderGrid grid = _grids[structureView.StructureType];
            grid.RemoveStructure(coords, useSfx);

            if (_selectedStructureController != null)
            {
                BattleController.BattleUiController.Container.FollowPointer.StopFollow();
                BattleController.BattleUiController.Container.BuildButtonsController.Hide();
                SetSelectedStructure(null);
            }
        }

        // PORTED_RVA: 0x4bfa890
        private void CreateDraft(StructureView structureView, BuilderCellCoords cellCoords, IBuilding building = null, int rotationIndex = 0)
        {
            _draftStructureController = InstantiateStructure(structureView, BuilderContainer.DraftsTransform, building);
            BuilderStructureContainer container = _draftStructureController.Container;
            if (container.MiniMapIconLive != null)
            {
                container.MiniMapIconLive.SetActive(false);
            }

            if (container.InstantiateDefaultMaterial)
            {
                container.DefaultMaterial = Object.Instantiate(container.DefaultMaterial);
                foreach (Renderer renderer in container.Renderers)
                {
                    renderer.sharedMaterial = container.DefaultMaterial;
                }
            }

            RotateStructure(container, rotationIndex, true);
            MoveDraft(cellCoords);

            BattleController.BattleUiController.Container.FollowPointer.Follow(
                new FollowTransformTarget(container.UseTransform, true));

            BuildButtons buttonsType;
            if (structureView.StructureType == StructureType.Furniture)
            {
                buttonsType = _movedSourceStructureController != null ? BuildButtons.ItemMove : BuildButtons.ItemPlace;
            }
            else if (structureView.StructureType == StructureType.WallDecor && _movedSourceStructureController != null)
            {
                buttonsType = BuildButtons.WallDecorMove;
            }
            else
            {
                buttonsType = BuildButtons.Build;
            }

            BattleController.BattleUiController.Container.BuildButtonsController.Show(_draftStructureController, buttonsType);
            _draftStructureController.SetDraft(true);
            container.RotatorController.OnRotateComplete += RotatorControllerRotateComplete;
            _manager.ModelView.BuilderModeModelView.DraftedStructure = structureView;
            DraftCreated?.Invoke(CheckDraftAvailable());
        }

        // PORTED_RVA: 0x4bfcef8
        private void RotatorControllerRotateComplete()
        {
            ChangeDraftAvailable();
        }

        // PORTED_RVA: 0x4bfad54
        private void RotateDraft(int rotationIndex)
        {
            if (_draftStructureController == null)
            {
                return;
            }

            RotateStructure(_draftStructureController.Container, rotationIndex, true);
            ChangeDraftAvailable();
        }

        // PORTED_RVA: 0x4bfc634
        private void TurnDraft()
        {
            if (_draftStructureController == null)
            {
                return;
            }

            TurnStructure(_draftStructureController.Container, false);
            ChangeDraftAvailable();
        }

        // PORTED_RVA: 0x4bf8050
        private bool MoveDraft(BuilderCellCoords cellCoords)
        {
            if (_draftStructureController == null)
            {
                return false;
            }

            _selectCoords = cellCoords;
            BuilderStructureContainer container = _draftStructureController.Container;
            RotateStructure(container, container.RotationIndex, true);

            BuilderGrid grid = _grids[_draftStructureController.StructureView.StructureType];
            _draftStructureController.SetDraftPosition(grid.GetGridCellPosition(cellCoords));
            SetFollowPosition(cellCoords, grid);

            bool available = ChangeDraftAvailable();
            return available;
        }

        // PORTED_RVA: 0x4bfd18c
        private BuilderGrid GetBuildingGrid(IBuilding building)
        {
            IBuilderModel builderModel = LocationModel.BuilderModel;
            if (builderModel.Foundations.ContainsBuilding(building))
            {
                return BuilderGridFoundation;
            }
            if (builderModel.Walls.ContainsBuilding(building))
            {
                return BuilderGridWall;
            }
            if (builderModel.WallDecors.ContainsBuilding(building))
            {
                return BuilderGridWallDecor;
            }
            if (builderModel.Furnitures.ContainsBuilding(building))
            {
                return BuilderGridFurniture;
            }
            return null;
        }

        // PORTED_RVA: 0x4bfccd0
        private ECheckBuilding CheckDraftAvailable()
        {
            if (_draftStructureController == null)
            {
                return ECheckBuilding.ERROR;
            }

            StructureView structureView = _draftStructureController.StructureView;
            int gradeIndex = structureView.GetStructureGrade(_manager.References);
            ECheckBuilding check = ECheckBuilding.ERROR;

            switch (structureView.StructureType)
            {
                case StructureType.Foundation:
                case StructureType.Wall:
                    check = CheckCompleteBuildingInModel(structureView, gradeIndex, _selectCoords);
                    break;
                case StructureType.Furniture:
                    int rotationIndex = _draftStructureController.Container.RotationIndex;
                    check = _movedSourceStructureController != null
                        ? CheckTranslateFurnitureInModel(structureView, rotationIndex)
                        : CheckCompleteFurnitureBuildingInModel(structureView, rotationIndex);
                    break;
                case StructureType.WallDecor:
                    check = _movedSourceStructureController != null
                        ? CheckTranslateWallDecorInModel(_selectCoords)
                        : CheckCompleteBuildingInModel(structureView, gradeIndex, _selectCoords);
                    break;
            }

            if (CheckIntersections(_draftStructureController))
            {
                return ECheckBuilding.ERROR_PLACE;
            }

            return check;
        }

        // PORTED_RVA: 0x4bfcefc
        private bool ChangeDraftAvailable()
        {
            if (_draftStructureController == null)
            {
                return false;
            }

            ECheckBuilding check = CheckDraftAvailable();
            bool available = check == ECheckBuilding.OK;
            BuilderStructureContainer container = _draftStructureController.Container;
            Material mat = available ? container.DraftAvailableMaterial : container.DraftUnavailableMaterial;

            foreach (Renderer renderer in container.Renderers)
            {
                renderer.sharedMaterial = mat;
            }

            DraftChanged?.Invoke(check);
            return available;
        }

        // PORTED_RVA: 0x4bf9064
        public void DestroyDraft()
        {
            if (_draftStructureController == null)
            {
                return;
            }

            BattleController.BattleUiController.Container.FollowPointer.StopFollow();
            BattleController.BattleUiController.Container.BuildButtonsController.Hide();

            _draftStructureController.SetDraft(false);
            if (_draftStructureController.Container != null && _draftStructureController.Container.RotatorController != null)
            {
                _draftStructureController.Container.RotatorController.OnRotateComplete -= RotatorControllerRotateComplete;
            }
            _draftStructureController.DestroyObject();
            _draftStructureController = null;
            _manager.ModelView.BuilderModeModelView.DraftedStructure = null;
            DraftDestroyed?.Invoke();
        }

        // PORTED_RVA: 0x4bfdd48
        private void InitRoofRenderer(string defaultLayer)
        {
            if (_roofRenderer != null)
            {
                return;
            }

            GameObject roofPrefab = BuilderContainer.RoofPrefab;
            if (roofPrefab == null)
            {
                return;
            }

            MeshFilter meshFilter = roofPrefab.GetComponent<MeshFilter>();
            if (meshFilter == null || meshFilter.sharedMesh == null)
            {
                return;
            }

            _roofRenderer = new RepeatedMeshRenderer();
            int roofLayer = GetRoofLayer(defaultLayer);
            _roofGroup = _roofRenderer.CreateGroup(false);
            _roofBatch = _roofRenderer.CreateBatch(
                _roofGroup,
                meshFilter.sharedMesh,
                0,
                BuilderContainer.RoofDefaultMaterial,
                roofLayer,
                ShadowCastingMode.Off,
                false,
                RoofRenderCellSize);

            MinimapIconController minimapIcon = roofPrefab.GetComponentInChildren<MinimapIconController>(true);
            if (minimapIcon != null && minimapIcon.TryGetComponent(out MeshFilter iconMeshFilter) && iconMeshFilter.sharedMesh != null && minimapIcon.TryGetComponent(out MeshRenderer iconRenderer) && iconRenderer.sharedMaterial != null)
            {
                _roofMinimapIconTemplate = minimapIcon;
                _roofMinimapGroup = _roofRenderer.CreateGroup(_showRoofMinimap);
                _roofMinimapBatch = _roofRenderer.CreateBatch(
                    _roofMinimapGroup,
                    iconMeshFilter.sharedMesh,
                    0,
                    iconRenderer.sharedMaterial,
                    minimapIcon.gameObject.layer,
                    ShadowCastingMode.Off,
                    false,
                    RoofRenderCellSize);
            }

            ShowRoof(_showRoofMinimap);
            UpdateRoofMinimapIconsVisible(CanShowRoofMinimapIcon());
        }

        // PORTED_RVA: 0x4bfe074
        private int GetRoofLayer(string defaultLayer)
        {
            return BuilderContainer.RoofPrefab != null
                ? BuilderContainer.RoofPrefab.layer
                : LayerMask.NameToLayer(defaultLayer);
        }

        // PORTED_RVA: 0x4bfb69c
        private bool AffectsRoof(StructureView structureView)
        {
            if (structureView.StructureType == StructureType.Wall || structureView.ExtremelyHigh)
            {
                return true;
            }
            if (structureView.StructureType == StructureType.Foundation)
            {
                return LocationModel.Description.RoofRequiresFoundation;
            }
            return false;
        }

        // PORTED_RVA: 0x4bfb6f8
        private void MarkToUpdateRoof()
        {
            _updateRoofRequest = _locationController.ViewDescription.UpdateBuilderRoof;
        }

        // PORTED_RVA: 0x4bfe10c
        public void ShowRoof(bool show)
        {
            _showRoof = show;
            _roofHiddenByPlayerInside = !BuilderMode && _showRoof && IsPlayerUnderRoof();
            bool effectiveShow = _showRoof && !_roofHiddenByPlayerInside;
            _roofRenderer?.SetGroupEnabled(_roofGroup, effectiveShow);
            HideFurnitureUnderRoof(effectiveShow);
        }

        private void UpdateRoofPlayerVisibility()
        {
            if (!_showRoof)
            {
                _roofHiddenByPlayerInside = false;
                return;
            }

            bool inside = IsPlayerUnderRoof();
            if (inside == _roofHiddenByPlayerInside)
            {
                return;
            }

            _roofHiddenByPlayerInside = inside;
            bool effectiveShow = _showRoof && !_roofHiddenByPlayerInside;
            _roofRenderer?.SetGroupEnabled(_roofGroup, effectiveShow);
            HideFurnitureUnderRoof(effectiveShow);
        }

        public bool IsPositionUnderRoof(Vector3 worldPosition)
        {
            if (_roof == null || _roof.Count == 0 || BuilderGridWall == null || LocationModel?.Description == null)
            {
                return false;
            }

            BuilderCellCoords coords = LocationModel.Description.RealPointToGrid(worldPosition);
            (int, int) key = BuilderGrid.GetRoofGridKeyByFurnitureCoords(coords, BuilderGridWall);
            return _roof.ContainsKey(key);
        }

        private bool IsPlayerUnderRoof()
        {
            if (_roof == null || _roof.Count == 0 || BattleController == null || BattleController.Character == null)
            {
                return false;
            }

            Vector3 pos = BattleController.Characters != null
                && BattleController.Characters.TryGetValue(BattleController.Character, out var characterController)
                && characterController != null
                && characterController.CachedTransform != null
                ? characterController.CachedTransform.position
                : BattleController.Character.Position;
            return IsPositionUnderRoof(pos);
        }

        // PORTED_RVA: 0x4bfea0c
        public bool IsUnderMinimapRoof(Vector3 worldPosition)
        {
            if (!_showRoofMinimap || BuilderGridWall == null)
            {
                return false;
            }

            if (_updateRoofRequest || _updateRoofProcess)
            {
                return true;
            }

            return IsPositionUnderRoof(worldPosition);
        }

        // PORTED_RVA: 0x4bfe5d0
        private void HideFurnitureUnderRoof(bool roofEnabled)
        {
            if (BuilderGridFurniture == null || BuilderGridWall == null)
            {
                return;
            }

            foreach (var pair in BuilderGridFurniture.Grid)
            {
                BuilderStructureControllerBase controller = pair.Value;
                if (controller == null || controller.StructureView == null || !controller.StructureView.HideByRoof)
                {
                    continue;
                }

                BuilderCellCoords coords = controller.Building != null
                    ? new BuilderCellCoords(controller.Building.X, controller.Building.Y)
                    : new BuilderCellCoords(pair.Key.Item1, pair.Key.Item2);
                (int, int) key = BuilderGrid.GetRoofGridKeyByFurnitureCoords(coords, BuilderGridWall);
                bool hide = roofEnabled && _roof != null && _roof.ContainsKey(key);
                controller.HideByTheRoof(hide);
            }
        }

        // PORTED_RVA: 0x4bf8a00
        private IEnumerator UpdateRoofProcess()
        {
            _updateRoofProcess = true;
            if (_roofJob == null)
            {
                _roofJob = new BuilderRoofChecker(
                    BuilderGridWall,
                    BuilderGridFurniture,
                    BuilderGridFoundation,
                    LocationModel.Description.GridBorder,
                    LocationModel.Description.RoofRequiresFoundation);
            }
            _roofJob.Start();
            yield return _roofJob.WaitFor();
            if (_roofJob.GetError() == null)
            {
                _roof = _roofJob.TakeResult();
                GenerateRoof();
                _updateRoofProcess = false;
            }
            else
            {
                _updateRoofProcess = false;
                _updateRoofRequest = true;
            }
        }

        // PORTED_RVA: 0x4bfeaf0
        private void GenerateRoof()
        {
            _removedRoofKeys.Clear();
            foreach (var pair in _roofTiles)
            {
                if (!_roof.ContainsKey(pair.Key))
                {
                    _removedRoofKeys.Add(pair.Key);
                }
            }

            foreach (var key in _removedRoofKeys)
            {
                RemoveRoofTile(key);
            }
            _removedRoofKeys.Clear();

            foreach (var pair in _roof)
            {
                if (!_roofTiles.ContainsKey(pair.Key))
                {
                    CreateRoofTile(pair.Key, pair.Value);
                }
            }

            ShowRoof(_showRoof);
            UpdateRoofMinimapIconsVisible(CanShowRoofMinimapIcon());
        }

        // PORTED_RVA: 0x4bfeed4
        private void RemoveRoofTile((int, int) key)
        {
            if (!_roofTiles.TryGetValue(key, out RoofTileHandles handles))
            {
                return;
            }

            if (_roofRenderer != null)
            {
                if (handles.Roof.IsValid)
                {
                    _roofRenderer.Remove(in handles.Roof);
                }
                if (handles.MinimapIcon.IsValid)
                {
                    _roofRenderer.Remove(in handles.MinimapIcon);
                }
            }

            _roofTiles.Remove(key);
        }

        // PORTED_RVA: 0x4bfefa8
        private void CreateRoofTile((int, int) key, BuilderCellCoords coords)
        {
            Quaternion rotation = Quaternion.Euler(0f, ((coords.X + coords.Z) % 2) * 90, 0f);
            Vector3 position = BuilderGridWall.GetGridCellPosition(coords);
            Matrix4x4 matrix = Matrix4x4.TRS(position, rotation, Vector3.one);
            RepeatedMeshRenderer.Handle roofHandle = _roofRenderer.Add(_roofBatch, in matrix);
            RepeatedMeshRenderer.Handle minimapHandle = AddRoofMinimapIcon(in matrix);
            _roofTiles[key] = new RoofTileHandles(roofHandle, minimapHandle);
        }

        // PORTED_RVA: 0x4bff1ac
        private RepeatedMeshRenderer.Handle AddRoofMinimapIcon(in Matrix4x4 tileLocalToWorld)
        {
            if (_roofMinimapBatch < 0)
            {
                return default;
            }

            if (_roofMinimapIconTemplate.TryGetStaticLocalToWorld(in tileLocalToWorld, out Matrix4x4 localToWorld))
            {
                return _roofRenderer.Add(_roofMinimapBatch, in localToWorld);
            }

            return default;
        }

        // PORTED_RVA: 0x4bfe14c
        private void AttachRoofMinimapIconRequirementObserver()
        {
            DetachRoofMinimapIconRequirementObserver();
            var requirement = LocationModel?.BuilderModel?.Description?.ShowRoofMinimapIconRequirement;
            if (requirement == null)
            {
                _showRoofMinimapIconRequirementResult = true;
                UpdateRoofMinimapIconsVisible(CanShowRoofMinimapIcon());
                return;
            }

            _showRoofMinimapIconRequirementObserver = FactoryManager.Factory.Build<IRequirementObserver>(requirement.Type, _manager.Player, requirement);
            _showRoofMinimapIconRequirementObserver.Changed += OnShowRoofMinimapIconRequirementChanged;
            _showRoofMinimapIconRequirementObserver.Attach();
            _showRoofMinimapIconRequirementResult = _showRoofMinimapIconRequirementObserver.Check();
            UpdateRoofMinimapIconsVisible(CanShowRoofMinimapIcon());
        }

        // PORTED_RVA: 0x4bff228
        private void DetachRoofMinimapIconRequirementObserver()
        {
            if (_showRoofMinimapIconRequirementObserver != null)
            {
                _showRoofMinimapIconRequirementObserver.Changed -= OnShowRoofMinimapIconRequirementChanged;
                _showRoofMinimapIconRequirementObserver.Detach();
                _showRoofMinimapIconRequirementObserver = null;
            }
        }

        // PORTED_RVA: 0x4bff3a0
        private void OnShowRoofMinimapIconRequirementChanged(IRequirementObserver observer)
        {
            if (observer != null)
            {
                _showRoofMinimapIconRequirementResult = observer.Check();
                UpdateRoofMinimapIconsVisible(CanShowRoofMinimapIcon());
            }
        }

        // PORTED_RVA: 0x4bfe58c
        private bool CanShowRoofMinimapIcon()
        {
            return _showRoofMinimap && _showRoofMinimapIconRequirementResult;
        }

        // PORTED_RVA: 0x4bfe5ac
        private void UpdateRoofMinimapIconsVisible(bool visible)
        {
            _roofRenderer?.SetGroupEnabled(_roofMinimapGroup, visible);
        }

        // PORTED_RVA: 0x4bff484
        private void DisposeRoof()
        {
            DetachRoofMinimapIconRequirementObserver();
            _roofTiles.Clear();
            _roofRenderer?.Dispose();
            _roofRenderer = null;
            _roofMinimapIconTemplate = null;
        }

        // PORTED_RVA: 0x4bfcbb0
        public BuilderStructureControllerBase InstantiateStructure(StructureView structureView, Transform parent, IBuilding building = null)
        {
            var loader = _manager.LoadManager.GetLoader(LoaderType.Builder);
            GameObject prefab = loader.Get<GameObject>(structureView.PrefabAddressable);
            GameObject instance = Object.Instantiate(prefab, parent);
            BuilderStructureControllerBase controller = instance.GetComponent<BuilderStructureControllerBase>();
            controller.Init(_manager, structureView, BattleController, building);
            return controller;
        }

        // PORTED_RVA: 0x4bfb184
        private void RotateStructure(BuilderStructureContainer structureContainer, int rotationIndex, bool instant)
        {
            if (structureContainer == null)
            {
                return;
            }

            structureContainer.RotationIndex = rotationIndex;
            if (structureContainer.Rotations.Count <= rotationIndex || rotationIndex < 0)
            {
                structureContainer.RotationIndex = 0;
            }

            BuilderStructureControllerBase activeStructure = _draftStructureController ?? _selectedStructureController;
            Quaternion gridRot = activeStructure != null
                && activeStructure.StructureView != null
                && _grids.TryGetValue(activeStructure.StructureView.StructureType, out BuilderGrid grid)
                ? grid.GetGridCellRotation(_selectCoords)
                : Quaternion.identity;
            Quaternion targetRot = gridRot * GetStructureRotation(structureContainer);
            structureContainer.RotatorController.SetRotation(targetRot.eulerAngles.y, instant, 5f);
        }

        // PORTED_RVA: 0x4bfb384
        private void TryRotateModel(IBuilding building, int rotationIndex)
        {
            var prop = building.Get<IPrimitiveProperty<int>>("rotation");
            if (prop != null)
            {
                prop.Value = rotationIndex;
            }
        }

        // PORTED_RVA: 0x4bfc430
        private void TurnStructure(BuilderStructureContainer structureContainer, bool instant)
        {
            if (structureContainer == null)
            {
                return;
            }

            structureContainer.RotationIndex++;
            if (structureContainer.RotationIndex >= structureContainer.Rotations.Count)
            {
                structureContainer.RotationIndex = 0;
            }

            BuilderStructureControllerBase activeStructure = _draftStructureController ?? _selectedStructureController;
            Quaternion gridRot = activeStructure != null
                && activeStructure.StructureView != null
                && _grids.TryGetValue(activeStructure.StructureView.StructureType, out BuilderGrid grid)
                ? grid.GetGridCellRotation(_selectCoords)
                : Quaternion.identity;
            Quaternion targetRot = gridRot * GetStructureRotation(structureContainer);
            structureContainer.RotatorController.SetRotation(targetRot.eulerAngles.y, instant, 5f);
        }

        // PORTED_RVA: 0x4bfd128
        public static Quaternion GetStructureRotation(BuilderStructureContainer structureContainer)
        {
            return GetStructureRotation(structureContainer, structureContainer.RotationIndex);
        }

        // PORTED_RVA: 0x4bfbef8
        public static Quaternion GetStructureRotation(BuilderStructureContainer structureContainer, int rotationIndex)
        {
            float y = structureContainer.Rotations.Count > rotationIndex ? structureContainer.Rotations[rotationIndex] : 0f;
            return Quaternion.Euler(0f, y, 0f);
        }

        // PORTED_RVA: 0x4bf9a98
        private RaycastHit? ScreenRaycast(Vector2 screenPosition, StructureType raycastType)
        {
            if (raycastType == StructureType.None)
            {
                return null;
            }

            Ray ray = BattleController.CameraSystemController.LocationCamera.ScreenPointToRay(screenPosition);
            RaycastHit[] hits = Physics.RaycastAll(ray, float.MaxValue, _builderLayerMask);
            RaycastHit? bestHit = null;
            float bestDist = float.MaxValue;

            for (int i = 0; i < hits.Length; i++)
            {
                RaycastHit hit = hits[i];
                BuilderStructureControllerBase structure = ResolveStructureController(hit.collider);
                if (structure != null
                    && (raycastType == StructureType.All || structure.StructureView.StructureType == raycastType)
                    && hit.distance < bestDist)
                {
                    bestDist = hit.distance;
                    bestHit = hit;
                }
            }

            return bestHit;
        }

        // PORTED_RVA: 0x4bf84e4
        private void SetFollowPosition(BuilderCellCoords cellCoords, BuilderGrid grid)
        {
            Vector3 pos = grid.GetGridCellPosition(cellCoords);
            _followPosition = new Vector3(pos.x - 0.75f, pos.y, pos.z - 0.75f);
        }

        // PORTED_RVA: 0x4bf9990
        public void SetFollowPosition(Vector3 position)
        {
            _followPosition = new Vector3(position.x - 0.75f, position.y, position.z - 0.75f);
        }

        // PORTED_RVA: 0x4bfb484
        private void FlexGrass(StructureView structureView, BuilderCellCoords coords, int rotationIndex, bool flex)
        {
            if (structureView.StructureType == StructureType.Furniture)
            {
                var furnitureDesc = _manager.References.BuilderFurnitures.Get<IFurnitureBuildingDescription>(structureView.BaseStucture);
                RectInt rect = furnitureDesc.CalcNecessaryPlace(coords.X, coords.Z, rotationIndex);
                int minX = Math.Min(rect.x, rect.x + rect.width);
                int maxX = Math.Max(rect.x, rect.x + rect.width);
                int minZ = Math.Min(rect.y, rect.y + rect.height);
                int maxZ = Math.Max(rect.y, rect.y + rect.height);
                for (int x = minX; x < maxX; x++)
                {
                    for (int z = minZ; z < maxZ; z++)
                    {
                        FlexGrass(new BuilderCellCoords(x, z), flex);
                    }
                }
            }
            else if (structureView.StructureType == StructureType.Foundation)
            {
                FlexGrass(coords, flex);
            }
        }

        // PORTED_RVA: 0x4bff50c
        private void FlexGrass(BuilderCellCoords coords, bool flex)
        {
            int cellScale = BuilderGridFoundation.CellSize;
            Vector3 pos = BuilderGridFoundation.GetGridCellPosition(coords);
            float size = cellScale * 1.75f;
            float half = size * 0.5f;
            Rect flexZone = new Rect(pos.x - half, pos.z - half, size, size);
            _locationController.FlexGrass(flexZone, flex, 0.15f);
        }

        // PORTED_RVA: 0x4bff5e4
        private void LoadBuilderSetup()
        {
            IBuilderModel builderModel = LocationModel.BuilderModel;

            foreach (IGradableBuilding foundation in builderModel.Foundations)
            {
                StructureView view = _manager.References.GradesViews[foundation.CurrentGradeDescription.Id];
                BuilderCellCoords coords = GetViewCoords(foundation);
                LoadBuilding(foundation, view, coords, 0);
                FlexGrass(coords, true);
            }

            foreach (IGradableBuilding wall in builderModel.Walls)
            {
                StructureView view = _manager.References.GradesViews[wall.CurrentGradeDescription.Id];
                BuilderCellCoords coords = GetViewCoords(wall);
                LoadBuilding(wall, view, coords, 0);
            }

            List<IFurnitureBuilding> loadedFurniture = new List<IFurnitureBuilding>();
            foreach (IFurnitureBuilding furniture in builderModel.Furnitures)
            {
                StructureView view = _manager.References.FurnitureViews[furniture.Id];
                BuilderCellCoords coords = GetViewCoords(furniture);
                LoadBuilding(furniture, view, coords, furniture.RotationIndex);
                FlexGrass(view, coords, furniture.RotationIndex, true);
                loadedFurniture.Add(furniture);
            }

            RemoveDestroyedFurniture(loadedFurniture, builderModel);

            foreach (IFurnitureBuilding wallDecor in builderModel.WallDecors)
            {
                StructureView view = _manager.References.FurnitureViews[wallDecor.Id];
                BuilderCellCoords coords = GetViewCoords(wallDecor);
                LoadBuilding(wallDecor, view, coords, 0);
            }

            builderModel.Walls.Removed += OnWallRemovedByFoundation;
            builderModel.WallDecors.Removed += OnWallDecorRemovedByWall;
        }

        // PORTED_RVA: 0x4c00a0c
        private void RemoveDestroyedFurniture(List<IFurnitureBuilding> furnitureList, IBuilderModel builderModel)
        {
            foreach (IFurnitureBuilding furniture in furnitureList.Except(builderModel.Furnitures).ToList())
            {
                BuilderModelOnRemoveFurniture(furniture, furniture.X, furniture.Y, false);
            }
        }

        // PORTED_RVA: 0x4c0095c
        private void LoadBuilding(IBuilding model, StructureView structureView, BuilderCellCoords coords, int rotationIndex)
        {
            CompleteBuildingByCoords(model, structureView, coords, rotationIndex);
        }

        // PORTED_RVA: 0x4c00e44
        public async IAwaiter<(ECheckBuilding, IBuilding, PaymentResult)> TryCompleteBuildingInModel(StructureView structureView, BuilderCellCoords? checkCoords = null, int gradeIndex = 0, int rotateIndex = 0)
        {
            BuilderCellCoords selectCoords = checkCoords ?? _selectCoords;
            IBuilderModel builderModel = LocationModel.BuilderModel;

            switch (structureView.StructureType)
            {
                case StructureType.Foundation:
                    return await CompleteFoundationBuild(structureView, gradeIndex, selectCoords, builderModel);
                case StructureType.Wall:
                    return await CompleteWallBuild(structureView, gradeIndex, selectCoords, builderModel);
                case StructureType.Furniture:
                {
                    var furnitureResult = await CompleteFurnitureBuildingInModel(structureView, rotateIndex, selectCoords);
                    return (furnitureResult.Item1, furnitureResult.Item2, default);
                }
                case StructureType.WallDecor:
                    return await CompleteWallDecorBuild(structureView, selectCoords, builderModel);
                default:
                    return (ECheckBuilding.ERROR, null, default);
            }
        }

        // PORTED_RVA: 0x4c00f58
        private async IAwaiter<(ECheckBuilding, IBuilding, PaymentResult)> CompleteFoundationBuild(StructureView structureView, int gradeIndex, BuilderCellCoords selectCoords, IBuilderModel builderModel)
        {
            var desc = _manager.References.BuilderFoundaments.Get<IGradableBuildingDescription>(structureView.BaseStucture);
            ECheckBuilding check = builderModel.CheckBuildFoundation(_manager.Player, selectCoords.X, selectCoords.Z, desc, gradeIndex);
            if (check != ECheckBuilding.OK)
            {
                return (check, null, default);
            }

            var result = await builderModel.BuildGradeFoundation(_manager.Player, selectCoords.X, selectCoords.Z, desc, gradeIndex, true, false);
            if (result.IsRight)
            {
                return (ECheckBuilding.OK, result.AsRight.Item1, result.AsRight.Item2);
            }
            return (ECheckBuilding.ERROR, null, default);
        }

        // PORTED_RVA: 0x4c01070
        private async IAwaiter<(ECheckBuilding, IBuilding, PaymentResult)> CompleteWallBuild(StructureView structureView, int gradeIndex, BuilderCellCoords selectCoords, IBuilderModel builderModel)
        {
            var desc = _manager.References.BuilderWalls.Get<IGradableBuildingDescription>(structureView.BaseStucture);
            ECheckBuilding check = builderModel.CheckBuildWall(_manager.Player, selectCoords.X, selectCoords.Z, desc, gradeIndex);
            if (check != ECheckBuilding.OK)
            {
                return (check, null, default);
            }

            var result = await builderModel.BuildGradeWall(_manager.Player, selectCoords.X, selectCoords.Z, desc, gradeIndex, true);
            if (result.IsRight)
            {
                return (ECheckBuilding.OK, result.AsRight.Item1, result.AsRight.Item2);
            }
            return (ECheckBuilding.ERROR, null, default);
        }

        // PORTED_RVA: 0x4c01188
        private async IAwaiter<(ECheckBuilding, IBuilding, PaymentResult)> CompleteWallDecorBuild(StructureView structureView, BuilderCellCoords selectCoords, IBuilderModel builderModel)
        {
            var desc = _manager.References.BuilderFurnitures.Get<IFurnitureBuildingDescription>(structureView.BaseStucture);
            ECheckBuilding check = builderModel.CheckBuildWallDecor(_manager.Player, selectCoords.X, selectCoords.Z, desc);
            if (check != ECheckBuilding.OK)
            {
                return (check, null, default);
            }

            var result = await builderModel.BuildWallDecor(_manager.Player, selectCoords.X, selectCoords.Z, desc, true);
            if (result.IsRight)
            {
                return (ECheckBuilding.OK, result.AsRight, default);
            }
            return (ECheckBuilding.ERROR, null, default);
        }

        // PORTED_RVA: 0x4bfd474
        private ECheckBuilding CheckCompleteBuildingInModel(StructureView structureView, int gradeIndex, BuilderCellCoords? checkCoords = null)
        {
            BuilderCellCoords coords = checkCoords ?? _selectCoords;
            IBuilderModel builderModel = LocationModel.BuilderModel;

            switch (structureView.StructureType)
            {
                case StructureType.Foundation:
                {
                    var desc = _manager.References.BuilderFoundaments.Get<IGradableBuildingDescription>(structureView.BaseStucture);
                    return builderModel.CheckBuildFoundation(_manager.Player, coords.X, coords.Z, desc, gradeIndex);
                }
                case StructureType.Wall:
                {
                    var desc = _manager.References.BuilderWalls.Get<IGradableBuildingDescription>(structureView.BaseStucture);
                    return builderModel.CheckBuildWall(_manager.Player, coords.X, coords.Z, desc, gradeIndex);
                }
                case StructureType.WallDecor:
                {
                    if (_locationController.BlockedSlots.CheckSlot(coords))
                    {
                        return ECheckBuilding.ERROR_PLACE;
                    }
                    var desc = _manager.References.BuilderFurnitures.Get<IFurnitureBuildingDescription>(structureView.BaseStucture);
                    return builderModel.CheckBuildWallDecor(_manager.Player, coords.X, coords.Z, desc);
                }
                default:
                    return ECheckBuilding.ERROR;
            }
        }

        // PORTED_RVA: 0x4c01294
        public bool CheckBuildingPrice(StructureView structureView)
        {
            if (structureView == null)
            {
                return false;
            }

            int gradeIndex = structureView.GetStructureGrade(_manager.References);
            switch (structureView.StructureType)
            {
                case StructureType.Foundation:
                {
                    var desc = _manager.References.BuilderFoundaments.Get<IGradableBuildingDescription>(structureView.BaseStucture);
                    return desc.Grades[gradeIndex].BuildPrice.Check(_manager.Player, _manager.EntityContext.Arguments);
                }
                case StructureType.Wall:
                {
                    var desc = _manager.References.BuilderWalls.Get<IGradableBuildingDescription>(structureView.BaseStucture);
                    return desc.Grades[gradeIndex].BuildPrice.Check(_manager.Player, _manager.EntityContext.Arguments);
                }
                case StructureType.Furniture:
                case StructureType.WallDecor:
                {
                    var desc = _manager.References.BuilderFurnitures.Get<IFurnitureBuildingDescription>(structureView.BaseStucture);
                    return desc.BuildPrice.Check(_manager.Player, _manager.EntityContext.Arguments);
                }
                default:
                    return false;
            }
        }

        // PORTED_RVA: 0x4c019c8
        public static BuilderCellCoords GetViewCoords(IBuilding building)
        {
            return new BuilderCellCoords(building.X, building.Y);
        }

        // PORTED_RVA: 0x4c01ae0
        public async IAwaiter<(ECheckBuilding, IGradableBuilding)> TryUpgradeBuildingInModel(StructureType type, BuilderCellCoords? checkCoords = null)
        {
            BuilderCellCoords selectCoords = checkCoords ?? _selectCoords;
            IBuilderModel builderModel = LocationModel.BuilderModel;

            switch (type)
            {
                case StructureType.Foundation:
                    return await CompleteFoundationGrade(selectCoords, builderModel);
                case StructureType.Wall:
                    return await CompleteWallGrade(selectCoords, builderModel);
                default:
                    return (ECheckBuilding.ERROR, null);
            }
        }

        // PORTED_RVA: 0x4c01bd8
        private async IAwaiter<(ECheckBuilding, IGradableBuilding)> CompleteWallGrade(BuilderCellCoords selectCoords, IBuilderModel builderModel)
        {
            ECheckBuilding check = builderModel.CheckWallGrade(_manager.Player, selectCoords.X, selectCoords.Z);
            if (check != ECheckBuilding.OK)
            {
                return (check, null);
            }

            var result = await builderModel.WallGrade(_manager.Player, selectCoords.X, selectCoords.Z);
            if (result.IsRight)
            {
                return (ECheckBuilding.OK, result.AsRight as IGradableBuilding);
            }
            return (ECheckBuilding.ERROR, null);
        }

        // PORTED_RVA: 0x4c01cc4
        private async IAwaiter<(ECheckBuilding, IGradableBuilding)> CompleteFoundationGrade(BuilderCellCoords selectCoords, IBuilderModel builderModel)
        {
            ECheckBuilding check = builderModel.CheckFoundationGrade(_manager.Player, selectCoords.X, selectCoords.Z);
            if (check != ECheckBuilding.OK)
            {
                return (check, null);
            }

            var result = await builderModel.FoundationGrade(_manager.Player, selectCoords.X, selectCoords.Z);
            if (result.IsRight)
            {
                return (ECheckBuilding.OK, result.AsRight as IGradableBuilding);
            }
            return (ECheckBuilding.ERROR, null);
        }

        // PORTED_RVA: 0x4c01db0
        public ECheckBuilding CheckToUpgradeBuildingInModel(StructureType type, BuilderCellCoords? checkCoords = null)
        {
            BuilderCellCoords coords = checkCoords ?? _selectCoords;
            IBuilderModel builderModel = LocationModel.BuilderModel;

            switch (type)
            {
                case StructureType.Foundation:
                    return builderModel.CheckFoundationGrade(_manager.Player, coords.X, coords.Z);
                case StructureType.Wall:
                    return builderModel.CheckWallGrade(_manager.Player, coords.X, coords.Z);
                default:
                    return ECheckBuilding.ERROR;
            }
        }

        // PORTED_RVA: 0x4c01f60
        public async IAwaiter<ECheckBuilding> TryDestroyBuildingInModel(StructureType type, BuilderCellCoords? checkCoords = null)
        {
            BuilderCellCoords selectCoords = checkCoords ?? _selectCoords;
            switch (type)
            {
                case StructureType.Foundation:
                    return await CompleteFoundationDestroy(selectCoords);
                case StructureType.Wall:
                    return await CompleteWallDestroy(selectCoords);
                case StructureType.WallDecor:
                    return await TryCompleteWallDecorRemoveInModel(selectCoords);
                case StructureType.Furniture:
                    return await TryCompleteFurnitureRemoveInModel(selectCoords);
                default:
                    return ECheckBuilding.ERROR;
            }
        }

        // PORTED_RVA: 0x4c02058
        public async IAwaiter<ECheckBuilding> TryPickUpBuildingInModel(StructureType type, BuilderCellCoords? checkCoords = null)
        {
            BuilderCellCoords selectCoords = checkCoords ?? _selectCoords;
            switch (type)
            {
                case StructureType.Foundation:
                    return await CompleteFoundationPickUp(selectCoords);
                case StructureType.Wall:
                    return await CompleteWallPickUp(selectCoords);
                case StructureType.WallDecor:
                    return await TryCompleteWallDecorRemoveInModel(selectCoords);
                case StructureType.Furniture:
                    return await TryCompleteFurnitureRemoveInModel(selectCoords);
                default:
                    return ECheckBuilding.ERROR;
            }
        }

        // PORTED_RVA: 0x4c024ec
        private async IAwaiter<ECheckBuilding> CompleteWallDestroy(BuilderCellCoords selectCoords)
        {
            IBuilderModel builderModel = LocationModel.BuilderModel;
            ECheckBuilding check = builderModel.CheckRemoveWall(_manager.Player, selectCoords.X, selectCoords.Z);
            if (check != ECheckBuilding.OK)
            {
                return check;
            }

            var result = await builderModel.RemoveWall(selectCoords.X, selectCoords.Z, true, true);
            if (result.IsRight)
            {
                AwardDisassembleReward(result.AsRight);
                return ECheckBuilding.OK;
            }
            return ECheckBuilding.ERROR;
        }

        // PORTED_RVA: 0x4c02258
        private async IAwaiter<ECheckBuilding> CompleteWallPickUp(BuilderCellCoords selectCoords)
        {
            IBuilderModel builderModel = LocationModel.BuilderModel;
            ECheckBuilding check = builderModel.CheckPickUpWall(_manager.Player, selectCoords.X, selectCoords.Z);
            if (check != ECheckBuilding.OK)
            {
                return check;
            }

            var result = await builderModel.PickUpWall(selectCoords.X, selectCoords.Z, true, true);
            if (result.IsRight)
            {
                ShowPickUpReward(result.AsRight);
                return ECheckBuilding.OK;
            }
            return ECheckBuilding.ERROR;
        }

        // PORTED_RVA: 0x4c025cc
        private async IAwaiter<ECheckBuilding> CompleteFoundationDestroy(BuilderCellCoords selectCoords)
        {
            IBuilderModel builderModel = LocationModel.BuilderModel;
            ECheckBuilding check = builderModel.CheckRemoveFoundation(_manager.Player, selectCoords.X, selectCoords.Z);
            if (check != ECheckBuilding.OK)
            {
                return check;
            }

            var result = await builderModel.RemoveFoundation(selectCoords.X, selectCoords.Z, true, true);
            if (result.IsRight)
            {
                AwardDisassembleReward(result.AsRight);
                return ECheckBuilding.OK;
            }
            return ECheckBuilding.ERROR;
        }

        // PORTED_RVA: 0x4c0217c
        private async IAwaiter<ECheckBuilding> CompleteFoundationPickUp(BuilderCellCoords selectCoords)
        {
            IBuilderModel builderModel = LocationModel.BuilderModel;
            ECheckBuilding check = builderModel.CheckPickUpFoundation(_manager.Player, selectCoords.X, selectCoords.Z);
            if (check != ECheckBuilding.OK)
            {
                return check;
            }

            var result = await builderModel.PickUpFoundation(selectCoords.X, selectCoords.Z, true, true);
            if (result.IsRight)
            {
                ShowPickUpReward(result.AsRight);
                return ECheckBuilding.OK;
            }
            return ECheckBuilding.ERROR;
        }

        // PORTED_RVA: 0x4c026a8
        public ECheckBuilding CheckDestroyBuildingInModel(StructureType type, BuilderCellCoords? checkCoords = null)
        {
            BuilderCellCoords coords = checkCoords ?? _selectCoords;
            IBuilderModel builderModel = LocationModel.BuilderModel;

            switch (type)
            {
                case StructureType.Foundation:
                    return builderModel.CheckRemoveFoundation(_manager.Player, coords.X, coords.Z);
                case StructureType.Wall:
                    return builderModel.CheckRemoveWall(_manager.Player, coords.X, coords.Z);
                case StructureType.WallDecor:
                    return builderModel.CheckRemoveWallDecor(_manager.Player, coords.X, coords.Z);
                case StructureType.Furniture:
                    return builderModel.CheckRemoveFurniture(_manager.Player, LocationModel, coords.X, coords.Z);
                default:
                    return ECheckBuilding.ERROR;
            }
        }

        // PORTED_RVA: 0x4c029c8
        public ECheckBuilding CheckPickUpBuildingInModel(StructureType type, BuilderCellCoords? checkCoords = null)
        {
            BuilderCellCoords coords = checkCoords ?? _selectCoords;
            IBuilderModel builderModel = LocationModel.BuilderModel;

            switch (type)
            {
                case StructureType.Foundation:
                    return builderModel.CheckPickUpFoundation(_manager.Player, coords.X, coords.Z);
                case StructureType.Wall:
                    return builderModel.CheckPickUpWall(_manager.Player, coords.X, coords.Z);
                case StructureType.WallDecor:
                    return builderModel.CheckRemoveWallDecor(_manager.Player, coords.X, coords.Z);
                case StructureType.Furniture:
                    return builderModel.CheckRemoveFurniture(_manager.Player, LocationModel, coords.X, coords.Z);
                default:
                    return ECheckBuilding.ERROR;
            }
        }

        // PORTED_RVA: 0x4beac70
        public BuilderStructureControllerBase GetBuildingController(IBuilding building, int x = 0, int z = 0)
        {
            BuilderCellCoords coords = GetViewCoords(building);
            BuilderGrid grid = GetBuildingGrid(building);
            return grid.Grid.TryGetValue(grid.Key(coords), out BuilderStructureControllerBase controller) ? controller : null;
        }

        // PORTED_RVA: 0x4c02c38
        public StructureView GetBuildingStructureView(IBuilding building)
        {
            if (building is IGradableBuilding gradable)
            {
                return _manager.References.GradesViews[gradable.CurrentGradeDescription.Id];
            }
            return _manager.References.FurnitureViews[building.Id];
        }

        // PORTED_RVA: 0x4c02e74
        public async IAwaiter<ECheckBuilding> DisassembleBuildingInModel(IBuilding building, bool useFx = false)
        {
            if (building is not IFurnitureBuilding furniture)
            {
                return ECheckBuilding.ERROR;
            }

            BuilderCellCoords coords = GetViewCoords(furniture);
            var result = await LocationModel.BuilderModel.RemoveFurniture(_manager.Player, LocationModel, coords.X, coords.Z, useFx);
            if (result.IsRight)
            {
                AwardDisassembleReward(result.AsRight);
                return ECheckBuilding.OK;
            }
            return ECheckBuilding.ERROR;
        }

        // PORTED_RVA: 0x4c02f68
        private void OnWallRemovedByFoundation(IGradableBuildingsCollection buildingsCollection, IGradableBuilding building)
        {
            BuilderGridWall.RemoveStructure(new BuilderCellCoords(building.X, building.Y), true);
            AwardDisassembleReward(building);
        }

        // PORTED_RVA: 0x4c03098
        private void OnWallDecorRemovedByWall(IFurnitureBuilding building)
        {
            BuilderGridWallDecor.RemoveStructure(new BuilderCellCoords(building.X, building.Y), false);
        }

        // PORTED_RVA: 0x4bfd960
        public ECheckBuilding CheckCompleteFurnitureBuildingInModel(StructureView structureView, int rotationIndex, BuilderCellCoords? checkCoords = null)
        {
            BuilderCellCoords coords = checkCoords ?? _selectCoords;
            if (CheckFurnitureBlockedSlots(structureView, coords, rotationIndex))
            {
                return ECheckBuilding.ERROR_PLACE;
            }

            var desc = _manager.References.BuilderFurnitures.Get<IFurnitureBuildingDescription>(structureView.BaseStucture);
            return LocationModel.BuilderModel.CheckBuildFurniture(_manager.Player, coords.X, coords.Z, rotationIndex, desc);
        }

        // PORTED_RVA: 0x4c033ac
        public async IAwaiter<(ECheckBuilding, IBuilding)> CompleteFurnitureBuildingInModel(StructureView structureView, int rotationIndex, BuilderCellCoords? coords = null)
        {
            BuilderCellCoords selectCoords = coords ?? _selectCoords;
            ECheckBuilding check = CheckCompleteFurnitureBuildingInModel(structureView, rotationIndex, selectCoords);
            if (check != ECheckBuilding.OK)
            {
                return (check, null);
            }

            var desc = _manager.References.BuilderFurnitures.Get<IFurnitureBuildingDescription>(structureView.BaseStucture);
            var result = await LocationModel.BuilderModel.BuildFurniture(_manager.Player, LocationModel, selectCoords.X, selectCoords.Z, rotationIndex, desc, true, false);
            if (result.IsRight)
            {
                return (ECheckBuilding.OK, result.AsRight);
            }
            return (ECheckBuilding.ERROR, null);
        }

        // PORTED_RVA: 0x4c034b8
        public bool CheckTranslateBuildingInModel(StructureView structureView, int newRotationIndex, BuilderCellCoords? checkCoords = null)
        {
            if (structureView.StructureType == StructureType.Furniture)
            {
                return CheckTranslateFurnitureInModel(structureView, newRotationIndex, checkCoords) == ECheckBuilding.OK;
            }
            if (structureView.StructureType == StructureType.WallDecor)
            {
                return CheckTranslateWallDecorInModel(checkCoords) == ECheckBuilding.OK;
            }
            return false;
        }

        // PORTED_RVA: 0x4bfdb90
        private ECheckBuilding CheckTranslateFurnitureInModel(StructureView structureView, int newRotationIndex, BuilderCellCoords? checkCoords = null)
        {
            if (!_movedSourceCoords.HasValue)
            {
                return ECheckBuilding.ERROR;
            }

            BuilderCellCoords newCoords = checkCoords ?? _selectCoords;
            if (CheckFurnitureBlockedSlots(structureView, newCoords, newRotationIndex))
            {
                return ECheckBuilding.ERROR_PLACE;
            }

            BuilderCellCoords oldCoords = _movedSourceCoords.Value;
            return LocationModel.BuilderModel.CheckTranslateFurniture(_manager.Player, oldCoords.X, oldCoords.Z, newCoords.X, newCoords.Z, newRotationIndex);
        }

        // PORTED_RVA: 0x4bfd7d0
        private ECheckBuilding CheckTranslateWallDecorInModel(BuilderCellCoords? checkCoords = null)
        {
            if (!_movedSourceCoords.HasValue)
            {
                return ECheckBuilding.ERROR;
            }

            BuilderCellCoords oldCoords = _movedSourceCoords.Value;
            BuilderCellCoords newCoords = checkCoords ?? _selectCoords;
            return LocationModel.BuilderModel.CheckTranslateWallDecor(_manager.Player, oldCoords.X, oldCoords.Z, newCoords.X, newCoords.Z);
        }

        // PORTED_RVA: 0x4c03508
        public async IAwaiter<bool> TryCompleteBuildingTranslateInModel(StructureView structureView, int newRotationIndex, BuilderCellCoords? checkCoords = null)
        {
            if (!_movedSourceCoords.HasValue)
            {
                return false;
            }

            BuilderCellCoords oldCoords = _movedSourceCoords.Value;
            BuilderCellCoords newCoords = checkCoords ?? _selectCoords;

            if (structureView.StructureType == StructureType.Furniture)
            {
                ECheckBuilding check = CheckTranslateFurnitureInModel(structureView, newRotationIndex, newCoords);
                if (check != ECheckBuilding.OK)
                {
                    return false;
                }

                var result = await LocationModel.BuilderModel.TranslateFurniture(oldCoords.X, oldCoords.Z, newCoords.X, newCoords.Z, newRotationIndex);
                return result.IsRight;
            }

            if (structureView.StructureType == StructureType.WallDecor)
            {
                ECheckBuilding check = CheckTranslateWallDecorInModel(newCoords);
                if (check != ECheckBuilding.OK)
                {
                    return false;
                }

                var result = await LocationModel.BuilderModel.TranslateWallDecor(oldCoords.X, oldCoords.Z, newCoords.X, newCoords.Z);
                return result.IsRight;
            }

            return false;
        }

        // PORTED_RVA: 0x4c031bc
        private bool CheckFurnitureBlockedSlots(StructureView structureView, BuilderCellCoords coords, int rotationIndex)
        {
            var desc = _manager.References.BuilderFurnitures.Get<IFurnitureBuildingDescription>(structureView.BaseStucture);
            RectInt rect = desc.CalcNecessaryPlace(coords.X, coords.Z, rotationIndex);
            int minX = Math.Min(rect.x, rect.x + rect.width);
            int maxX = Math.Max(rect.x, rect.x + rect.width);
            int minZ = Math.Min(rect.y, rect.y + rect.height);
            int maxZ = Math.Max(rect.y, rect.y + rect.height);

            for (int x = minX; x < maxX; x++)
            {
                for (int z = minZ; z < maxZ; z++)
                {
                    if (_locationController.BlockedSlots.CheckSlot(new BuilderCellCoords(x, z)))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        // PORTED_RVA: 0x4c02334
        private async IAwaiter<ECheckBuilding> TryCompleteFurnitureRemoveInModel(BuilderCellCoords checkCoords)
        {
            ECheckBuilding check = CheckToCompleteFurnitureRemoveInModel(checkCoords);
            if (check != ECheckBuilding.OK)
            {
                return check;
            }

            var result = await LocationModel.BuilderModel.RemoveFurniture(_manager.Player, LocationModel, checkCoords.X, checkCoords.Z, true);
            if (result.IsRight)
            {
                ShowPickUpReward(result.AsRight);
                return ECheckBuilding.OK;
            }
            return ECheckBuilding.ERROR;
        }

        // PORTED_RVA: 0x4c02410
        private async IAwaiter<ECheckBuilding> TryCompleteWallDecorRemoveInModel(BuilderCellCoords checkCoords)
        {
            IBuilderModel builderModel = LocationModel.BuilderModel;
            ECheckBuilding check = builderModel.CheckRemoveWallDecor(_manager.Player, checkCoords.X, checkCoords.Z);
            if (check != ECheckBuilding.OK)
            {
                return check;
            }

            var result = await builderModel.RemoveWallDecor(_manager.Player, LocationModel, checkCoords.X, checkCoords.Z, true);
            if (result.IsRight)
            {
                ShowPickUpReward(result.AsRight);
                return ECheckBuilding.OK;
            }
            return ECheckBuilding.ERROR;
        }

        // PORTED_RVA: 0x4c028a4
        private ECheckBuilding CheckToCompleteFurnitureRemoveInModel(BuilderCellCoords? checkCoords = null)
        {
            BuilderCellCoords coords = checkCoords ?? _selectCoords;
            return LocationModel.BuilderModel.CheckRemoveFurniture(_manager.Player, LocationModel, coords.X, coords.Z);
        }

        // PORTED_RVA: 0x4c03614
        public async IAwaiter<bool> FurnitureDestroyInModel(BuilderCellCoords? checkCoords, bool sendEvent = false, bool useFx = false)
        {
            BuilderCellCoords coords = checkCoords ?? _selectCoords;
            var result = await LocationModel.BuilderModel.RemoveFurniture(_manager.Player, LocationModel, coords.X, coords.Z, useFx);
            return result.IsRight;
        }

        // PORTED_RVA: 0x4c0371c
        public override void Dispose()
        {
            DetachDelayBuilder();
            RemoveListeners();

            if (LocationModel?.BuilderModel != null)
            {
                LocationModel.BuilderModel.OnAddFurniture -= BuilderModelOnAddFurniture;
                LocationModel.BuilderModel.OnRemoveFurniture -= BuilderModelOnRemoveFurniture;
                LocationModel.BuilderModel.OnAddWallDecor -= BuilderModelOnAddWallDecor;
                LocationModel.BuilderModel.OnRemoveWallDecor -= BuilderModelOnRemoveWallDecor;
                LocationModel.BuilderModel.OnAddGradeBuilding -= BuilderModelOnAddGradeBuilding;
                LocationModel.BuilderModel.OnRemoveGradeBuilding -= BuilderModelOnRemoveGradeBuilding;
                LocationModel.BuilderModel.OnCellUnlocked -= BuilderModelOnCellUnlocked;

                if (LocationModel.BuilderModel.Walls != null)
                {
                    LocationModel.BuilderModel.Walls.Removed -= OnWallRemovedByFoundation;
                }
                if (LocationModel.BuilderModel.WallDecors != null)
                {
                    LocationModel.BuilderModel.WallDecors.Removed -= OnWallDecorRemovedByWall;
                }
            }

            if (_builderTabSelection != null)
            {
                _builderTabSelection.Selected -= OnBuilderTabSelected;
                if (_builderTabSelection.Item != null)
                {
                    DetachBuilderTab(_builderTabSelection.Item);
                }
                _builderTabSelection = null;
            }

            if (BattleController?.BattleUiModelView != null)
            {
                BattleController.BattleUiModelView.UiSelection.Selected -= OnSelectedUI;
            }

            foreach (var grid in _grids.Values)
            {
                grid.Dispose();
            }
            _grids.Clear();

            DisposeFoundationGridMask();
            DisposeRoof();

            _roofJob = null;

            CallDisposed();
        }
    }
}
