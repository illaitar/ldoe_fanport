// PORTED_CLASS: Assets.Core.Game.Dialogs.Laboratory.LaboratoryTerminalPerksDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections;
using System.Collections.Generic;
using Assets.Core.Game.UI.State;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;
using I2.Loc;
using LdoeClient.Utils;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Laboratory
{
    public class LaboratoryTerminalPerksDialog : DialogController
    {
        private enum PerksPanelsStateEnum
        {
            Empty = 0,
            List = 1,
            Confirmation = 2,
            Finished = 3,
        }

        private enum ButtonsStateEnum
        {
            Empty = 0,
            PerkIsNotClicked = 1,
            PerkIsClicked = 2,
            Confirmation = 3,
            ConfirmationInProgress = 4,
            Finished = 5,
        }

        [SerializeField]
        private LaboratoryTerminalPerksDialogContainer _container;
        private string _storageId;
        private PlayerStorageModel _storage;
        private TerminalPerksViewModel _viewModel;
        private string _sectorId;
        private LaboratoryTerminalPerksDescription _description;
        private Selection<string> _selection;
        private Arguments _arguments;
        private string _tempSelectedPerkId;
        private bool _rerollPaymentIsActivated;
        private string _fromListToSelectedAnimatorParameter;
        private string _fromSelectedToListAnimatorParameter;
        private string _fromListToSelectedForcedAnimatorParameter;
        private string _fromSelectedToListForcedAnimatorParameter;
        private Coroutine _perksRerollingCoroutine;

        // PORTED_RVA: 0x4fcefb8
        public override string DialogId => "laboratory_terminal_perks_dialog";

        // PORTED_RVA: 0x4fceff8
        protected override void OnInit()
        {
            _description = Manager.References.LaboratoryTerminalPerksDescription;
            _storageId = _description.StorageId;
            _storage = Manager.Player.PlayerStorages.GetModel(_storageId);
            _viewModel = new TerminalPerksViewModel(Manager, _storage, _description);
            _arguments.AddEntity("player", Manager.Player);
            _arguments.Set<IEntity>("location", Manager.LocationsManager.Current);
        }

        // PORTED_RVA: 0x4fcf3c0
        protected override GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x4fcf3d8
        protected override void OnShow()
        {
            _container.Root.SetActive(true);
            _sectorId = _param.GetString("sector", string.Empty);
            _tempSelectedPerkId = string.Empty;

            bool hasPerk = _viewModel.TryGetSectorPerkId(_sectorId, out string perkId);
            ManagePerksPanels(hasPerk ? PerksPanelsStateEnum.Finished : PerksPanelsStateEnum.List);
            _container.PerksPanelsAnimator.SetTrigger(hasPerk ? _fromListToSelectedForcedAnimatorParameter : _fromSelectedToListForcedAnimatorParameter);

            DefineAllSectorsThreats();
            FillEnergyPanel();
            _container.SectorName.SetText(LocalizationManager.GetTermTranslation(_description.Sectors[_sectorId].SectorName));
            FillTopPerksPanel();
            FillThreatsIcons();

            if (!hasPerk)
            {
                List<string> availablePerks = _viewModel.GetAvailablePerks(_sectorId);
                PrepareAvailablePerksList(availablePerks);
                ManageButtonsStates(ButtonsStateEnum.PerkIsNotClicked);
                _container.PerksListCaption.SetText(LocalizationManager.GetTermTranslation(_description.PerksListCaption));
                _container.PerksListDescription.SetText(LocalizationManager.GetTermTranslation(_description.PerksListInitialDescription));
                _container.PerksListTextColorState.State = 0;
            }
            else
            {
                _selection.Item = perkId;
                PrepareSelectedPerkPanel(perkId);
                ManageButtonsStates(ButtonsStateEnum.Finished);
            }

            FillThreatsDescriptionPanel();
            _container.RerollButtonText.SetText(LocalizationManager.GetTermTranslation(_description.RerollButtonTerm));
            _container.RerollButtonAmountText.SetText(GetRerollPrice());
            AttachEvents();
            Manager.SoundManager.PlaySound(_description.Sounds.DialogOpen);
        }

        // PORTED_RVA: 0x4fcf8e8
        private void DefineAllSectorsThreats()
        {
            foreach (KeyValuePair<string, SectorDescription> kvp in _description.Sectors)
            {
                if (!_viewModel.TryGetSectorThreat(kvp.Key, out _))
                {
                    string threatId = _viewModel.SelectSectorThreat(kvp.Key);
                    _viewModel.SetSectorThreat(kvp.Key, threatId);
                }
            }
        }

        // PORTED_RVA: 0x4fcfa98
        private void FillEnergyPanel()
        {
            int energy = (int)Manager.References.Amounts[_description.ReactorEnergyAmount].Amount.Generate(Manager.Player, _arguments);
            Dictionary<string, bool> availability = _viewModel.CalculateSectorsAvailability();
            foreach (KeyValuePair<string, SectorDescription> kvp in _description.Sectors)
            {
                int sectorIndex = kvp.Value.SectorIndex;
                int state;
                if (!availability[kvp.Key])
                {
                    state = 3;
                }
                else if (sectorIndex < energy)
                {
                    state = !string.IsNullOrEmpty(_tempSelectedPerkId) && energy == sectorIndex + 1 ? 1 : 0;
                }
                else
                {
                    state = 2;
                }

                _container.EnergyIcons[sectorIndex].State = state;
            }
        }

        // PORTED_RVA: 0x4fcf868
        private void ManagePerksPanels(PerksPanelsStateEnum state)
        {
            switch (state)
            {
                case PerksPanelsStateEnum.Empty:
                case PerksPanelsStateEnum.List:
                    _container.PerksPanelStateGroup.State = 0;
                    break;
                case PerksPanelsStateEnum.Confirmation:
                    _container.PerksPanelStateGroup.State = 1;
                    break;
                case PerksPanelsStateEnum.Finished:
                    _container.PerksPanelStateGroup.State = 2;
                    break;
            }
        }

        // PORTED_RVA: 0x4fd044c
        private void PrepareSelectedPerkPanel(string perkId)
        {
            if (_description.TryGetPerkDescription(perkId, out PerkDescription perkDescription))
            {
                _container.SelectedPerkControler.Init(Manager, perkId, _selection, false, perkDescription, _description);
                FillSelectedPanelStatePerkDescription(perkDescription);
            }

            _container.SelectedPanelCaption.SetText(LocalizationManager.GetTermTranslation(_description.SelectedPerkPanelCaption));

            int currentSectorIndex = _description.Sectors[_sectorId].SectorIndex;
            SectorDescription nextSector = null;
            foreach (KeyValuePair<string, SectorDescription> kvp in _description.Sectors)
            {
                if (kvp.Value.SectorIndex == currentSectorIndex + 1)
                {
                    nextSector = kvp.Value;
                    break;
                }
            }

            string descriptionText = nextSector != null
                ? string.Format(
                    LocalizationManager.GetTermTranslation(_description.SelectedPerkPanelDescription),
                    LocalizationManager.GetTermTranslation(nextSector.SectorNameShort))
                : LocalizationManager.GetTermTranslation(_description.SelectedPerkPanelFinalDescription);

            _container.SelectedPanelDescription.SetText(descriptionText);
        }

        // PORTED_RVA: 0x4fcfe68
        private void FillTopPerksPanel()
        {
            Dictionary<string, bool> availability = _viewModel.CalculateSectorsAvailability();
            foreach (KeyValuePair<string, SectorDescription> kvp in _description.Sectors)
            {
                bool isAvailable = availability[kvp.Key];
                TerminalSectorPerkController controller = _container.SectorsPerksListControllers[kvp.Value.SectorIndex];
                ThreatDescription threatDescription = null;
                if (_viewModel.TryGetSectorThreat(kvp.Key, out string threatId))
                {
                    _description.TryGetThreatDescription(threatId, out threatDescription);
                }

                if (controller.InitedController)
                {
                    controller.Dispose();
                }

                if (!isAvailable && kvp.Key != _sectorId)
                {
                    controller.Init(Manager, kvp.Key, kvp.Value.SectorIndex, null, null, TerminalSectorPerkController.PerkStateEnum.Locked, threatDescription);
                }
                else if (!_viewModel.TryGetSectorPerkId(kvp.Key, out string perkId))
                {
                    TerminalSectorPerkController.PerkStateEnum state = kvp.Key == _sectorId
                        ? TerminalSectorPerkController.PerkStateEnum.CurrentEmpty
                        : TerminalSectorPerkController.PerkStateEnum.AnotherEmpty;
                    controller.Init(Manager, kvp.Key, kvp.Value.SectorIndex, null, null, state, threatDescription);
                }
                else if (!_description.TryGetPerkDescription(perkId, out PerkDescription perkDescription))
                {
                    controller.Init(Manager, kvp.Key, kvp.Value.SectorIndex, null, null, TerminalSectorPerkController.PerkStateEnum.CurrentEmpty, threatDescription);
                }
                else
                {
                    controller.Init(Manager, kvp.Key, kvp.Value.SectorIndex, perkId, perkDescription, TerminalSectorPerkController.PerkStateEnum.Filled, threatDescription);
                }
            }
        }

        // PORTED_RVA: 0x4fd298c
        private void RunTopPerksPanelSelectionAnimation(string sectorId)
        {
            SectorDescription sector = _description.Sectors[sectorId];
            _container.SectorsPerksListControllers[sector.SectorIndex].RunSelectionAnimation();
        }

        // PORTED_RVA: 0x4fd0218
        private void FillThreatsIcons()
        {
            foreach (KeyValuePair<string, SectorDescription> kvp in _description.Sectors)
            {
                int sectorIndex = kvp.Value.SectorIndex;
                if (sectorIndex < _container.ThreatsList.Count)
                {
                    bool hasPerk = _viewModel.TryGetSectorPerkId(kvp.Key, out _);
                    _container.ThreatsList[sectorIndex].State = hasPerk ? 1 : 0;
                }
            }
        }

        // PORTED_RVA: 0x4fd0af8
        private void PrepareAvailablePerksList(List<string> availablePerks)
        {
            for (int i = 0; i < _container.AvailablePerksListControllers.Count; i++)
            {
                TerminalPerkController controller = _container.AvailablePerksListControllers[i];
                if (i < availablePerks.Count)
                {
                    string perkId = availablePerks[i];
                    if (_description.TryGetPerkDescription(perkId, out PerkDescription perkDescription))
                    {
                        controller.Dispose();
                        controller.Init(Manager, perkId, _selection, true, perkDescription, _description);
                        controller.gameObject.SetSafeActive(true);
                        continue;
                    }
                }

                controller.gameObject.SetSafeActive(false);
            }
        }

        // PORTED_RVA: 0x4fd2a30
        private void PrepareConfirmationDialog(string perkId)
        {
            if (_description.TryGetPerkDescription(perkId, out PerkDescription perkDescription))
            {
                _container.SelectedPerkControler.Init(Manager, perkId, _selection, false, perkDescription, _description);
                FillSelectedPanelStatePerkDescription(perkDescription);
            }

            _container.NotSelectedPanelCaption.SetText(LocalizationManager.GetTermTranslation(_description.SelectPerkConfirmationCaption));
        }

        // PORTED_RVA: 0x4fd28c0
        private void FillSelectedPanelStatePerkDescription(PerkDescription perkDescription)
        {
            string description = LocalizationManager.GetTermTranslation(perkDescription.Description);
            if (perkDescription.DescriptionParameters.Length != 0)
            {
                description = string.Format(description, perkDescription.DescriptionParameters);
            }
            _container.SelectedPanelPerkDescription.text = description;
        }

        // PORTED_RVA: 0x4fd2b34
        private void OnPerkClicked(Selection<string> self, string prev, string current)
        {
            if (string.IsNullOrEmpty(current))
            {
                return;
            }

            _tempSelectedPerkId = current;
            FillEnergyPanel();
            ManageButtonsStates(ButtonsStateEnum.PerkIsClicked);
            if (_description.TryGetPerkDescription(_tempSelectedPerkId, out PerkDescription perkDescription))
            {
                string description = LocalizationManager.GetTermTranslation(perkDescription.Description);
                if (perkDescription.DescriptionParameters.Length != 0)
                {
                    description = string.Format(description, perkDescription.DescriptionParameters);
                }

                _container.PerksListDescription.SetText(description);
                _container.PerksListTextColorState.State = 1;
            }

            Manager.SoundManager.PlaySound(_description.Sounds.PerkClicked);
        }

        // PORTED_RVA: 0x4fd12c4
        private void AttachEvents()
        {
            _selection.Selected += OnPerkClicked;
            _container.ApplyPerkButton.onClick.AddListener(OnApplyPerkButton);
            _container.ApplyPerkConfirmButton.onClick.AddListener(OnApplyPerkConfirmButton);
            _container.ApplyPerkDeclineButton.onClick.AddListener(OnApplyPerkDeclineButton);
            foreach (Button button in _container.ThreatsDescriptionButtons)
            {
                button.onClick.AddListener(OnThreatsDescriptionButton);
            }
            _container.ThreatsDescriptionCloseButton.onClick.AddListener(OnThreatsDescriptionCloseButton);
            _container.ThreatsDescriptionBackgroundButton.onClick.AddListener(OnThreatsDescriptionCloseButton);
            _container.RerollButton.onClick.AddListener(OnRerollButton);
            _container.RerollPanelBgButton.onClick.AddListener(OnRerollPanelBgButton);
            _container.RerollConfirmButton.onClick.AddListener(OnRerollConfirmButton);
            _container.RerollDeclineButton.onClick.AddListener(OnRerollDeclineButton);
            _container.CloseWindowButton.onClick.AddListener(OnCloseWindowButton);
            Manager.Player.ServerCommandModel.OnExecuted += OnRerollPaymentSuccess;
            Manager.Player.ServerCommandModel.OnFailExecuted += OnRerollPaymentFail;
        }

        // PORTED_RVA: 0x4fd2ca4
        private void DetachEvents()
        {
            _selection.Selected -= OnPerkClicked;
            _container.ApplyPerkButton.onClick.RemoveListener(OnApplyPerkButton);
            _container.ApplyPerkConfirmButton.onClick.RemoveListener(OnApplyPerkConfirmButton);
            _container.ApplyPerkDeclineButton.onClick.RemoveListener(OnApplyPerkDeclineButton);
            foreach (Button button in _container.ThreatsDescriptionButtons)
            {
                button.onClick.RemoveListener(OnThreatsDescriptionButton);
            }
            _container.ThreatsDescriptionCloseButton.onClick.RemoveListener(OnThreatsDescriptionCloseButton);
            _container.ThreatsDescriptionBackgroundButton.onClick.RemoveListener(OnThreatsDescriptionCloseButton);
            _container.RerollButton.onClick.RemoveListener(OnRerollButton);
            _container.RerollPanelBgButton.onClick.RemoveListener(OnRerollPanelBgButton);
            _container.RerollConfirmButton.onClick.RemoveListener(OnRerollConfirmButton);
            _container.RerollDeclineButton.onClick.RemoveListener(OnRerollDeclineButton);
            _container.CloseWindowButton.onClick.RemoveListener(OnCloseWindowButton);
            Manager.Player.ServerCommandModel.OnExecuted -= OnRerollPaymentSuccess;
            Manager.Player.ServerCommandModel.OnFailExecuted -= OnRerollPaymentFail;
        }

        // PORTED_RVA: 0x4fd33b4
        private void OnApplyPerkButton()
        {
            PrepareConfirmationDialog(_selection.Item);
            ManagePerksPanels(PerksPanelsStateEnum.Confirmation);
            ManageButtonsStates(ButtonsStateEnum.Confirmation);
            _container.PerksPanelsAnimator.ResetTrigger(_fromSelectedToListAnimatorParameter);
            _container.PerksPanelsAnimator.SetTrigger(_fromListToSelectedAnimatorParameter);
            Manager.SoundManager.PlaySound(_description.Sounds.PerkConfirmationButton);
            Manager.SoundManager.PlaySound(_description.Sounds.PerkConfirmationPanelAppearance);
        }

        // PORTED_RVA: 0x4fd34a8
        private void OnApplyPerkConfirmButton()
        {
            string perkId = _selection.Item;
            IActionDescription payAction = Manager.References.Actions[_description.PerkPayActionId];
            if (payAction.Check(Manager.Player, _arguments)
                && _description.TryGetPerkDescription(perkId, out PerkDescription perkDescription))
            {
                IRequirement perkReq = Manager.References.Requirements[perkDescription.RequirementId].Requirement;
                IRequirement threatReq;
                IReward threatReward;

                if (_viewModel.TryGetSectorThreat(_sectorId, out string threatId)
                    && _description.TryGetThreatDescription(threatId, out ThreatDescription threatDescription))
                {
                    threatReq = Manager.References.Requirements[threatDescription.RequirementId].Requirement;
                    threatReward = Manager.References.Rewards[threatDescription.RewardId].Reward;
                }
                else
                {
                    threatReq = Manager.References.Requirements["false_requirement"].Requirement;
                    threatReward = Manager.References.Rewards["null"].Reward;
                }

                if (perkReq.Check(Manager.Player, _arguments) && threatReq.Check(Manager.Player, _arguments))
                {
                    _viewModel.SetSectorPerk(_sectorId, perkId);
                    _viewModel.SetSectorThreat(_sectorId, threatId);
                    Manager.References.Rewards[perkDescription.StartRewardId].Reward.Award(Manager.Player, _arguments);
                    threatReward.Award(Manager.Player, _arguments);
                    payAction.Make(Manager.Player, _arguments);
                    _tempSelectedPerkId = string.Empty;
                    FillEnergyPanel();
                    FillTopPerksPanel();
                    PrepareSelectedPerkPanel(perkId);
                    RunTopPerksPanelSelectionAnimation(_sectorId);
                    FillThreatsIcons();
                    FillThreatsDescriptionPanel();
                    ManagePerksPanels(PerksPanelsStateEnum.Finished);
                    ManageButtonsStates(ButtonsStateEnum.Finished);
                    Manager.SoundManager.PlaySound(_description.Sounds.PerkConfirmedPanelAppearance);
                }
            }

            Manager.SoundManager.PlaySound(_description.Sounds.PerkConfirmationPanelButtonApply);
        }

        // PORTED_RVA: 0x4fd3ed8
        private void OnApplyPerkDeclineButton()
        {
            ManagePerksPanels(PerksPanelsStateEnum.List);
            ManageButtonsStates(ButtonsStateEnum.PerkIsClicked);
            _container.PerksPanelsAnimator.ResetTrigger(_fromListToSelectedAnimatorParameter);
            _container.PerksPanelsAnimator.SetTrigger(_fromSelectedToListAnimatorParameter);
            Manager.SoundManager.PlaySound(_description.Sounds.PerkConfirmationPanelButtonDecline);
        }

        // PORTED_RVA: 0x4fd3f60
        private void OnThreatsDescriptionButton()
        {
            _container.ThreatsDescriptionContainer.SetSafeActive(true);
            Manager.SoundManager.PlaySound(_description.Sounds.ThreatsDescriptionButton);
            Manager.SoundManager.PlaySound(_description.Sounds.ThreatsDescriptionPanelAppearance);
        }

        // PORTED_RVA: 0x4fd3fe0
        private void OnThreatsDescriptionCloseButton()
        {
            _container.ThreatsDescriptionContainer.SetSafeActive(false);
            Manager.SoundManager.PlaySound(_description.Sounds.ThreatsDescriptioPanelCloseButton);
        }

        // PORTED_RVA: 0x4fd0c5c
        private void FillThreatsDescriptionPanel()
        {
            foreach (KeyValuePair<string, SectorDescription> kvp in _description.Sectors)
            {
                if (_viewModel.TryGetSectorThreat(kvp.Key, out string threatId))
                {
                    if (_description.TryGetThreatDescription(threatId, out ThreatDescription threatDescription)
                        && kvp.Value.SectorIndex < _container.ThreatsDescriptionList.Count)
                    {
                        string sectorName = LocalizationManager.GetTermTranslation(kvp.Value.SectorName);
                        string threatDesc = LocalizationManager.GetTermTranslation(threatDescription.Description);
                        if (threatDescription.DescriptionParameters.Length != 0)
                        {
                            threatDesc = string.Format(threatDesc, threatDescription.DescriptionParameters);
                        }

                        bool isActive = _viewModel.TryGetSectorPerkId(kvp.Key, out _);
                        _container.ThreatsDescriptionList[kvp.Value.SectorIndex].Init(
                            sectorName,
                            threatDesc,
                            isActive,
                            Manager.LoadManager.GetSprite(threatDescription.Icon));
                    }
                }
                else if (kvp.Value.SectorIndex < _container.ThreatsDescriptionList.Count)
                {
                    _container.ThreatsDescriptionList[kvp.Value.SectorIndex].Init(
                        LocalizationManager.GetTermTranslation(kvp.Value.SectorName),
                        LocalizationManager.GetTermTranslation(_description.ThreatLockedDescriptionTerm),
                        false,
                        null);
                }
            }
        }

        // PORTED_RVA: 0x4fd4034
        private void FillRerollPanel()
        {
            _container.RerollPanelTitleText.SetText(LocalizationManager.GetTermTranslation(_description.RerollTitleTerm));
            ISyncPriceAction rerollAction = Manager.References.SyncActions[_description.RerollActionId];
            long balance = Manager.Player.Context.SyncModels.UserModel.Resources[rerollAction.GetCurrency()].Amount;
            _container.RerollPanelSubtitleText.SetText(string.Format(LocalizationManager.GetTermTranslation(_description.RerollSubtitleTerm), balance.ToString()));
            _container.RerollPanelDescriptionText.SetText(LocalizationManager.GetTermTranslation(_description.RerollDescriptionTerm));
            _container.RerollConfirmButtonText.SetText(LocalizationManager.GetTermTranslation(_description.RerollConfirmButtonTerm));
            _container.RerollConfirmButtonAmountText.SetText(GetRerollPrice());
            _container.RerollDeclineButtonText.SetText(LocalizationManager.GetTermTranslation(_description.RerollDeclineButtonTerm));
        }

        // PORTED_RVA: 0x4fd4538
        private void OnRerollButton()
        {
            FillRerollPanel();
            TriggerRerollButtonsInteractivity(true);
            _container.RerollPanel.SetSafeActive(true);
            Manager.SoundManager.PlaySound(_description.Sounds.RerollButton);
            Manager.SoundManager.PlaySound(_description.Sounds.RerollPanelAppearance);
        }

        // PORTED_RVA: 0x4fd461c
        private void OnRerollPanelBgButton()
        {
            _container.RerollPanel.SetSafeActive(false);
            Manager.SoundManager.PlaySound(_description.Sounds.RerollDecline);
        }

        // PORTED_RVA: 0x4fd4670
        private void OnRerollConfirmButton()
        {
            ISyncPriceAction rerollAction = Manager.References.SyncActions[_description.RerollActionId];
            if (!rerollAction.Check(Manager.Player))
            {
                Manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog(
                    "shop",
                    new Dictionary<string, object> { { "category", "money" } });
                return;
            }

            _rerollPaymentIsActivated = true;
            _arguments.Set("item_analytics", _sectorId);
            rerollAction.Make("laboratory_perc_reroll", Manager.Player, null, null, _arguments);
            TriggerRerollButtonsInteractivity(false);
            Manager.SoundManager.PlaySound(_description.Sounds.RerollConfirm);
        }

        // PORTED_RVA: 0x4fd45c8
        private void TriggerRerollButtonsInteractivity(bool interactable)
        {
            _container.RerollConfirmButton.interactable = interactable;
            _container.RerollDeclineButton.interactable = interactable;
        }

        // PORTED_RVA: 0x4fd49bc
        private void OnRerollDeclineButton()
        {
            _container.RerollPanel.SetSafeActive(false);
            Manager.SoundManager.PlaySound(_description.Sounds.RerollDecline);
        }

        // PORTED_RVA: 0x4fd4a10
        private void OnRerollPaymentSuccess()
        {
            if (!_rerollPaymentIsActivated)
            {
                return;
            }

            List<string> availablePerks = _viewModel.ReselectAvailablePerks(_sectorId);
            _perksRerollingCoroutine = StartCoroutine(RunPerksRerollingAnimation(availablePerks));
            Manager.SoundManager.PlaySound(_description.Sounds.RerollAnimation);
        }

        // PORTED_RVA: 0x4fd4b80
        private IEnumerator RunPerksRerollingAnimation(List<string> availablePerks)
        {
            _tempSelectedPerkId = string.Empty;
            _rerollPaymentIsActivated = false;
            _container.RerollPanel.SetSafeActive(false);
            ManageButtonsStates(ButtonsStateEnum.ConfirmationInProgress);
            _container.PerksListCaption.SetText(LocalizationManager.GetTermTranslation(_description.PerksListCaption));
            _container.PerksListDescription.SetText(LocalizationManager.GetTermTranslation(_description.PerksListInitialDescription));

            WaitForSeconds wait = new WaitForSeconds(_description.RerollAnimationTime);
            foreach (TerminalPerkController controller in _container.AvailablePerksListControllers)
            {
                controller.TriggerClickability(false);
                controller.RunHideAnimation();
            }

            yield return wait;
            PrepareAvailablePerksList(availablePerks);
            yield return null;

            foreach (TerminalPerkController controller in _container.AvailablePerksListControllers)
            {
                controller.RunShowAnimation();
            }

            yield return wait;

            foreach (TerminalPerkController controller in _container.AvailablePerksListControllers)
            {
                controller.TriggerClickability(true);
            }
            ManageButtonsStates(ButtonsStateEnum.PerkIsNotClicked);
        }

        // PORTED_RVA: 0x4fd4c30
        private void OnRerollPaymentFail()
        {
            if (!_rerollPaymentIsActivated)
            {
                return;
            }

            _rerollPaymentIsActivated = false;
            _container.RerollPanel.SetSafeActive(false);
        }

        // PORTED_RVA: 0x4fd1120
        private string GetRerollPrice()
        {
            return Manager.References.SyncActions[_description.RerollActionId]
                .SyncPrice
                .GetAmount(Manager.Player, _arguments)
                .ToString();
        }

        // PORTED_RVA: 0x4fd07b4
        private void ManageButtonsStates(ButtonsStateEnum state)
        {
            switch (state)
            {
                case ButtonsStateEnum.Empty:
                case ButtonsStateEnum.PerkIsNotClicked:
                    _container.RerollButton.interactable = true;
                    _container.RerollButton.gameObject.SetSafeActive(true);
                    _container.ApplyPerkButton.interactable = false;
                    _container.ApplyPerkButton.gameObject.SetSafeActive(true);
                    _container.ApplyPerkConfirmButton.gameObject.SetSafeActive(false);
                    _container.ApplyPerkDeclineButton.gameObject.SetSafeActive(false);
                    break;
                case ButtonsStateEnum.PerkIsClicked:
                    _container.RerollButton.interactable = true;
                    _container.RerollButton.gameObject.SetSafeActive(true);
                    _container.ApplyPerkButton.interactable = true;
                    _container.ApplyPerkButton.gameObject.SetSafeActive(true);
                    _container.ApplyPerkConfirmButton.gameObject.SetSafeActive(false);
                    _container.ApplyPerkDeclineButton.gameObject.SetSafeActive(false);
                    break;
                case ButtonsStateEnum.Confirmation:
                    _container.RerollButton.interactable = true;
                    _container.RerollButton.gameObject.SetSafeActive(false);
                    _container.ApplyPerkButton.interactable = true;
                    _container.ApplyPerkButton.gameObject.SetSafeActive(false);
                    _container.ApplyPerkConfirmButton.gameObject.SetSafeActive(true);
                    _container.ApplyPerkDeclineButton.gameObject.SetSafeActive(true);
                    break;
                case ButtonsStateEnum.ConfirmationInProgress:
                case ButtonsStateEnum.Finished:
                    _container.RerollButton.interactable = false;
                    _container.RerollButton.gameObject.SetSafeActive(true);
                    _container.ApplyPerkButton.interactable = false;
                    _container.ApplyPerkButton.gameObject.SetSafeActive(true);
                    _container.ApplyPerkConfirmButton.gameObject.SetSafeActive(false);
                    _container.ApplyPerkDeclineButton.gameObject.SetSafeActive(false);
                    break;
            }
        }

        // PORTED_RVA: 0x4fd4c60
        private void OnCloseWindowButton()
        {
            Hide();
            Manager.ModelView.DialogsModel.HideDialog();
        }

        // PORTED_RVA: 0x4fd4ca0
        protected override void OnHide()
        {
            DetachEvents();
            _container.Root.SetActive(false);
            Manager.SoundManager.PlaySound(_description.Sounds.DialogClose);
        }

        // PORTED_RVA: 0x4fd4cfc
        protected override void OnNativeReturn()
        {
            Hide();
            Manager.ModelView.DialogsModel.HideDialog();
        }

        // PORTED_RVA: 0x4fd4d3c
        protected override void OnDispose()
        {
            DetachEvents();
            _container.SelectedPerkControler.Dispose();
            foreach (TerminalPerkController controller in _container.AvailablePerksListControllers)
            {
                controller.Dispose();
            }
            foreach (TerminalSectorPerkController controller in _container.SectorsPerksListControllers)
            {
                controller.Dispose();
            }
            foreach (TerminalSectorThreatController controller in _container.ThreatsDescriptionList)
            {
                controller.Dispose();
            }

            if (_perksRerollingCoroutine != null)
            {
                StopCoroutine(_perksRerollingCoroutine);
                _perksRerollingCoroutine = null;
            }
        }

        // PORTED_RVA: 0x4fd50ec
        public LaboratoryTerminalPerksDialog()
        {
            _selection = new Selection<string>();
            _arguments = new Arguments();
            _tempSelectedPerkId = string.Empty;
            _fromListToSelectedAnimatorParameter = "toSelected";
            _fromSelectedToListAnimatorParameter = "toNormal";
            _fromListToSelectedForcedAnimatorParameter = "toSelectedForced";
            _fromSelectedToListForcedAnimatorParameter = "toNormalForced";
        }
    }
}
