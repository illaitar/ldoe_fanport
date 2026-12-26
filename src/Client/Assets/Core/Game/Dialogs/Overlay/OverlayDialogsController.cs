// PORTED_CLASS: Assets.Core.Game.Dialogs.Overlay.OverlayDialogsController
using Assets.Core.Any.Addressable;
using Assets.Core.Game.Dialogs.Base;
using Assets.Core.Game.Dialogs.Companions;
using Assets.Core.Manager;
using Common.ReactCore;

namespace Assets.Core.Game.Dialogs.Overlay
{
    public sealed class OverlayDialogsController : DialogsControllerBase
    {
        private readonly GameManager _manager;
        private readonly WindowLayerContext _layerContext;
        private readonly BundleLoader _loader;
        private readonly UiToolkitWindowCache _windowCache;

        // PORTED_RVA: 0x4dc7f00
        public OverlayDialogsController(
            GameManager manager,
            DialogsModel model,
            WindowLayerContext layerContext,
            BundleLoader loader)
            : base(model)
        {
            _windowCache = new UiToolkitWindowCache("new_trophy_road_dialog", "end_game_shop_dialog");
            _manager = manager;
            _layerContext = layerContext;
            _loader = loader;
        }

        // PORTED_RVA: 0x4dc8054
        protected override bool CanShow(IDialogModel model)
        {
            if (model is CompanionDialogModel)
            {
                GameSceneManager sceneManager = _manager.GameSceneManager;
                if (sceneManager.IsLoading
                    || sceneManager.CurrentScene?.SceneController?.UiController == null
                    || _manager.Player.Character.IsDead)
                {
                    return false;
                }
            }

            string id = model.DialogDescription.Id;
            return !_windowCache.IsCached(id) || !_model.HasDialog(id);
        }

        // PORTED_RVA: 0x4dc8288
        protected override IController CreateDialogLoadController(IDialogModel model)
        {
            return new OverlayDialogLoadController(_manager, model, _layerContext, _loader, _windowCache);
        }
    }
}
