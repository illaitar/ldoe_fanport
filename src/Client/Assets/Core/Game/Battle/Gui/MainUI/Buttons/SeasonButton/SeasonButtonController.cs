// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.SeasonButton.SeasonButtonController
using System.Collections.Generic;
using Assets.Core.Game.Shop.Views.Abonement;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Content;
using Assets.Core.Models.Diaries;
using Assets.Core.Models.DomainSpecificLanguage.Labels;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Seasons;
using Assets.Core.Models.Shop.ShopAbonement;
using Extensions;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons.SeasonButton
{
    public class SeasonButtonController : UiPushButtonController
    {
        private SeasonLineAbonementViewDescription _abonementViewDescription;
        private DiaryDescription _diaryDescription;
        private ShopQuestsBoxDescription _abonementDescription;
        private IExperienceResource _bpExperienceResource;
        private SeasonDescription _seasonDescription;
        private IResource _bpPremiumResource;
        private IResource _bpPlusPremiumResource;
        private IExperienceResource _bpPlusExperienceResource;
        private ILabel _currentSeasonIdLabel;
        private string _currentSeasonId;

        // PORTED_RVA: 0x4d14ff0
        // PORTED_RVA: 0x4d14ff8
        public SeasonButtonContainer SeasonContainer { get; private set; }

        // PORTED_RVA: 0x4d15000
        public override string KeyId => "season_button";

        // PORTED_RVA: 0x4d15040
        public override string InputActionId => "General/Season";

        // PORTED_RVA: 0x4d15080
        protected override void OnInit()
        {
            SeasonContainer = Container as SeasonButtonContainer;
            ContentView contentView = Manager.References.ContentViews["seasons_battle_pass"];
            string labelId = contentView.ParamsNode.GetString("current_seasons_battle_pass_id_label_id", string.Empty);
            _currentSeasonIdLabel = Manager.References.Labels[labelId].Label;
            _currentSeasonId = _currentSeasonIdLabel.GetLabel(Manager.Player, Manager.EntityContext.Arguments);
            InitializeForCurrentSeason();
            Manager.ModelView.SecondsRate.OnTick += OnTick;
            UpdateNotifications();
        }

        // PORTED_RVA: 0x4d153b8
        private void InitializeForCurrentSeason()
        {
            ContentView contentView = Manager.References.ContentViews["seasons_battle_pass"];
            string seasonId = contentView.ParamsNode.TryGetNode(_currentSeasonId).GetString("season_id", string.Empty);
            _seasonDescription = Manager.References.Seasons[seasonId];
            _diaryDescription = Manager.References.Diaries[_seasonDescription.DiaryId];
            _abonementDescription = Manager.References.ShopAbonementsDescriptions.Get<ShopQuestsBoxDescription>(_seasonDescription.ShopAbonementId);
            _abonementViewDescription = Manager.References.ShopAbonementViewDescriptions.Get<SeasonLineAbonementViewDescription>(_seasonDescription.ShopAbonementId);

            _bpExperienceResource = Manager.Player.Resources.Get<IExperienceResource>(_abonementViewDescription.GetExperienceResourceId(Circuit.BattlePass));
            _bpPlusExperienceResource = Manager.Player.Resources.Get<IExperienceResource>(_abonementViewDescription.GetExperienceResourceId(Circuit.BattlePassPlus));
            _bpPremiumResource = Manager.Player.Resources.Get<IResource>(_abonementViewDescription.GetPremiumResourceId(Circuit.BattlePass));
            _bpPlusPremiumResource = Manager.Player.Resources.Get<IResource>(_abonementViewDescription.GetPremiumResourceId(Circuit.BattlePassPlus));

            _bpExperienceResource.LevelChanged += OnLevelChanged;
            _bpPlusExperienceResource.LevelChanged += OnLevelChanged;
            _bpPremiumResource.AmountChanged += OnPremiumChanged;
            _bpPlusPremiumResource.AmountChanged += OnPremiumChanged;
            _diaryDescription.AddOnChange(Manager.Player, OnDiaryChanged);
        }

        // PORTED_RVA: 0x4d15cd0
        private void DisposeForCurrentSeason()
        {
            _bpExperienceResource.LevelChanged -= OnLevelChanged;
            _bpPlusExperienceResource.LevelChanged -= OnLevelChanged;
            _bpPremiumResource.AmountChanged -= OnPremiumChanged;
            _bpPlusPremiumResource.AmountChanged -= OnPremiumChanged;
            _diaryDescription.RemoveOnChange(Manager.Player, OnDiaryChanged);
        }

        // PORTED_RVA: 0x4d1600c
        private void OnTick()
        {
            string seasonId = _currentSeasonIdLabel.GetLabel(Manager.Player, Manager.EntityContext.Arguments);
            if (_currentSeasonId == seasonId)
            {
                return;
            }

            DisposeForCurrentSeason();
            _currentSeasonId = seasonId;
            InitializeForCurrentSeason();
            UpdateNotifications();
        }

        // PORTED_RVA: 0x4d1614c
        protected override void OnSetButtonEnable(bool state)
        {
            if (SeasonContainer == null)
            {
                return;
            }

            UpdateNotifications();
        }

        // PORTED_RVA: 0x4d161c4
        private void OnLevelChanged(IResource resource, int oldvalue, int newvalue)
        {
            UpdateNotifications();
        }

        // PORTED_RVA: 0x4d161c8
        private void OnPremiumChanged(IResource resource, double oldvalue, double newvalue)
        {
            UpdateNotifications();
        }

        // PORTED_RVA: 0x4d161cc
        private void OnDiaryChanged(int oldValue, int newValue)
        {
            UpdateNotifications();
        }

        // PORTED_RVA: 0x4d161d0
        protected override void StateActivated()
        {
            Manager.AnalyticsManager.SeasonButtonClick();
        }

        // PORTED_RVA: 0x4d161f4
        protected override void StateDeactivated()
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            var param = new Dictionary<string, object>
            {
                { "start_tab", "battlepass" }
            };
            Manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams("season", param));
            Manager.ModelView.DialogsModel.AddActionOnHiddenCurrentDialog(OnHide);
        }

        // PORTED_RVA: 0x4d164a0
        private void OnHide(string dialogId)
        {
            Manager.ModelView.DialogsModel.RemoveActionOnHiddenCurrentDialog(OnHide);
            UpdateNotifications();
        }

        // PORTED_RVA: 0x4d15c04
        private void UpdateNotifications()
        {
            if (EnableStatusListener.UiEnabled)
            {
                int notifications = GetBattlePassNotifications();
                if (notifications > 0)
                {
                    SeasonContainer.NotificationGo.SetSafeActive(true);
                    SeasonContainer.NotificationState.State = 1;
                    SeasonContainer.NotificationLabel.text = notifications.ToString();
                    return;
                }
            }

            SeasonContainer.NotificationGo.SetSafeActive(false);
        }

        // PORTED_RVA: 0x4d16590
        private int GetBattlePassNotifications()
        {
            if (!_seasonDescription.RewardsAvailableRequirement.Check(Manager.Player))
            {
                return 0;
            }

            int count = _abonementDescription.GetRewardsCount(Manager, Circuit.BattlePass);
            IRequirement plusRequirement = _abonementDescription.GetCircuitActiveRequirement(Circuit.BattlePassPlus);
            int plusCount = plusRequirement.Check(Manager.Player, Manager.EntityContext.Arguments)
                ? _abonementDescription.GetRewardsCount(Manager, Circuit.BattlePassPlus)
                : 0;
            return plusCount + count;
        }

        // PORTED_RVA: 0x4d16774
        protected override void OnDispose()
        {
            Manager.ModelView.SecondsRate.OnTick -= OnTick;
            DisposeForCurrentSeason();
        }

        // PORTED_RVA: 0x4d16814
        public SeasonButtonController()
        {
        }
    }
}
