// PORTED_CLASS: Assets.Core.Game.Dialogs.Companions.CompanionSidePanelController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Manager;
using Assets.Core.Models.Companions;
using Common.ReactCore;
using I2.Loc;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs.Companions
{
    internal sealed class CompanionSidePanelController : IController
    {
        private const string ClickSound = "sounds_interface_main_click";
        private const int MaxScrollAttempts = 20;
        private readonly GameManager _manager;
        private readonly CompanionDialogModel _model;
        private readonly CompanionDialogContainer _view;
        private readonly Dictionary<string, VisualElement> _skillCards = new Dictionary<string, VisualElement>();
        private string _companionId;
        private bool? _isOpen;
        private IVisualElementScheduledItem _scrollStep;

        // PORTED_RVA: 0x5305494
        public CompanionSidePanelController(GameManager manager, CompanionDialogModel model, CompanionDialogContainer view)
        {
            _manager = manager;
            _model = model;
            _view = view;
        }

        // PORTED_RVA: 0x530e564
        public void Activate()
        {
            _view.SidePanelButton.clicked += OnCloseClicked;
            _view.SidePanelCloseBg.RegisterCallback<ClickEvent>(OnCloseBgClicked);
            _view.SkillsTab.clicked += OnSkillsTabClicked;
            _view.HistoryTab.clicked += OnHistoryTabClicked;
            _model.Changed.OnCall += Draw;
            _model.SidePanelChanged.OnCall += OnSidePanelChanged;
            _view.SidePanelSlide.Complete += OnSlideComplete;
            Draw();
        }

        // PORTED_RVA: 0x530e958
        public void Deactivate()
        {
            _view.SidePanelButton.clicked -= OnCloseClicked;
            _view.SidePanelCloseBg.UnregisterCallback<ClickEvent>(OnCloseBgClicked);
            _view.SkillsTab.clicked -= OnSkillsTabClicked;
            _view.HistoryTab.clicked -= OnHistoryTabClicked;
            _model.Changed.OnCall -= Draw;
            _model.SidePanelChanged.OnCall -= OnSidePanelChanged;
            _view.SidePanelSlide.Complete -= OnSlideComplete;
            StopScrollStep();
            _view.SidePanelSlide.StopAndReset();
            _view.SidePanel.RemoveFromClassList("merc-side-panel--open");
            _isOpen = null;
            ClearSkillCards();
        }

        // PORTED_RVA: 0x530eed4
        private void OnCloseClicked()
        {
            _manager.SoundManager.PlaySound(ClickSound);
            _model.ShowSidePanel(CompanionSidePanelTab.None);
        }

        // PORTED_RVA: 0x530ef44
        private void OnCloseBgClicked(ClickEvent evt)
        {
            OnCloseClicked();
        }

        // PORTED_RVA: 0x530ef48
        private void OnSkillsTabClicked()
        {
            SwitchTab(CompanionSidePanelTab.Skills);
        }

        // PORTED_RVA: 0x530efe4
        private void OnHistoryTabClicked()
        {
            SwitchTab(CompanionSidePanelTab.History);
        }

        // PORTED_RVA: 0x530ef50
        private void SwitchTab(CompanionSidePanelTab tab)
        {
            if (_model.SidePanelTab == tab)
            {
                return;
            }

            _manager.SoundManager.PlaySound(ClickSound);
            _model.ShowSidePanel(tab);
        }

        // PORTED_RVA: 0x530efec
        private void OnSidePanelChanged()
        {
            Draw();
            ScrollToFocus();
        }

        // PORTED_RVA: 0x530e830
        private void Draw()
        {
            CompanionSidePanelTab tab = _model.SidePanelTab;
            DrawOpen(tab != CompanionSidePanelTab.None);
            if (tab == CompanionSidePanelTab.None)
            {
                return;
            }

            _view.SkillsTab.EnableInClassList("merc-tab--active", tab == CompanionSidePanelTab.Skills);
            _view.HistoryTab.EnableInClassList("merc-tab--active", tab == CompanionSidePanelTab.History);
            UiToolkitViewUtils.SetDisplayed(_view.SkillList, tab == CompanionSidePanelTab.Skills);
            UiToolkitViewUtils.SetDisplayed(_view.History, tab == CompanionSidePanelTab.History);
            if (_companionId != _model.CompanionId)
            {
                CreateSkillCards();
            }

            DrawSkillCards();
            DrawHistory();
        }

        // PORTED_RVA: 0x530f2bc
        private void DrawOpen(bool isOpen)
        {
            if (_isOpen.HasValue && _isOpen.Value == isOpen)
            {
                return;
            }

            bool immediately = !_isOpen.HasValue;
            _isOpen = isOpen;
            UiToolkitViewUtils.SetDisplayed(_view.SidePanelCloseBg, isOpen);
            if (isOpen)
            {
                _view.SidePanel.AddToClassList("merc-side-panel--open");
                _view.SidePanelSlide.Play(immediately);
            }
            else
            {
                _view.SidePanelSlide.PlayInvert(immediately);
                if (immediately)
                {
                    _view.SidePanel.RemoveFromClassList("merc-side-panel--open");
                }
            }
        }

        // PORTED_RVA: 0x531011c
        private void OnSlideComplete()
        {
            if (_isOpen == false)
            {
                _view.SidePanel.RemoveFromClassList("merc-side-panel--open");
            }
        }

        // PORTED_RVA: 0x530ffd4
        private void DrawHistory()
        {
            if (!_model.TryGetCompanion(out _, out CompanionViewDescription view))
            {
                return;
            }

            UiToolkitViewUtils.SetText(_view.HistoryName, LocalizationManager.GetTermTranslation(view.Name, true)?.ToUpper());
            UiToolkitViewUtils.SetText(_view.HistoryText, LocalizationManager.GetTermTranslation(view.Description, true));
        }

        // PORTED_RVA: 0x530f410
        // PORTED_RVA: 0x53104c4
        private void CreateSkillCards()
        {
            ClearSkillCards();
            _companionId = _model.CompanionId;
            if (_view.SkillCardTemplate == null || !_model.TryGetCompanion(out CompanionDescription description, out CompanionViewDescription view))
            {
                return;
            }

            foreach (CompanionSkillDescription skill in description.Skills.Values.OrderBy(s => s.UnlockRank))
            {
                VisualElement card = UiToolkitViewUtils.Clone(_view.SkillCardTemplate, _view.SkillList);
                CompanionEntryViewDescription skillView = view.GetSkill(skill.Id);
                VisualElement icon = card.Q("icon");
                if (icon != null)
                {
                    icon.style.backgroundImage = string.IsNullOrEmpty(skillView.Icon)
                        ? new StyleBackground(StyleKeyword.Null)
                        : new StyleBackground(_manager.LoadManager.GetSprite(skillView.Icon));
                }

                UiToolkitViewUtils.SetText(card.Q<Label>("name"), LocalizationManager.GetTermTranslation(skillView.Name, true)?.ToUpper());
                LocalizedLabel typeLabel = card.Q<LocalizedLabel>("type");
                if (typeLabel != null)
                {
                    typeLabel.Term = skillView.Format;
                }

                UiToolkitViewUtils.SetDisplayed(typeLabel, !string.IsNullOrEmpty(skillView.Format));
                UiToolkitViewUtils.SetText(card.Q<Label>("requirement"), CompanionTexts.SkillRequirement(skill.UnlockRank));
                _skillCards[skill.Id] = card;
            }
        }

        // PORTED_RVA: 0x530fc60
        // PORTED_RVA: 0x53104d8
        private void DrawSkillCards()
        {
            if (!_model.TryGetCompanion(out CompanionDescription description, out CompanionViewDescription view))
            {
                return;
            }

            foreach (KeyValuePair<string, VisualElement> pair in _skillCards)
            {
                string skillId = pair.Key;
                VisualElement card = pair.Value;
                card.EnableInClassList("merc-skill-card--locked", !_model.Companions.IsSkillUnlocked(_model.CompanionId, skillId));
                UiToolkitViewUtils.SetText(
                    card.Q<Label>("description"),
                    CompanionTexts.SkillDescription(view.GetSkill(skillId), statId => _model.Companions.GetSkillStat(_model.CompanionId, skillId, statId)));
            }
        }

        // PORTED_RVA: 0x530ed40
        private void ClearSkillCards()
        {
            _skillCards.Clear();
            _view.SkillList.Clear();
        }

        // PORTED_RVA: 0x530f004
        // PORTED_RVA: 0x5310514
        private void ScrollToFocus()
        {
            StopScrollStep();
            if (_model.SidePanelTab == CompanionSidePanelTab.None)
            {
                return;
            }

            ScrollView scrollView = _model.SidePanelTab == CompanionSidePanelTab.Skills ? _view.SkillList : _view.History;
            scrollView.scrollOffset = Vector2.zero;
            if (string.IsNullOrEmpty(_model.FocusedSkillId) || !_skillCards.TryGetValue(_model.FocusedSkillId, out VisualElement card))
            {
                return;
            }

            int attempts = 0;
            _scrollStep = scrollView.schedule.Execute(() =>
            {
                float viewportHeight = scrollView.contentViewport.layout.height;
                float cardHeight = card.layout.height;
                if (viewportHeight > 0f && cardHeight > 0f)
                {
                    float maxOffset = Mathf.Max(0f, scrollView.contentContainer.layout.height - viewportHeight);
                    float targetY = Mathf.Clamp(card.layout.y, 0f, maxOffset);
                    scrollView.scrollOffset = new Vector2(0f, targetY);
                    if (Mathf.Abs(scrollView.scrollOffset.y - targetY) < 1f)
                    {
                        StopScrollStep();
                        return;
                    }
                }

                if (++attempts >= MaxScrollAttempts)
                {
                    StopScrollStep();
                }
            }).Every(0L);
        }

        // PORTED_RVA: 0x530ec90
        private void StopScrollStep()
        {
            _scrollStep?.Pause();
            _scrollStep = null;
        }
    }
}
