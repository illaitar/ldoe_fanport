// PORTED_CLASS: Assets.Core.Game.Dialogs.Companions.CompanionDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Kefir.Unity.UIToolkitQuery;
using UIToolkit.Library.Tweens;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs.Companions
{
    public sealed class CompanionDialogContainer : UiToolkitWindowContainer
    {
        [Serializable]
        public sealed class UxmlSerializedData : VisualElement.UxmlSerializedData
        {
            // PORTED_RVA: 0x5303870
            public override object CreateInstance()
            {
                return new CompanionDialogContainer();
            }

            // PORTED_RVA: 0x53038c4
            public UxmlSerializedData()
            {
            }
        }

        private TweenAnimationElement _animations;
        private VisualElement _cardList;
        private VisualElement _characterStage;
        private VisualElement _characterPreview;
        private Button _perkSlot;
        private VisualElement _perkIcon;
        private Button _firePerkSlot;
        private CompanionInfoPanelContainer _info;
        private CompanionStatContainer _damage;
        private CompanionStaminaPanelContainer _stamina;
        private CompanionCurrencyContainer _restoreCurrency;
        private CompanionCurrencyContainer _coinCurrency;
        private VisualElement _restoreAmount;
        private Label _restoreAmountValue;
        private VisualElement _skills;
        private VisualElement _resourcesDivider;
        private VisualElement _resources;
        private VisualElement _levelUpHolder;
        private Button _levelUpButton;
        private VisualElement _statusPlate;
        private VisualElement _restTimer;
        private Label _restTimerValue;
        private VisualElement _partyHolder;
        private Button _partyButton;
        private LocalizedLabel _partyButtonText;
        private Label _partyButtonCost;
        private VisualElement _partyButtonCostIcon;
        private VisualElement _sidePanel;
        private Button _sidePanelButton;
        private VisualElement _sidePanelCloseBg;
        private Button _skillsTab;
        private Button _historyTab;
        private ScrollView _skillList;
        private ScrollView _history;
        private Label _historyName;
        private Label _historyText;
        private LocalizedLabel _levelUpHint;
        private Button _closeButton;
        private VisualElement _upgradeLevelHeader;
        private Label _upgradeLevelFrom;
        private VisualElement _upgradeLevelArrow;
        private Label _upgradeLevelTo;
        private VisualElement _upgradeMaxBadge;
        private VisualElement _upgradeRankHeader;
        private VisualElement _upgradeStars;
        private Label _upgradeRankLevel;
        private Label _upgradeRankMaxLevel;
        private VisualElement _upgradeStats;
        private VisualElement _upgradeResult;
        private LocalizedLabel _upgradeResultText;
        private VisualElement _upgradeResultRanks;
        private Label _upgradeResultFrom;
        private Label _upgradeResultTo;

        // PORTED_RVA: 0x5300c9c
        // PORTED_RVA: 0x5300ca4
        public TweenGroup SidePanelSlide { get; private set; }
        // PORTED_RVA: 0x5300cb4
        // PORTED_RVA: 0x5300cbc
        public TweenGroup UpgradeZoom { get; private set; }
        // PORTED_RVA: 0x5300ccc
        // PORTED_RVA: 0x5300cd4
        public TweenGroup UpgradeMainOut { get; private set; }
        // PORTED_RVA: 0x5300ce4
        // PORTED_RVA: 0x5300cec
        public TweenGroup UpgradePanelIn { get; private set; }
        // PORTED_RVA: 0x5300cfc
        // PORTED_RVA: 0x5300d04
        public TweenGroup UpgradeFx { get; private set; }
        // PORTED_RVA: 0x5300d14
        // PORTED_RVA: 0x5300d1c
        public TweenGroup UpgradeStarPulse { get; private set; }
        // PORTED_RVA: 0x5300d2c
        // PORTED_RVA: 0x5300d34
        public TweenGroup UpgradeStarDone { get; private set; }
        // PORTED_RVA: 0x5300d44
        // PORTED_RVA: 0x5300d4c
        public LocalizedLabel LevelUpButtonText { get; private set; }
        // PORTED_RVA: 0x5300d5c
        // PORTED_RVA: 0x5300d64
        public LocalizedLabel CloseButtonText { get; private set; }
        // PORTED_RVA: 0x5300d74
        // PORTED_RVA: 0x5300d7c
        public VisualTreeAsset CardTemplate { get; private set; }
        // PORTED_RVA: 0x5300d8c
        // PORTED_RVA: 0x5300d94
        public VisualTreeAsset SkillSlotTemplate { get; private set; }
        // PORTED_RVA: 0x5300da4
        // PORTED_RVA: 0x5300dac
        public VisualTreeAsset ResourceSlotTemplate { get; private set; }
        // PORTED_RVA: 0x5300dbc
        // PORTED_RVA: 0x5300dc4
        public VisualTreeAsset SkillCardTemplate { get; private set; }

        // PORTED_RVA: 0x5301980
        public TweenAnimationElement Animations => _animations ??= this.Q<TweenAnimationElement>("animations");
        // PORTED_RVA: 0x5300304
        public VisualElement CardList => _cardList ??= this.Q("card-list");
        // PORTED_RVA: 0x5301c30
        public VisualElement CharacterStage => _characterStage ??= this.Q("character-stage");
        // PORTED_RVA: 0x5301cdc
        public VisualElement CharacterPreview => _characterPreview ??= this.Q("character-preview");
        // PORTED_RVA: 0x5301d88
        public Button PerkSlot => _perkSlot ??= this.Q<Button>("perk-slot");
        // PORTED_RVA: 0x5301e34
        public VisualElement PerkIcon => _perkIcon ??= this.Q("perk-icon");
        // PORTED_RVA: 0x5301ee0
        public Button FirePerkSlot => _firePerkSlot ??= this.Q<Button>("fire-perk-slot");
        // PORTED_RVA: 0x5301200
        public CompanionInfoPanelContainer Info => _info ??= this.Q<CompanionInfoPanelContainer>("info-panel");
        // PORTED_RVA: 0x5301464
        public CompanionStatContainer Damage => _damage ??= this.QTemplate<CompanionStatContainer>("stat-damage");
        // PORTED_RVA: 0x53015d4
        public CompanionStaminaPanelContainer Stamina => _stamina ??= this.Q<CompanionStaminaPanelContainer>("stamina-panel");
        // PORTED_RVA: 0x5301878
        public CompanionCurrencyContainer RestoreCurrency => _restoreCurrency ??= this.QTemplate<CompanionCurrencyContainer>("currency-ticket");
        // PORTED_RVA: 0x53018fc
        public CompanionCurrencyContainer CoinCurrency => _coinCurrency ??= this.QTemplate<CompanionCurrencyContainer>("currency-coin");
        // PORTED_RVA: 0x5301f8c
        public VisualElement RestoreAmount => _restoreAmount ??= this.Q("restore-amount");
        // PORTED_RVA: 0x5302038
        public Label RestoreAmountValue => _restoreAmountValue ??= this.Q<Label>("restore-amount-value");
        // PORTED_RVA: 0x53020e4
        public VisualElement Skills => _skills ??= this.Q("skills");
        // PORTED_RVA: 0x5302190
        public VisualElement ResourcesDivider => _resourcesDivider ??= this.Q("divider-resources");
        // PORTED_RVA: 0x530223c
        public VisualElement Resources => _resources ??= this.Q("resources");
        // PORTED_RVA: 0x53022e8
        public VisualElement LevelUpHolder => _levelUpHolder ??= this.Q("level-up-holder");
        // PORTED_RVA: 0x5301a2c
        public Button LevelUpButton => _levelUpButton ??= this.Q<Button>("button-level-up");
        // PORTED_RVA: 0x5302394
        public VisualElement StatusPlate => _statusPlate ??= this.Q("status-plate");
        // PORTED_RVA: 0x5302440
        public VisualElement RestTimer => _restTimer ??= this.Q("rest-timer");
        // PORTED_RVA: 0x53024ec
        public Label RestTimerValue => _restTimerValue ??= this.Q<Label>("rest-timer-value");
        // PORTED_RVA: 0x5302598
        public VisualElement PartyHolder => _partyHolder ??= this.Q("dismiss-holder");
        // PORTED_RVA: 0x5302644
        public Button PartyButton => _partyButton ??= this.Q<Button>("button-dismiss");
        // PORTED_RVA: 0x53026f0
        public LocalizedLabel PartyButtonText => _partyButtonText ??= this.Q<LocalizedLabel>("dismiss-text");
        // PORTED_RVA: 0x530279c
        public Label PartyButtonCost => _partyButtonCost ??= this.Q<Label>("dismiss-cost");
        // PORTED_RVA: 0x5302848
        public VisualElement PartyButtonCostIcon => _partyButtonCostIcon ??= this.Q("dismiss-cost-icon");
        // PORTED_RVA: 0x53028f4
        public VisualElement SidePanel => _sidePanel ??= this.Q("side-panel");
        // PORTED_RVA: 0x53029a0
        public Button SidePanelButton => _sidePanelButton ??= this.Q<Button>("button-side-panel");
        // PORTED_RVA: 0x5302a4c
        public VisualElement SidePanelCloseBg => _sidePanelCloseBg ??= this.Q("side-panel-close-bg");
        // PORTED_RVA: 0x5302af8
        public Button SkillsTab => _skillsTab ??= this.Q<Button>("tab-skills");
        // PORTED_RVA: 0x5302ba4
        public Button HistoryTab => _historyTab ??= this.Q<Button>("tab-history");
        // PORTED_RVA: 0x5301ad8
        public ScrollView SkillList => _skillList ??= this.Q<ScrollView>("skill-list");
        // PORTED_RVA: 0x5301b84
        public ScrollView History => _history ??= this.Q<ScrollView>("history");
        // PORTED_RVA: 0x5302c50
        public Label HistoryName => _historyName ??= this.Q<Label>("history-name");
        // PORTED_RVA: 0x5302cfc
        public Label HistoryText => _historyText ??= this.Q<Label>("history-text");
        // PORTED_RVA: 0x5302da8
        public LocalizedLabel LevelUpHint => _levelUpHint ??= this.Q<LocalizedLabel>("back-panel-hint");
        // PORTED_RVA: 0x5300758
        public Button CloseButton => _closeButton ??= this.Q<Button>("button-close");
        // PORTED_RVA: 0x5302e54
        public VisualElement UpgradeLevelHeader => _upgradeLevelHeader ??= this.Q("upgrade-level-header");
        // PORTED_RVA: 0x5302f00
        public Label UpgradeLevelFrom => _upgradeLevelFrom ??= this.Q<Label>("upgrade-level-from");
        // PORTED_RVA: 0x5302fac
        public VisualElement UpgradeLevelArrow => _upgradeLevelArrow ??= this.Q("upgrade-level-arrow");
        // PORTED_RVA: 0x5303058
        public Label UpgradeLevelTo => _upgradeLevelTo ??= this.Q<Label>("upgrade-level-to");
        // PORTED_RVA: 0x5303104
        public VisualElement UpgradeMaxBadge => _upgradeMaxBadge ??= this.Q("upgrade-max-badge");
        // PORTED_RVA: 0x53031b0
        public VisualElement UpgradeRankHeader => _upgradeRankHeader ??= this.Q("upgrade-rank-header");
        // PORTED_RVA: 0x530325c
        public VisualElement UpgradeStars => _upgradeStars ??= this.Q("upgrade-stars");
        // PORTED_RVA: 0x5303308
        public Label UpgradeRankLevel => _upgradeRankLevel ??= this.Q<Label>("upgrade-rank-level");
        // PORTED_RVA: 0x53033b4
        public Label UpgradeRankMaxLevel => _upgradeRankMaxLevel ??= this.Q<Label>("upgrade-rank-max-level");
        // PORTED_RVA: 0x5303460
        public VisualElement UpgradeStats => _upgradeStats ??= this.Q("upgrade-stats");
        // PORTED_RVA: 0x530350c
        public VisualElement UpgradeResult => _upgradeResult ??= this.Q("upgrade-result");
        // PORTED_RVA: 0x53035b8
        public LocalizedLabel UpgradeResultText => _upgradeResultText ??= this.Q<LocalizedLabel>("upgrade-result-text");
        // PORTED_RVA: 0x5303664
        public VisualElement UpgradeResultRanks => _upgradeResultRanks ??= this.Q("upgrade-result-ranks");
        // PORTED_RVA: 0x5303710
        public Label UpgradeResultFrom => _upgradeResultFrom ??= this.Q<Label>("upgrade-result-from");
        // PORTED_RVA: 0x53037bc
        public Label UpgradeResultTo => _upgradeResultTo ??= this.Q<Label>("upgrade-result-to");

        // PORTED_RVA: 0x5300dd4
        protected override void OnBind()
        {
            Info.Build();
            Damage.Build();
            Stamina.Build();
            RestoreCurrency.Build();
            CoinCurrency.Build();
            SidePanelSlide = Animations.GetGroup(CompanionViewNames.SidePanelSlideGroupId);
            UpgradeZoom = Animations.GetGroup("upgrade-zoom");
            UpgradeMainOut = Animations.GetGroup("upgrade-main-out");
            UpgradePanelIn = Animations.GetGroup("upgrade-panel-in");
            UpgradeFx = Animations.GetGroup("upgrade-fx");
            UpgradeStarPulse = Animations.GetGroup("upgrade-star-pulse");
            UpgradeStarDone = Animations.GetGroup("upgrade-star-done");
            LevelUpButtonText = LevelUpButton.Q<LocalizedLabel>("text");
            CloseButtonText = CloseButton.Q<LocalizedLabel>("text");
            SkillList.AddManipulator(new MouseDragScrollManipulator());
            History.AddManipulator(new MouseDragScrollManipulator());
            CardTemplate = FindTemplate(CompanionViewNames.CardTemplate);
            SkillSlotTemplate = FindTemplate(CompanionViewNames.SkillSlotTemplate);
            ResourceSlotTemplate = FindTemplate(CompanionViewNames.ResourceSlotTemplate);
            SkillCardTemplate = FindTemplate(CompanionViewNames.SkillCardTemplate);
        }

        // PORTED_RVA: 0x5303868
        public CompanionDialogContainer()
        {
        }
    }
}
