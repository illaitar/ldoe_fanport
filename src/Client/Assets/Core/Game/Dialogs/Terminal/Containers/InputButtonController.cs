// PORTED_CLASS: Assets.Core.Game.Dialogs.Terminal.Containers.InputButtonController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Terminal.Containers
{
    public class InputButtonController : ControllerBase
    {
        public InputButtonContainer Container;

        // PORTED_RVA: 0x4dd620c
        // PORTED_RVA: 0x4dd660c
        public event OnButtonClickHandle OnButtonClick;

        // PORTED_RVA: 0x4dd5198
        public void Init()
        {
            Container.Button.onClick.AddListener(ButtonClicked);
        }

        // PORTED_RVA: 0x4dd6ca4
        private void ButtonClicked()
        {
            OnButtonClick(Container.Text.text);
        }

        // PORTED_RVA: 0x4dd6cdc
        public override void Dispose()
        {
            Container.Button.onClick.RemoveListener(ButtonClicked);
        }

        // PORTED_RVA: 0x4dd6d74
        public InputButtonController()
        {
        }
    }
}
