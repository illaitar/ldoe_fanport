// PORTED_CLASS: Assets.Core.Game.Dialogs.Barracks.LevelUpDialog.StatsState.MercenaryStatsLevelUpController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Extensions;

namespace Assets.Core.Game.Dialogs.Barracks.LevelUpDialog.StatsState
{
    public class MercenaryStatsLevelUpController : global::Assets.Core.Game.ControllerBase
    {
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Dialogs.Barracks.LevelUpDialog.StatsState.MercenaryStatsLevelUpContainer _container;
        private global::Assets.Core.Manager.GameManager _manager;
        private global::Models.Model.Mercenaries.Mercenary.IMercenary _currentMercenary;
        private global::System.Collections.Generic.Dictionary<string, double> _mercenaryStatsData;
        private readonly global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Barracks.LevelUpDialog.MercenaryStatsLevelUpStatView> _cells = new global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Barracks.LevelUpDialog.MercenaryStatsLevelUpStatView>();
        private global::Assets.Core.Game.Dialogs.Barracks.LevelUpDialog.MercenaryStatsLevelUpStatView _statViewPrefab;
        private int _mercenaryLevel;
        private int _mercenaryGrade;
        private global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryDescription _currentMercenaryDescription;
        private global::Assets.Core.Game.Dialogs.Barracks.BarracksMercenaryViewDescription _viewDescription;
        public event global::System.Action OnConfirmed;

        // PORTED_RVA: 0x52ca9f4
        public void Init(global::Assets.Core.Manager.GameManager manager, global::Models.Model.Mercenaries.Mercenary.IMercenary currentMercenary, global::Assets.Core.Game.Dialogs.Barracks.BarracksMercenaryViewDescription viewDescription)
        {
            if (InitedController)
            {
                return;
            }
            CallInited();
            _manager = manager;
            _currentMercenary = currentMercenary;
            _viewDescription = viewDescription;
            _currentMercenaryDescription = _manager.References.NewMercenariesDescription.Mercenaries[_currentMercenary.Id];
            _mercenaryLevel = _currentMercenary.ExperienceResource.CurrentLevel;
            _mercenaryGrade = _currentMercenary.Grade.Value;
            _mercenaryStatsData = new global::System.Collections.Generic.Dictionary<string, double>();
            _mercenaryStatsData = GetNewStatsData();
            _statViewPrefab = _manager.LoadManager.GetLoader(global::Assets.Core.Manager.LoaderType.Other).GetComponent<global::Assets.Core.Game.Dialogs.Barracks.LevelUpDialog.MercenaryStatsLevelUpStatView>("prefab_MercenaryStatsLevelUpStatView");
            _manager.Player.NewMercenaries.CollectionUpdated += OnMercenariesUpdated;
            _container.ConfirmButton.onClick.AddListener(OnConfirmButtonClickHandler);
        }

        // PORTED_RVA: 0x52cb408
        private void OnMercenariesUpdated()
        {
            if (_mercenaryLevel == _currentMercenary.ExperienceResource.CurrentLevel && _mercenaryGrade == _currentMercenary.Grade.Value)
            {
                return;
            }
            int oldGradeLevel = _mercenaryGrade;
            var newStats = GetNewStatsData();
            _mercenaryLevel = _currentMercenary.ExperienceResource.CurrentLevel;
            _mercenaryGrade = _currentMercenary.Grade.Value;
            if (oldGradeLevel < _mercenaryGrade)
            {
                _container.NewLevelText.text = string.Format(
                    global::I2.Loc.LocalizationManager.GetTermTranslation(_viewDescription.LevelUpDialogNewMaxLevelStatsTitleTerm),
                    _currentMercenary.ExperienceResource.MaximumLevel + 1);
            }
            else
            {
                _container.NewLevelText.text = string.Format(
                    global::I2.Loc.LocalizationManager.GetTermTranslation(_viewDescription.LevelUpDialogNewLevelStatsTitleTerm),
                    _mercenaryLevel + 1);
            }
            UpdatePerkView(oldGradeLevel);
            Clear();
            foreach (var stat in newStats)
            {
                if (!_mercenaryStatsData.TryGetValue(stat.Key, out double oldValue))
                {
                    oldValue = 0.0;
                }
                if (oldValue != stat.Value)
                {
                    var cell = global::UnityEngine.Object.Instantiate(_statViewPrefab, _container.StatsRoots);
                    cell.ReloadView(_manager, oldValue, stat.Value, stat.Key);
                    _cells.Add(cell);
                }
            }
            _mercenaryStatsData.Clear();
            _mercenaryStatsData = newStats;
        }

        // PORTED_RVA: 0x52cbb04
        private void UpdatePerkView(int oldGradeLevel)
        {
            if (_mercenaryGrade == oldGradeLevel)
            {
                _container.PerkGo.SetSafeActive(false);
                return;
            }
            if (oldGradeLevel < 0 || oldGradeLevel >= _currentMercenaryDescription.GradesDescription.Count)
            {
                return;
            }
            var grade = _currentMercenaryDescription.GradesDescription[oldGradeLevel];
            if (string.IsNullOrEmpty(grade.PerkTerm))
            {
                _container.PerkGo.SetSafeActive(false);
                return;
            }
            var sprite = _manager.LoadManager.GetSprite(grade.PerkIcon);
            _container.UpdatePerk(grade.PerkTerm, grade.PerkNameTerm, sprite);
        }

        // PORTED_RVA: 0x52cbcd4
        private void Clear()
        {
            foreach (var cell in _cells)
            {
                global::UnityEngine.Object.Destroy(cell.gameObject);
            }
            _cells.Clear();
        }

        // PORTED_RVA: 0x52cbe70
        private void OnConfirmButtonClickHandler()
        {
            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            OnConfirmed?.Invoke();
        }

        // PORTED_RVA: 0x52cae0c
        private global::System.Collections.Generic.Dictionary<string, double> GetNewStatsData()
        {
            var result = new global::System.Collections.Generic.Dictionary<string, double>();
            var references = _manager.References;
            var mercDesc = references.NewMercenariesDescription.Mercenaries[_currentMercenary.Id];
            var avatar = references.Avatars[mercDesc.AvatarId];
            var statViewDescriptions = _manager.References.NewMercenariesDescription.StatViewDescriptions;
            if (avatar == null || statViewDescriptions == null)
            {
                return result;
            }
            foreach (var stat in avatar.Stats)
            {
                if (statViewDescriptions.TryGetValue(stat.Key, out var statViewDescription))
                {
                    double value = stat.Value.Generate(_manager.Player, _manager.EntityContext.Arguments);
                    result.Add(stat.Key, global::System.Math.Round(value * (double)statViewDescription.AmountAdditionalMultiplier, 2));
                }
            }
            return result;
        }

        // PORTED_RVA: 0x52cbef0
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }
            CallDisposed();
            _manager.Player.NewMercenaries.CollectionUpdated -= OnMercenariesUpdated;
            _container.ConfirmButton.onClick.RemoveListener(OnConfirmButtonClickHandler);
            Clear();
        }

        // PORTED_RVA: 0x52cc020
        public MercenaryStatsLevelUpController() { }
    }
}
