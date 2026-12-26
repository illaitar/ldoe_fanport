// PORTED_CLASS: Assets.Core.Manager.TutorAnalyticListener
using Assets.Core.Models.BoolFlags;
using Assets.Core.Models.Resources;

namespace Assets.Core.Manager
{
    internal class TutorAnalyticListener
    {
        private BoolFlag _boolFlag;
        private readonly IResource _tutorialStepResource;
        private readonly BoolFlag _skipTutorial;

        // PORTED_RVA: 0x57d0ca0
        public TutorAnalyticListener(GameManager manager, BoolFlag boolFlag, string key)
        {
            _boolFlag = boolFlag;
            _tutorialStepResource = manager.Player.Resources["tutorial_step_resource"];
            _skipTutorial = manager.Player.BoolFlags["tutorial_version"];
        }

        // PORTED_RVA: 0x57d0e08
        public void Init()
        {
            if (_boolFlag != null)
            {
                _boolFlag.Changed += BoolFlagChanged;
            }
        }

        // PORTED_RVA: 0x57d0e98
        private void BoolFlagChanged()
        {
            if (_skipTutorial.IsActive)
            {
                return;
            }

            double amount = _tutorialStepResource.GetAmount();
            _tutorialStepResource.SetAmount((int)amount + 1);
        }

        // PORTED_RVA: 0x57d0fe8
        public void Dispose()
        {
            if (_boolFlag != null)
            {
                _boolFlag.Changed -= BoolFlagChanged;
            }

            _boolFlag = null;
        }
    }
}
