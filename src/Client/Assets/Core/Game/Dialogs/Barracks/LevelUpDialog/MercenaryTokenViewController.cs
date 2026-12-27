// PORTED_CLASS: Assets.Core.Game.Dialogs.Barracks.LevelUpDialog.MercenaryTokenViewController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Barracks.LevelUpDialog
{
    public class MercenaryTokenViewController : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Dialogs.Barracks.LevelUpDialog.MercenaryTokenViewContainer container;
        private global::Assets.Core.Manager.GameManager _manager;
        private readonly global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Barracks.MercenaryTokenItemView> _cells = new global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Barracks.MercenaryTokenItemView>();
        private int _selectedCount;
        private int _maxCountToSelect;
        private global::Models.Model.Mercenaries.Token.IMercenaryToken _selectedToken;
        private global::Models.Model.Mercenaries.Mercenary.IMercenary _currentMercenary;
        private global::System.Action _closeAction;
        private global::System.Action _reOpenAction;
        private global::System.Action _applyAction;

        // PORTED_RVA: 0x52c85e0
        public void Init(global::Assets.Core.Manager.GameManager manager)
        {
            _manager = manager;
            container.PlusButton.onClick.AddListener(OnPlusButtonClickHandler);
            container.MinusButton.onClick.AddListener(OnMinusButtonClickHandler);
            container.ApplyTokenButton.onClick.AddListener(OnApplyButtonClickHandler);
            container.BuyResourceButton.onClick.AddListener(OnBuyResourceClickHandler);
        }

        // PORTED_RVA: 0x52c87a0
        public void Clear()
        {
            foreach (var cell in _cells)
            {
                cell.Clear();
                global::UnityEngine.Object.Destroy(cell.gameObject);
            }
            _cells.Clear();
            container.PlusButton.onClick.RemoveListener(OnPlusButtonClickHandler);
            container.MinusButton.onClick.RemoveListener(OnMinusButtonClickHandler);
            container.ApplyTokenButton.onClick.RemoveListener(OnApplyButtonClickHandler);
            container.BuyResourceButton.onClick.AddListener(OnBuyResourceClickHandler);
        }

        // PORTED_RVA: 0x52c8aec
        public void BuildTokenListView(global::Models.Model.Mercenaries.Mercenary.IMercenary mercenary, global::System.Action onApplyAction, global::System.Action closeAction, global::System.Action reOpenAction)
        {
            _currentMercenary = mercenary;
            _applyAction = onApplyAction;
            _closeAction = closeAction;
            _reOpenAction = reOpenAction;
            foreach (var fraction in mercenary.Description.Fractions)
            {
                var tokens = _manager.Player.NewMercenaries.GetMercenaryTokensByPredicate(token => global::System.Linq.Enumerable.Contains(token.Description.Fractions, fraction));
                foreach (var token in tokens)
                {
                    var itemView = global::UnityEngine.Object.Instantiate(container.TokenItemViewPrefab, container.TokenContainer);
                    itemView.Init(_manager);
                    itemView.SetToken(token);
                    itemView.OnSelectToken += (cellView, selectedToken) =>
                    {
                        foreach (var cell in _cells)
                        {
                            cell.SetUnSelected();
                        }
                        cellView.SetSelected();
                        ResetSelectedCountView((int)selectedToken.Amount);
                        UpdateSelectedCountView();
                        _selectedToken = selectedToken;
                    };
                    _cells.Add(itemView);
                }
            }
            if (_cells.Count < 1)
            {
                ResetSelectedCountView(0);
                UpdateSelectedCountView();
                return;
            }
            _cells[0].SetSelected(true);
        }

        // PORTED_RVA: 0x52c938c
        private void ResetSelectedCountView(int maxAmount)
        {
            _selectedCount = 0;
            _maxCountToSelect = maxAmount;
            container.ApplyTokenButton.interactable = false;
        }

        // PORTED_RVA: 0x52c93b8
        private void UpdateSelectedCountView()
        {
            container.ApplyTokenCountLabel.text = _selectedCount.ToString();
            container.AddExpValueLabel.text = _selectedCount > 0
                ? string.Format("+{0}", _selectedToken.Description.ExperienceAmount * _selectedCount)
                : string.Empty;
        }

        // PORTED_RVA: 0x52c952c
        private void OnPlusButtonClickHandler()
        {
            _selectedCount = _selectedCount + 1 < _maxCountToSelect ? _selectedCount + 1 : _maxCountToSelect;
            if (_selectedCount > 0)
            {
                container.ApplyTokenButton.interactable = true;
            }
            UpdateSelectedCountView();
        }

        // PORTED_RVA: 0x52c957c
        private void OnMinusButtonClickHandler()
        {
            _selectedCount--;
            if (_selectedCount < 1)
            {
                _selectedCount = 0;
                container.ApplyTokenButton.interactable = false;
            }
            else
            {
                container.ApplyTokenButton.interactable = true;
            }
            UpdateSelectedCountView();
        }

        // PORTED_RVA: 0x52c95e0
        private async void OnApplyButtonClickHandler()
        {
            SaveCurrentStats();
            await global::Assets.Core.Models.NewMercenaries.MercenariesSender.ApplyTokens(_manager.Player, _selectedToken.Id, _selectedCount, _currentMercenary.Id);
            _applyAction?.Invoke();
        }

        // PORTED_RVA: 0x52c9688
        private void OnBuyResourceClickHandler()
        {
            var param = new global::System.Collections.Generic.Dictionary<string, object>
            {
                { "pack_id", "dota_gacha_weapon_sf" },
                { "action", _reOpenAction },
            };
            _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog("shop", param);
            _closeAction?.Invoke();
        }

        // PORTED_RVA: 0x52c97e4
        private void SaveCurrentStats()
        {
            var references = _manager.References;
            var mercDesc = references.NewMercenariesDescription.Mercenaries[_currentMercenary.Id];
            var avatar = references.Avatars[mercDesc.AvatarId];
            var statViewDescriptions = _manager.References.NewMercenariesDescription.StatViewDescriptions;
            if (avatar == null || statViewDescriptions == null)
            {
                return;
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
            string json = global::UnityEngine.JsonUtility.ToJson(data);
            global::Utils.LdoePlayerPrefs.SetInt("mercenary_" + _currentMercenary.Id + "_lastLevel", _currentMercenary.ExperienceResource.CurrentLevel);
            global::Utils.LdoePlayerPrefs.SetString("mercenary_" + _currentMercenary.Id + "_stat_data", json);
            global::Utils.LdoePlayerPrefs.Save();
        }

        // PORTED_RVA: 0x52ca034
        public MercenaryTokenViewController() { }
    }
}
