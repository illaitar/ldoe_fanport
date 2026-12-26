// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.BuildButtons.BuilderTooltipController
using Extensions;

namespace Assets.Core.Game.Battle.Gui.BuilderUI.BuildButtons
{
    public class BuilderTooltipController : ControllerBase
    {
        public BuilderTooltipContainer Container;
        private string _text;

        // PORTED_RVA: 0x4cbeecc
        public void Init()
        {
        }

        // PORTED_RVA: 0x4cbfef8
        public void Show(string text)
        {
            _text = text;
            Container.TooltipLabel.text = _text;
            Container.TooltipGo.SetSafeActive(true);
        }

        // PORTED_RVA: 0x4cc01dc
        public void Hide()
        {
            Container.TooltipLabel.text = _text;
            Container.TooltipGo.SetSafeActive(false);
        }

        // PORTED_RVA: 0x4cc022c
        public override void Dispose()
        {
        }

        // PORTED_RVA: 0x4cc0230
        public BuilderTooltipController()
        {
        }
    }
}
