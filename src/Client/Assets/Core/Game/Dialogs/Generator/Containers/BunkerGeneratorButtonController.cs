// PORTED_CLASS: Assets.Core.Game.Dialogs.Generator.Containers.BunkerGeneratorButtonController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Generator.Containers
{
    public class BunkerGeneratorButtonController : ControllerBase
    {
        public GeneratorDialogButtonContainer Container;
        private bool _state;

        // PORTED_RVA: 0x5176cb8
        public void Init(bool isActive)
        {
            SetActive(isActive);
        }

        // PORTED_RVA: 0x51776d4
        public void SetActive(bool isActive)
        {
            _state = isActive;
            Container.Image.sprite = isActive ? Container.EnableImage : Container.DisableImage;
            Container.Text.color = isActive ? Container.EnableColor : Container.DisableColor;
            Container.ButtonObject.SetActive(isActive);
        }

        // PORTED_RVA: 0x51777a4
        public override void Dispose()
        {
        }

        // PORTED_RVA: 0x51777a8
        public BunkerGeneratorButtonController()
        {
        }
    }
}
