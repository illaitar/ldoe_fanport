// PORTED_CLASS: Assets.Core.Game.Battle.Gui.Tooltips.TooltipViewContainer
namespace Assets.Core.Game.Battle.Gui.Tooltips
{
    public class TooltipViewContainer : global::UnityEngine.MonoBehaviour, global::Assets.Core.Game.Battle.Gui.Tooltips.ITooltipViewProvider
    {
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Canvas _canvas;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Camera _uiCamera;
        public global::Assets.Core.Game.Battle.Gui.Tooltips.TooltipView TooltipView;
        public global::Assets.Core.Game.Battle.Gui.Tooltips.SpellItemTooltipView SpellItemTooltipView;
        public global::Assets.Core.Game.Battle.Gui.Tooltips.WeaponTooltipView WeaponTooltipView;
        public global::Assets.Core.Game.Battle.Gui.Tooltips.TabTooltipView TabTooltipView;

        // PORTED_RVA: 0x4c8d194
        public void Start()
        {
            global::UnityEngine.RectTransform canvasRect = _canvas.transform as global::UnityEngine.RectTransform;
            global::UnityEngine.Camera uiCamera = _canvas.renderMode == global::UnityEngine.RenderMode.ScreenSpaceOverlay ? null : _uiCamera;
            TooltipView.Init(uiCamera, canvasRect);
            SpellItemTooltipView.Init(uiCamera, canvasRect);
            WeaponTooltipView.Init(uiCamera, canvasRect);
            TabTooltipView.Init(uiCamera, canvasRect);
        }

        // PORTED_RVA: 0x4c8d2d0
        public bool TryGetView(global::Assets.Core.Game.Battle.Gui.Tooltips.TooltipParamsType type, out global::Assets.Core.Game.Battle.Gui.Tooltips.ITooltipView view)
        {
            switch (type)
            {
                case global::Assets.Core.Game.Battle.Gui.Tooltips.TooltipParamsType.Sync:
                    return TryUse(TooltipView, out view);
                case global::Assets.Core.Game.Battle.Gui.Tooltips.TooltipParamsType.Weapon:
                    return TryUse(WeaponTooltipView, out view);
                case global::Assets.Core.Game.Battle.Gui.Tooltips.TooltipParamsType.SpellItem:
                    return TryUse(SpellItemTooltipView, out view);
                case global::Assets.Core.Game.Battle.Gui.Tooltips.TooltipParamsType.Tab:
                    return TryUse(TabTooltipView, out view);
                default:
                    view = null;
                    return false;
            }
        }

        // PORTED_RVA: 0x4c8d338
        private static bool TryUse(global::UnityEngine.MonoBehaviour candidate, out global::Assets.Core.Game.Battle.Gui.Tooltips.ITooltipView view)
        {
            view = candidate == null ? null : candidate as global::Assets.Core.Game.Battle.Gui.Tooltips.ITooltipView;
            return view != null;
        }

        // PORTED_RVA: 0x4c8d3e8
        public void Dispose()
        {
            TooltipView.Dispose();
            SpellItemTooltipView.Dispose();
            WeaponTooltipView.Dispose();
            TabTooltipView.Dispose();
        }

        // PORTED_RVA: 0x4c8d458
        public TooltipViewContainer()
        {
        }
    }
}
