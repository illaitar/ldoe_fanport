// PORTED_CLASS: Assets.Core.Game.Dialogs.Expeditions.MercenariesPanel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Expeditions
{
    public class MercenariesPanel : global::Assets.Core.Game.ControllerBase
    {
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Dialogs.Expeditions.MercenariesPanelContainer _container;
        private global::Assets.Core.Manager.GameManager _manager;
        private global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionsMercenariesPanelDescription _description;
        private global::Assets.Core.Any.IdentifiedInstanceCache<global::Assets.Core.Game.Dialogs.Expeditions.MercenariesViewDataCacheKey, global::Assets.Core.Game.Dialogs.Expeditions.MercenariesViewDataCacheValue> _mercenaryCache;
        private global::Assets.Core.Game.Dialogs.Expeditions.Expedition _currentExpedition;
        private global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionThreatsController _expeditionThreatsController;
        // PORTED_RVA: 0x519090c
        public void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionsMercenariesPanelDescription description)
        {
            _manager = manager;
            _description = description;
            _mercenaryCache = global::Assets.Core.Game.Start.SingleSyncSwitchScreen.MercenaryViewHelper.GetCache();
            _currentExpedition = new global::Assets.Core.Game.Dialogs.Expeditions.Expedition(_manager, _description);
            _currentExpedition.Activate();
            _container.TransportViewController.Init(_manager);
            _container.SetDescription(_description.DescriptionTerm);
            foreach (global::Assets.Core.Game.Dialogs.Expeditions.MercenariesBuffController buff in _container.Buffs)
            {
                buff.Init(_manager);
            }

            _expeditionThreatsController = new global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionThreatsController(_manager, _container, _currentExpedition);
            _container.StartButton.onClick.AddListener(OnStartButtonClick);
            _container.AutoTeamButton.onClick.AddListener(SetAutoTeam);
            _currentExpedition.MercenaryInSlotChanged += UpdateView;
        }

        // PORTED_RVA: 0x5190d0c
        public void Show(string currentMissionId)
        {
            _currentExpedition.SetCurrentMission(currentMissionId);
            SetTransport("start_minivan");
            for (int i = 0; i < _container.MercenariesSlots.Count && i < _currentExpedition.Slots.Count; i++)
            {
                global::Assets.Core.Game.Dialogs.Expeditions.MercenarySlot slot = _currentExpedition.Slots[i];
                _container.MercenariesSlots[i].Init(_manager, _currentExpedition, slot, slot.Description.Label, _mercenaryCache);
            }

            _container.SetRequiredGs(_currentExpedition.GetRecommendedGs().ToString(global::System.Globalization.CultureInfo.InvariantCulture));
            UpdateTeamBuffs();
            float currentGs = (float)global::System.Math.Round(
                global::Models.Model.Battler.Description.GearScoreCalculator.CalculateGearScorePack(_manager.Player.Context.SyncModels.UserEntities.UserEntity.Mercenaries));
            _container.SetCurrentGs(currentGs.ToString(global::System.Globalization.CultureInfo.InvariantCulture));
            UpdateStartButtonInteractable();
            _expeditionThreatsController.Deactivate();
            _expeditionThreatsController.Activate();
        }

        // PORTED_RVA: 0x519149c
        private void UpdateTeamBuffs()
        {
            global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryBuffDescription> buffsDesc =
                _manager.References.NewMercenariesDescription.Buffs;
            global::System.Collections.Generic.List<string> buffIds = _currentExpedition.GetCurrentBuffs();
            var buffs = new global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryBuffDescription>();
            foreach (string id in buffIds)
            {
                if (buffsDesc.TryGetValue(id, out global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryBuffDescription desc))
                {
                    buffs.Add(desc);
                }
            }

            foreach (global::Assets.Core.Game.Dialogs.Expeditions.MercenariesBuffController controller in _container.Buffs)
            {
                controller.Hide();
            }

            int index = 0;
            foreach (global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryBuffDescription buff in global::System.Linq.Enumerable.TakeWhile(buffs, _ => index < _container.Buffs.Count))
            {
                _container.Buffs[index].SetBuff(buff);
                index++;
            }
        }

        // PORTED_RVA: 0x5191bf8
        private void UpdateView()
        {
            foreach (global::Assets.Core.Game.Dialogs.Expeditions.MercenarySlotController slot in _container.MercenariesSlots)
            {
                slot.UpdateMercenaryView();
            }

            UpdateTeamBuffs();
            float currentGs = (float)global::System.Math.Round(
                global::Models.Model.Battler.Description.GearScoreCalculator.CalculateGearScorePack(_manager.Player.Context.SyncModels.UserEntities.UserEntity.Mercenaries));
            _container.SetCurrentGs(currentGs.ToString());
            UpdateStartButtonInteractable();
        }

        // PORTED_RVA: 0x5191bb4
        private void UpdateStartButtonInteractable()
        {
            _container.StartButton.interactable = _currentExpedition.IsReadyToStart;
        }

        // PORTED_RVA: 0x5191180
        private void SetTransport(string transportId)
        {
            _currentExpedition.SetCurrentTransport(transportId);
            global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryTransportDescription desc = _currentExpedition.CurrentClientTransportDescription;
            global::Assets.Core.Game.Dialogs.BattlerGarage.BattlerTransportPreviewDescription preview = _currentExpedition.CurrentTransport != null
                ? desc.GetCurrentPreview(_currentExpedition.CurrentTransport)
                : desc.Previews[0];
            _container.TransportViewController.SetupNewModel(preview);
            _container.SetTransportName(desc.Name);
        }

        // PORTED_RVA: 0x5192190
        private void OnStartButtonClick()
        {
            if (!_currentExpedition.IsReadyToStart)
            {
                return;
            }

            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            if (_currentExpedition.IsCorrectSlots)
            {
                global::Assets.Core.Game.Dialogs.OverlayDialogs.YesNoDialog dialog =
                    _manager.ModelView.DialogsModel.OverlayDialogs.Get<global::Assets.Core.Game.Dialogs.OverlayDialogs.YesNoDialog>("yes_no");
                dialog.Setup(_description.ExpeditionCantStartDilogId);
                dialog.Show();
                return;
            }

            var slots = new global::System.Collections.Generic.Dictionary<string, object>();
            for (int i = 0; i < _currentExpedition.Slots.Count; i++)
            {
                if (_currentExpedition.Slots[i].IsMercenarySet)
                {
                    slots.Add(i.ToString(), _currentExpedition.Slots[i].CurrentMercenary.Id);
                }
            }

            var args = new global::System.Collections.Generic.Dictionary<string, object>
            {
                { "mission", _currentExpedition.CurrentMission.Id },
                { "transport", _currentExpedition.CurrentTransport.Id },
                { "slots", slots }
            };
            var rewardNode = new global::System.Collections.Generic.Dictionary<string, object>
            {
                { "type", "start_server_hybrid_action" },
                { "action", "start_battler_mission" },
                { "args", args }
            };
            new global::Assets.Core.Models.DomainSpecificLanguage.Reward.StartServerHybridActionReward(rewardNode).Award(_manager.Player);
        }

        // PORTED_RVA: 0x5192914
        private void SetAutoTeam()
        {
            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            foreach (global::Assets.Core.Game.Dialogs.Expeditions.MercenarySlot slot in _currentExpedition.Slots)
            {
                slot.UnsetSetMercenaryInSlot();
            }

            foreach (global::Assets.Core.Game.Dialogs.Expeditions.MercenarySlotController slotCtrl in GetSortedSlots())
            {
                global::Models.Model.Mercenaries.Mercenary.IMercenary merc = _currentExpedition.GetMercenaryForSlot(slotCtrl);
                if (merc != null)
                {
                    slotCtrl.Slot.SetMercenaryInSlot(merc.Id);
                }
            }
        }

        // PORTED_RVA: 0x5192eb4
        private global::System.Collections.Generic.IEnumerable<global::Assets.Core.Game.Dialogs.Expeditions.MercenarySlotController> GetSortedSlots()
        {
            var list = new global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Expeditions.MercenarySlotController>(_container.MercenariesSlots);
            list.Sort(SortSlotByPriority);
            return list;
        }

        // PORTED_RVA: 0x5192fbc
        private int SortSlotByPriority(global::Assets.Core.Game.Dialogs.Expeditions.MercenarySlotController slotController1, global::Assets.Core.Game.Dialogs.Expeditions.MercenarySlotController slotController2)
        {
            int p1 = slotController1.Slot.Description.Priority;
            int p2 = slotController2.Slot.Description.Priority;
            if (p1 < p2)
            {
                return 1;
            }

            if (p2 < p1)
            {
                return -1;
            }

            return 0;
        }

        // PORTED_RVA: 0x5193008
        public void Hide()
        {
            foreach (global::Assets.Core.Game.Dialogs.Expeditions.MercenarySlotController slot in _container.MercenariesSlots)
            {
                slot.Dispose();
            }

            _expeditionThreatsController.Deactivate();
        }

        // PORTED_RVA: 0x519315c
        public override void Dispose()
        {
            _container.StartButton.onClick.RemoveListener(OnStartButtonClick);
            _container.AutoTeamButton.onClick.RemoveListener(SetAutoTeam);
            if (_currentExpedition != null)
            {
                _currentExpedition.MercenaryInSlotChanged -= UpdateView;
                _currentExpedition.Deactivate();
            }

            foreach (global::Assets.Core.Game.Dialogs.Expeditions.MercenarySlotController slot in _container.MercenariesSlots)
            {
                slot.Dispose();
            }

            _mercenaryCache.Dispose();
            _expeditionThreatsController.Deactivate();
            _container.TransportViewController.Dispose();
            foreach (global::Assets.Core.Game.Dialogs.Expeditions.MercenariesBuffController buff in _container.Buffs)
            {
                buff.Dispose();
            }
        }

        // PORTED_RVA: 0x519352c
        public MercenariesPanel() { }
    }
}
