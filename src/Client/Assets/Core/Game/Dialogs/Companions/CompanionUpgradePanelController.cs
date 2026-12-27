// PORTED_CLASS: Assets.Core.Game.Dialogs.Companions.CompanionUpgradePanelController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Globalization;
using Assets.Core.Manager;
using Assets.Core.Models.Companions;
using Common.ReactCore;
using I2.Loc;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs.Companions
{
    internal sealed class CompanionUpgradePanelController : IController
    {
        private const string NewSkillTerm = "ui_mercenary_dialog_new_skill";
        private const string MaxLevelReachedTerm = "ui_mercenary_dialog_max_level_reached";
        private const string RankRaisedTerm = "ui_mercenary_dialog_rank_raised";
        private readonly GameManager _manager;
        private readonly CompanionDialogModel _model;
        private readonly CompanionDialogContainer _view;
        private readonly List<VisualElement> _rows = new List<VisualElement>();
        private readonly List<string> _statIds = new List<string>();
        private VisualElement _pulseStar;

        // PORTED_RVA: 0x5305374
        public CompanionUpgradePanelController(GameManager manager, CompanionDialogModel model, CompanionDialogContainer view)
        {
            _manager = manager;
            _model = model;
            _view = view;
        }

        // PORTED_RVA: 0x531419c
        public void Activate()
        {
            _view.UpgradeStats.Query<VisualElement>(null, "merc-upgrade-row").ToList(_rows);
            _model.Changed.OnCall += Draw;
            _model.UpgradeChanged.OnCall += Draw;
            Draw();
        }

        // PORTED_RVA: 0x531458c
        public void Deactivate()
        {
            _model.Changed.OnCall -= Draw;
            _model.UpgradeChanged.OnCall -= Draw;
            StopStarPulse();
            _rows.Clear();
        }

        // PORTED_RVA: 0x5314328
        private void Draw()
        {
            CompanionUpgradeResult result = _model.UpgradeResult;
            UiToolkitViewUtils.SetDisplayed(_view.UpgradeResult, _model.IsUpgrading && result >= CompanionUpgradeResult.MaxLevel);
            if (!_model.IsUpgrading || !_model.TryGetCompanion(out CompanionDescription description, out CompanionViewDescription view))
            {
                DrawStarPulse(false);
                return;
            }

            string companionId = description.Id;
            int level = _model.Companions.GetLevel(companionId);
            int rank = _model.Companions.GetRank(companionId);
            CompanionUpgrade upgrade = _model.Companions.GetUpgrade(companionId);
            bool isRankHeader = result == CompanionUpgradeResult.RankUp || (result == CompanionUpgradeResult.None && upgrade == CompanionUpgrade.Rank);
            UiToolkitViewUtils.SetDisplayed(_view.UpgradeLevelHeader, !isRankHeader);
            UiToolkitViewUtils.SetDisplayed(_view.UpgradeRankHeader, isRankHeader);
            int rowCount = isRankHeader
                ? DrawRank(description, view, level, result == CompanionUpgradeResult.RankUp ? _model.UpgradeResultFromRank : rank, result == CompanionUpgradeResult.RankUp)
                : DrawLevel(description, view, level, _model.Companions.GetMaxLevel(companionId), upgrade == CompanionUpgrade.Max, result == CompanionUpgradeResult.LevelUp);
            for (int i = 0; i < _rows.Count; i++)
            {
                UiToolkitViewUtils.SetDisplayed(_rows[i], i < rowCount);
            }

            DrawResult(result, rank);
            DrawStarPulse(isRankHeader);
        }

        // PORTED_RVA: 0x53147d0
        private void DrawStarPulse(bool isRankShown)
        {
            VisualElement nextStar = isRankShown ? _view.UpgradeStars.Q("upgrade-star-next") : null;
            if (nextStar == _pulseStar)
            {
                return;
            }

            StopStarPulse();
            _pulseStar = nextStar;
            if (_pulseStar != null)
            {
                _view.UpgradeStarPulse.Play();
            }
        }

        // PORTED_RVA: 0x53146b0
        private void StopStarPulse()
        {
            _view.UpgradeStarPulse.Stop();
            if (_pulseStar != null)
            {
                _pulseStar.style.scale = new StyleScale(StyleKeyword.Null);
            }

            _pulseStar = null;
        }

        // PORTED_RVA: 0x53148c4
        private int DrawLevel(CompanionDescription description, CompanionViewDescription view, int level, int maxLevel, bool isAtMax, bool isLevelUp)
        {
            int rank = _model.Companions.GetRank(description.Id);
            bool showDelta = !isAtMax && !isLevelUp;
            int toLevel = showDelta ? level + 1 : level;
            UiToolkitViewUtils.SetDisplayed(_view.UpgradeLevelArrow, showDelta);
            UiToolkitViewUtils.SetDisplayed(_view.UpgradeLevelTo, showDelta);
            UiToolkitViewUtils.SetText(_view.UpgradeLevelFrom, CompanionTexts.Level(level));
            UiToolkitViewUtils.SetText(_view.UpgradeLevelTo, CompanionTexts.Level(toLevel));
            bool isMaxBadge = rank >= description.MaxRank && (isAtMax || (!isLevelUp && level + 1 >= maxLevel));
            UiToolkitViewUtils.SetDisplayed(_view.UpgradeMaxBadge, isMaxBadge);

            _statIds.Clear();
            foreach (string statId in view.StatIds)
            {
                if (isAtMax)
                {
                    if (!description.TryGetStat(statId, level, rank, out _))
                    {
                        continue;
                    }
                }
                else if (!description.GetLevel(toLevel).Stats.ContainsKey(statId))
                {
                    continue;
                }

                if (_statIds.Count < _rows.Count)
                {
                    _statIds.Add(statId);
                }
            }

            for (int i = 0; i < _statIds.Count; i++)
            {
                string statId = _statIds[i];
                CompanionEntryViewDescription statView = view.GetStat(statId);
                string from = CompanionTexts.StatValue(statView, description.GetStat(statId, level, rank));
                string to = CompanionTexts.StatValue(statView, description.GetStat(statId, toLevel, rank));
                DrawRow(i, false, statView.Icon, statView.Name, showDelta ? from : null, to);
            }

            return _statIds.Count;
        }

        // PORTED_RVA: 0x5314f44
        private int DrawRank(CompanionDescription description, CompanionViewDescription view, int level, int fromRank, bool isDone)
        {
            int toRank = fromRank + 1;
            CompanionStars.Draw(_view.UpgradeStars, isDone ? toRank : fromRank, description.MaxRank, !isDone, "upgrade-star-next");
            if (isDone && _view.UpgradeStars.childCount > fromRank)
            {
                _view.UpgradeStars[fromRank].Q(null, "merc-star__burst").name = "upgrade-star-new";
            }

            UiToolkitViewUtils.SetText(_view.UpgradeRankLevel, CompanionTexts.Level(level));
            UiToolkitViewUtils.SetText(_view.UpgradeRankMaxLevel, description.GetMaxLevel(toRank).ToString(CultureInfo.InvariantCulture));
            IReadOnlyList<string> skillIds = description.GetRank(toRank).SkillIds;
            for (int i = 0; i < skillIds.Count; i++)
            {
                CompanionEntryViewDescription skillView = view.GetSkill(skillIds[i]);
                DrawRow(i, true, skillView.Icon, NewSkillTerm, null, LocalizationManager.GetTermTranslation(skillView.Name, true));
            }

            int row = skillIds.Count;
            IReadOnlyDictionary<string, double> rankStats = description.GetRank(toRank).Stats;
            foreach (string statId in view.StatIds)
            {
                if (row >= _rows.Count)
                {
                    break;
                }

                if (!description.TryGetStat(statId, level, toRank, out double toValue))
                {
                    continue;
                }

                if (!isDone && !rankStats.ContainsKey(statId))
                {
                    continue;
                }

                CompanionEntryViewDescription statView = view.GetStat(statId);
                DrawRow(row++, false, statView.Icon, statView.Name, null, CompanionTexts.StatValue(statView, toValue));
            }

            return row;
        }

        // PORTED_RVA: 0x5315884
        private void DrawRow(int index, bool isSkill, string icon, string titleTerm, string from, string to)
        {
            if (index >= _rows.Count)
            {
                return;
            }

            VisualElement row = _rows[index];
            row.EnableInClassList("merc-upgrade-row--skill", isSkill);
            DrawRowIcon(row, icon);
            row.Q<LocalizedLabel>("title").Term = titleTerm;
            bool hasFrom = from != null;
            UiToolkitViewUtils.SetDisplayed(row.Q("from"), hasFrom);
            UiToolkitViewUtils.SetDisplayed(row.Q("arrow"), hasFrom);
            UiToolkitViewUtils.SetText(row.Q<Label>("from"), from);
            UiToolkitViewUtils.SetText(row.Q<Label>("to"), to);
        }

        // PORTED_RVA: 0x5315abc
        private void DrawRowIcon(VisualElement row, string icon)
        {
            if (row.userData as string == icon)
            {
                return;
            }

            row.userData = icon;
            VisualElement iconElement = row.Q("icon");
            if (iconElement == null)
            {
                return;
            }

            iconElement.style.backgroundImage = string.IsNullOrEmpty(icon)
                ? new StyleBackground(StyleKeyword.Null)
                : new StyleBackground(_manager.LoadManager.GetSprite(icon));
        }

        // PORTED_RVA: 0x5315728
        private void DrawResult(CompanionUpgradeResult result, int rank)
        {
            if (result < CompanionUpgradeResult.MaxLevel)
            {
                return;
            }

            _view.UpgradeResultText.Term = result == CompanionUpgradeResult.RankUp ? RankRaisedTerm : MaxLevelReachedTerm;
            UiToolkitViewUtils.SetDisplayed(_view.UpgradeResultRanks, result == CompanionUpgradeResult.RankUp);
            UiToolkitViewUtils.SetText(_view.UpgradeResultFrom, _model.UpgradeResultFromRank.ToString(CultureInfo.InvariantCulture));
            UiToolkitViewUtils.SetText(_view.UpgradeResultTo, rank.ToString(CultureInfo.InvariantCulture));
        }
    }
}
