// PORTED_CLASS: Assets.Core.Game.Dialogs.Companions.CompanionSkillSlotController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Manager;
using Assets.Core.Models.Companions;
using Common.ReactCore;
using I2.Loc;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs.Companions
{
    internal sealed class CompanionSkillSlotController : IController
    {
        private const string ClickSound = "sounds_interface_main_click";
        private readonly GameManager _manager;
        private readonly CompanionDialogModel _model;
        private readonly CompanionSkillDescription _skill;
        private readonly CompanionSkillSlotContainer _view;
        private readonly CompanionTooltipController _tooltip;

        // PORTED_RVA: 0x53107ec
        public CompanionSkillSlotController(GameManager manager, CompanionDialogModel model, CompanionSkillDescription skill, CompanionSkillSlotContainer view)
        {
            _manager = manager;
            _model = model;
            _skill = skill;
            _view = view;
            _tooltip = new CompanionTooltipController(manager, view, GetText);
        }

        // PORTED_RVA: 0x5310910
        public void Activate()
        {
            if (_model.TryGetCompanion(out _, out CompanionViewDescription view))
            {
                CompanionEntryViewDescription skillView = view.GetSkill(_skill.Id);
                _view.Icon.style.backgroundImage = new StyleBackground(Background.FromSprite(_manager.LoadManager.GetSprite(skillView.Icon)));
            }

            _view.clicked += OnClicked;
            _tooltip.Activate();
        }

        // PORTED_RVA: 0x5310af8
        public void Deactivate()
        {
            _view.clicked -= OnClicked;
            _tooltip.Deactivate();
            _view.RemoveFromHierarchy();
        }

        // PORTED_RVA: 0x5310ba4
        public void Draw()
        {
            _view.EnableInClassList("merc-skill--locked", !IsUnlocked());
            _view.EnableInClassList("merc-skill--new", _model.Companions.IsSkillNew(_model.CompanionId, _skill.Id));
        }

        // PORTED_RVA: 0x5310c98
        private void OnClicked()
        {
            if (_tooltip.ConsumeLongPress())
            {
                return;
            }

            _manager.SoundManager.PlaySound(ClickSound);
            _model.Companions.MarkSkillSeen(_model.CompanionId, _skill.Id);
            _model.ShowSidePanel(CompanionSidePanelTab.Skills, _skill.Id);
        }

        // PORTED_RVA: 0x5310c64
        private bool IsUnlocked()
        {
            return _model.Companions.IsSkillUnlocked(_model.CompanionId, _skill.Id);
        }

        // PORTED_RVA: 0x5310d68
        // PORTED_RVA: 0x5310f30
        private (string, string) GetText()
        {
            if (!_model.TryGetCompanion(out _, out CompanionViewDescription view))
            {
                return (string.Empty, string.Empty);
            }

            CompanionEntryViewDescription skillView = view.GetSkill(_skill.Id);
            string description = CompanionTexts.SkillDescription(skillView, statId => _model.Companions.GetSkillStat(_model.CompanionId, _skill.Id, statId));
            if (!IsUnlocked())
            {
                description = description + "\n" + CompanionTexts.SkillRequirement(_skill.UnlockRank);
            }

            return (LocalizationManager.GetTermTranslation(skillView.Name, true), description);
        }
    }
}
