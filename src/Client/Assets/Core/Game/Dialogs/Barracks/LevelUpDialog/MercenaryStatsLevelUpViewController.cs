// PORTED_CLASS: Assets.Core.Game.Dialogs.Barracks.LevelUpDialog.MercenaryStatsLevelUpViewController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Barracks.LevelUpDialog
{
    public class MercenaryStatsLevelUpViewController : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Dialogs.Barracks.LevelUpDialog.MercenaryStatsLevelUpViewContainer container;
        private global::Models.Model.Mercenaries.Mercenary.IMercenary _mercenary;
        private global::Assets.Core.Manager.GameManager _manager;
        private global::System.Action _onApplyButtonClickAction;
        private readonly global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Barracks.LevelUpDialog.MercenaryStatsLevelUpStatView> _cells = new global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Barracks.LevelUpDialog.MercenaryStatsLevelUpStatView>();

        private string PrefKey
        {
            // PORTED_RVA: 0x52c3558
            get => "mercenary_" + _mercenary.Id + "_stat_data";
        }

        // PORTED_RVA: 0x52c3638
        public void Init(global::Assets.Core.Manager.GameManager manager, global::Models.Model.Mercenaries.Mercenary.IMercenary mercenary)
        {
            _manager = manager;
            _mercenary = mercenary;
            container.ApplyButton.onClick.AddListener(OnApplyButtonClickHandler);
        }

        // PORTED_RVA: 0x52c3704
        public void UpdateView(int newLevel, global::System.Action onApplyAction)
        {
            _onApplyButtonClickAction = onApplyAction;
        }

        // PORTED_RVA: 0x52c3710
        public void Clear()
        {
            foreach (var cell in _cells)
            {
                global::UnityEngine.Object.Destroy(cell.gameObject);
            }
            _cells.Clear();
        }

        // PORTED_RVA: 0x52c38ac
        private global::Assets.Core.Game.Dialogs.Barracks.LevelUpDialog.MercenaryLocalData GetNewData()
        {
            var references = _manager.References;
            var mercDesc = references.NewMercenariesDescription.Mercenaries[_mercenary.Id];
            var avatar = references.Avatars[mercDesc.AvatarId];
            var statViewDescriptions = _manager.References.NewMercenariesDescription.StatViewDescriptions;
            if (avatar == null || statViewDescriptions == null)
            {
                return default;
            }
            var data = new global::Assets.Core.Game.Dialogs.Barracks.LevelUpDialog.MercenaryLocalData
            {
                stats = new global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Barracks.LevelUpDialog.MercenaryLocalStatData>()
            };
            foreach (var stat in avatar.Stats)
            {
                if (statViewDescriptions.TryGetValue(stat.Key, out _))
                {
                    double value = stat.Value.Generate(_manager.Player, _manager.EntityContext.Arguments);
                    data.stats.Add(new global::Assets.Core.Game.Dialogs.Barracks.LevelUpDialog.MercenaryLocalStatData
                    {
                        id = stat.Key,
                        value = value
                    });
                }
            }
            return data;
        }

        // PORTED_RVA: 0x52c3ec8
        private void OnApplyButtonClickHandler()
        {
            _onApplyButtonClickAction?.Invoke();
        }

        // PORTED_RVA: 0x52c3ee4
        public MercenaryStatsLevelUpViewController() { }
    }
}
