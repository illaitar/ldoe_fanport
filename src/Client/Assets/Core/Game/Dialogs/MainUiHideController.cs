// PORTED_CLASS: Assets.Core.Game.Dialogs.MainUiHideController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Manager;
using Common.ReactCore;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class MainUiHideController : IController
    {
        private readonly GameManager _manager;

        // PORTED_RVA: 0x4d4547c
        public MainUiHideController(GameManager manager)
        {
            _manager = manager;
        }

        // PORTED_RVA: 0x4d454ac
        public void Activate()
        {
            SetMainUiEnabled(false);
        }

        // PORTED_RVA: 0x4d455fc
        public void Deactivate()
        {
            SetMainUiEnabled(true);
        }

        // PORTED_RVA: 0x4d454b4
        private void SetMainUiEnabled(bool isEnabled)
        {
            if (_manager.GameSceneManager.CurrentScene == null)
            {
                return;
            }

            _manager.GameSceneManager.CurrentScene.SceneController.UiController.EnableUi(isEnabled);
        }
    }
}
