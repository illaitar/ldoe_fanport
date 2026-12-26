// PORTED_CLASS: Assets.Core.Game.Battle.Gui.Tooltips.TooltipViewRegistry
namespace Assets.Core.Game.Battle.Gui.Tooltips
{
    public sealed class TooltipViewRegistry : global::Assets.Core.Game.Battle.Gui.Tooltips.ITooltipViewProvider
    {
        private readonly global::Assets.Core.Game.Battle.Gui.Tooltips.ITooltipViewProvider[] _providers;

        // PORTED_RVA: 0x4c8d460
        public TooltipViewRegistry(params global::Assets.Core.Game.Battle.Gui.Tooltips.ITooltipViewProvider[] providers)
        {
            _providers = providers;
        }

        // PORTED_RVA: 0x4c8d490
        public bool TryGetView(global::Assets.Core.Game.Battle.Gui.Tooltips.TooltipParamsType type, out global::Assets.Core.Game.Battle.Gui.Tooltips.ITooltipView view)
        {
            for (int i = 0; i < _providers.Length; i++)
            {
                if (_providers[i].TryGetView(type, out view))
                {
                    return true;
                }
            }

            view = null;
            return false;
        }
    }
}
