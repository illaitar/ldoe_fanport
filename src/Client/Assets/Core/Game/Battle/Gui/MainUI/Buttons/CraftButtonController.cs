// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.CraftButtonController
using System.Linq;
using Extensions;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Research;
using Assets.Core.Models.Resources;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons
{
    public class CraftButtonController : UiPushButtonController
    {
        private GameManager _manager;
        private IExperienceResource _experienceResource;

        // PORTED_RVA: 0x4d05d0c
        // PORTED_RVA: 0x4d05d14
        public CraftButtonContainer CraftContainer { get; private set; }

        // PORTED_RVA: 0x4d05d1c
        public override string InputActionId => "General/Craft";

        // PORTED_RVA: 0x4d05d5c
        public override string KeyId => "recipes_button";

        // PORTED_RVA: 0x4d05d9c
        protected override void OnInit()
        {
            _manager = Manager;
            CraftContainer = (CraftButtonContainer)Container;
            _experienceResource = Manager.Player.Resources.Get<IExperienceResource>("experience");
            _experienceResource.LevelChanged += OnLevelChanged;
            _manager.Player.Researches.ResearchViewed += OnResearchViewed;
            _manager.Player.Researches.ResearchDiscovered += OnResearchDiscovered;
            UpdateAvailablePoints();
            CraftContainer.PointsCountLabel.Prepare();
        }

        // PORTED_RVA: 0x4d06158
        protected override void OnDispose()
        {
            _experienceResource.LevelChanged -= OnLevelChanged;
            _manager.Player.Researches.ResearchViewed -= OnResearchViewed;
            _manager.Player.Researches.ResearchDiscovered -= OnResearchDiscovered;
            CraftContainer.PointsCountLabel.Release();
        }

        // PORTED_RVA: 0x4d06330
        private void OnResearchDiscovered(IResearch research)
        {
            UpdateAvailablePoints();
        }

        // PORTED_RVA: 0x4d06334
        private void OnLevelChanged(IResource resource, int oldvalue, int newvalue)
        {
            UpdateAvailablePoints();
        }

        // PORTED_RVA: 0x4d06338
        protected override void StateDeactivated()
        {
            _manager.SoundManager.PlaySound("sounds_craft_window");
            _manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams("craft"));
        }

        // PORTED_RVA: 0x4d06434
        private void OnResearchViewed(IResearch research)
        {
            UpdateAvailablePoints();
        }

        // PORTED_RVA: 0x4d060c8
        private void UpdateAvailablePoints()
        {
            int amount = GetNewAmount();
            if (amount > 0)
            {
                CraftContainer.PointsGo.SetSafeActive(true);
                CraftContainer.PointsCountLabel.text = amount.ToString();
            }
            else
            {
                CraftContainer.PointsGo.SetSafeActive(false);
            }
        }

        // PORTED_RVA: 0x4d06438
        private int GetNewAmount()
        {
            return _manager.Player.Researches.Count(research => research.CheckIsNew(_manager.Player));
        }

        // PORTED_RVA: 0x4d064d4
        public CraftButtonController()
        {
        }
    }
}
