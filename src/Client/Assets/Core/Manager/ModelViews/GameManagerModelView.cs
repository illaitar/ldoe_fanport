// PORTED_CLASS: Assets.Core.Manager.ModelViews.GameManagerModelView
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.LocationNotifications;
using Assets.Core.Game.Battle.Gui.UIHighlightTips;
using Assets.Core.Game.Dialogs.Craft;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager.ModelViews.Ads;
using Assets.ThirdParty.IDFAPlugin;

namespace Assets.Core.Manager.ModelViews
{
    public class GameManagerModelView
    {
        private readonly Dictionary<string, DpadModelView> _quickButtonsDpadModelView;
        private readonly ITimers _timersSystem;

        // PORTED_RVA: 0x583f214
        public TooltipModelView TooltipModelView { get; }

        // PORTED_RVA: 0x583f21c
        public DialogModelView DialogsModel { get; }

        // PORTED_RVA: 0x583f224
        public DialogModelView ModalDialogModelView { get; }

        // PORTED_RVA: 0x583f22c
        public SecondsRateModelView SecondsRate { get; }

        // PORTED_RVA: 0x583f234
        public ITimers Timers => _timersSystem;

        // PORTED_RVA: 0x583f23c
        public DpadModelView DpadModelView { get; }

        // PORTED_RVA: 0x583f244
        public BuilderModeModelView BuilderModeModelView { get; }

        // PORTED_RVA: 0x583f24c
        public TransportModeModelView TransportModeModelView { get; }

        // PORTED_RVA: 0x583f254
        public CameraModelView CameraModelView { get; }

        // PORTED_RVA: 0x583f25c
        public UiFrameModelView UiFrameModelView { get; }

        // PORTED_RVA: 0x583f264
        public ShopModelView ShopModelView { get; }

        // PORTED_RVA: 0x583f26c
        public SystemEventsModelView SystemEventsModelView { get; }

        // PORTED_RVA: 0x583f274
        public ModalDialogsManager ModalDialogsManager { get; }

        // PORTED_RVA: 0x583f27c
        public LoadManager LoadManager { get; }

        // PORTED_RVA: 0x583f284
        public FishingDialogModelView FishingDialogModelView { get; }

        // PORTED_RVA: 0x583f28c
        public NativeReturnModel NativeReturnModel { get; }

        // PORTED_RVA: 0x583f294
        public UiButtonsModelView UiButtonsModelView { get; private set; }

        // PORTED_RVA: 0x583f2a4
        public ObjectsCacheManager CacheManager { get; }

        // PORTED_RVA: 0x583f2ac
        public LocationNotificationModelView LocationNotificationModelView { get; }

        // PORTED_RVA: 0x583f2b4
        public IdfaModelView IdfaModel { get; }

        // PORTED_RVA: 0x583f2bc
        public BattleUiModelView BattleUiModelView { get; }

        // PORTED_RVA: 0x583f2c4
        public SoundModelView SoundModelView { get; }

        // PORTED_RVA: 0x583f2cc
        public AdsModelView AdsModelView { get; }

        // PORTED_RVA: 0x583f2d4
        public CraftViewModel CraftViewModel { get; private set; }

        // PORTED_RVA: 0x583f2e4
        public string ActiveQuickSlotTag { get; set; }

        // PORTED_RVA: 0x583f2f4
        public IViewContext ViewContext { get; private set; }

        // PORTED_RVA: 0x583f304
        public GameEventsManager GameEventsManager { get; set; }

        // PORTED_RVA: 0x583f314
        public TaskTipsModelView TaskTipsModelView { get; }

        // PORTED_RVA: 0x583f31c
        public UIHighlightTipModelView UIHighlightTipModelView { get; }

        // PORTED_RVA: 0x583f324
        public SpawnPrefabHighlightTipModelView SpawnPrefabHighlightTipModelView { get; }

        // PORTED_RVA: 0x583f32c
        public DecorativeNotifyQueue DecorativeNotifyQueue { get; private set; }

        // PORTED_RVA: 0x583f33c
        public UiToolkitElementsStorage UiToolkitElements { get; }

