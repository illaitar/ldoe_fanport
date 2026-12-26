// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.LevelUpButtonController
using Extensions;
using Assets.Core.Factory;
using Assets.Core.Game.Dialogs.PlayerPerks;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver;
using Assets.Core.Models.Resources;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons
{
    public class LevelUpButtonController : ControllerBase
    {
        [Space]
        public GameObject Root;
        public Button Button;

        private GameManager _manager;
        private IResource _claimedPerkPointsResource;
        private IExperienceResource _experience;
        private LevelUpButtonDescription _description;
        private IRequirementObserver _needsShowLevelUpObserver;

        // PORTED_RVA: 0x4d0723c
        public void Init(GameManager manager)
        {
            _manager = manager;
            _description = new LevelUpButtonDescription(string.Empty, _manager.References.ContentViews["level_up_button"].ParamsNode);
            _experience = _manager.Player.Resources.Get<IExperienceResource>("experience");
            _experience.LevelChanged += OnLevelChanged;
            _claimedPerkPointsResource = _manager.Player.Resources[_manager.References.PlayerPerks.ClaimedPerkPointsResourceId];
            _claimedPerkPointsResource.AmountChanged += OnPerkPointsChanged;
            _needsShowLevelUpObserver = FactoryManager.Factory.Build<IRequirementObserver>(
                _description.LevelUpAvailable.Type,
                new object[] { _manager.Player, _description.LevelUpAvailable });
            _needsShowLevelUpObserver.Attach();
            _needsShowLevelUpObserver.Changed += OnNeedsShowLevelUpRequirementChanged;
            Button.onClick.AddListener(OnShowDialogClick);
            UpdateButton();
        }

        // PORTED_RVA: 0x4d07ce4
        private void OnNeedsShowLevelUpRequirementChanged(IRequirementObserver observer)
        {
            UpdateButton();
        }

        // PORTED_RVA: 0x4d07ce8
        private void OnLevelChanged(IResource resource, int oldvalue, int newvalue)
        {
            UpdateButton();
        }

        // PORTED_RVA: 0x4d07cec
        private void OnPerkPointsChanged(IResource resource, double oldvalue, double newvalue)
        {
            UpdateButton();
        }

        // PORTED_RVA: 0x4d07a3c
        private void UpdateButton()
        {
            double points = _manager.References.Amounts[_manager.References.PlayerPerks.PointsAmountId].Amount
                .Generate(_manager.Player, _manager.EntityContext.Arguments);
            bool show = points > 0d && _description.LevelUpAvailable.Check(_manager.Player, _manager.EntityContext.Arguments);
            Root.SetSafeActive(show);
        }

        // PORTED_RVA: 0x4d07cf0
        private void OnShowDialogClick()
        {
            PerksDialog dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<PerksDialog>("perks");
            if (dialog.IsShow)
            {
                return;
            }

            _manager.SoundManager.PlaySound("sounds/interface/main_click");
            dialog.Show();
        }

        // PORTED_RVA: 0x4d07dc8
        public override void Dispose()
        {
            if (_claimedPerkPointsResource != null)
            {
                _claimedPerkPointsResource.AmountChanged -= OnPerkPointsChanged;
            }
            if (_experience != null)
            {
                _experience.LevelChanged -= OnLevelChanged;
            }
            if (_needsShowLevelUpObserver != null)
            {
                _needsShowLevelUpObserver.Detach();
                _needsShowLevelUpObserver.Changed -= OnNeedsShowLevelUpRequirementChanged;
            }
            Button.onClick.RemoveListener(OnShowDialogClick);
            Root.SetSafeActive(false);
        }

        // PORTED_RVA: 0x4d08114
        public LevelUpButtonController()
        {
        }
    }
}