        // PORTED_RVA: 0x583f344
        public RecipeUnlockModelView RecipeUnlockModelView { get; } = new RecipeUnlockModelView();

        // PORTED_RVA: 0x583f34c
        public InventoryViewModel InventoryViewModel { get; }

        // PORTED_RVA: 0x583f354
        protected GameManagerModelView()
        {
            SecondsRate = new SecondsRateModelView();
            DpadModelView = new DpadModelView();
            BuilderModeModelView = new BuilderModeModelView();
            CameraModelView = new CameraModelView();
            TransportModeModelView = new TransportModeModelView();
            ShopModelView = new ShopModelView();
            UiFrameModelView = new UiFrameModelView();
            SystemEventsModelView = new SystemEventsModelView();
            FishingDialogModelView = new FishingDialogModelView();
            NativeReturnModel = new NativeReturnModel();
            LocationNotificationModelView = new LocationNotificationModelView();
            SoundModelView = new SoundModelView();
            AdsModelView = new AdsModelView();
            IdfaModel = new IdfaModelView();
            BattleUiModelView = new BattleUiModelView();
            UiToolkitElements = new UiToolkitElementsStorage();
            _quickButtonsDpadModelView = new Dictionary<string, DpadModelView>
            {
                ["quick"] = new DpadModelView(),
                ["second_quick"] = new DpadModelView(),
                ["companion_ability"] = new DpadModelView()
            };
        }

        // PORTED_RVA: 0x583f918
        public GameManagerModelView(GameManager manager)
            : this()
        {
            InventoryViewModel = manager.InventoryViewModel;
            LoadManager = manager.LoadManager;
            TooltipModelView = new TooltipModelView(manager);
            TaskTipsModelView = new TaskTipsModelView(manager);
            UIHighlightTipModelView = new UIHighlightTipModelView(manager, this);
            SpawnPrefabHighlightTipModelView = new SpawnPrefabHighlightTipModelView();
            ModalDialogsManager = manager.ModalDialogsManager;
            DialogsModel = new DialogModelView();
            ModalDialogModelView = new DialogModelView();
            CacheManager = manager.CacheManager;
            _timersSystem = manager.TimersSystem;
        }

        // PORTED_RVA: 0x583faf8
        public GameManagerModelView(GameManager manager, GameManagerModelView modelViewDonor)
            : this()
        {
            TooltipModelView = new TooltipModelView(manager);
            TaskTipsModelView = new TaskTipsModelView(manager);
            UIHighlightTipModelView = new UIHighlightTipModelView(manager, this);
            SpawnPrefabHighlightTipModelView = new SpawnPrefabHighlightTipModelView();
            ModalDialogsManager = manager.ModalDialogsManager;
            DialogsModel = modelViewDonor.DialogsModel;
            ModalDialogModelView = modelViewDonor.ModalDialogModelView;
            CacheManager = manager.CacheManager;
            _timersSystem = manager.TimersSystem;
        }

        // PORTED_RVA: 0x583fc94
        public void Init(GameManager manager)
        {
            ViewContext = manager.Context.ViewContext;
            UiButtonsModelView = new UiButtonsModelView(manager.References);
            CraftViewModel = new CraftViewModel(manager);
            TooltipModelView.Init();
            TaskTipsModelView.Init();
            UIHighlightTipModelView.Init();
            DecorativeNotifyQueue = new DecorativeNotifyQueue(DialogsModel);
            DecorativeNotifyQueue.Activate();
        }

        // PORTED_RVA: 0x583fdf4
        public DpadModelView GetQuickButtonDpadModelView(string quickButtonId)
        {
            return _quickButtonsDpadModelView[quickButtonId];
        }

        // PORTED_RVA: 0x583fe4c
        public void Dispose()
        {
            TooltipModelView.Dispose();
            TaskTipsModelView.Dispose();
            UIHighlightTipModelView.Dispose();
            SecondsRate.ClearSubscriptions();
            BuilderModeModelView.ClearSubscriptions();
            DecorativeNotifyQueue?.Deactivate();
        }
    }
}
