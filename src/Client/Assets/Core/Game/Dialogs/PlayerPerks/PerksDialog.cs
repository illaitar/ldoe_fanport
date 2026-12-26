// PORTED_CLASS: Assets.Core.Game.Dialogs.PlayerPerks.PerksDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using Assets.Core.Exceptions;
using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.Actions;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.PlayerPerks;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.PlayerPerks
{
	public class PerksDialog : ModalDialogController
	{
		public Button CloseButton;
		public CanvasGroup CanvasGroup;
		public CustomText PointsCountLabel;
		public List<PerkSelectionButtonController> PerkSelectionButtons;
		[Space]
		public Button RerollButton;
		public CustomText RerollPrice;
		public AdsButtonContainer AdsButtonContainer;
		private PerksDialogDescription _viewDescription;
		private IAmount _pointsAmount;
		private IActionDescription _upgradeAction;
		private PlayerPerkDescriptions _playerPerks;
		private readonly Selection<string> _selection = new Selection<string>();
		private ISyncPrice _refreshPrice;
		private IServerCommandModel _commandModel;
		private Player _player;
		private AdsButtonController _adsButtonController;

		// PORTED_RVA: 0x4edb5b4
		protected override void OnInit()
		{
			base.OnInit();
			_player = _manager.Player;
			_commandModel = _player.ServerCommandModel;
			_viewDescription = new PerksDialogDescription(_manager.References.ContentViews["player_perks_dialog"].ParamsNode);
		}

		// PORTED_RVA: 0x4edb6b8
		protected override void OnShow()
		{
			base.OnShow();
			CanvasGroup.interactable = false;
			ConfirmButton.interactable = false;
			_playerPerks = _manager.References.PlayerPerks;
			_pointsAmount = _manager.References.Amounts[_playerPerks.PointsAmountId].Amount;
			_upgradeAction = _manager.References.Actions[_playerPerks.GetPerkActionId];
			_refreshPrice = _manager.References.SyncPrices[_playerPerks.RefreshSyncPriceId];
			_adsButtonController = new AdsButtonController(_manager, AdsButtonContainer, "revive");
			_adsButtonController.Activate();
			_player.Perks.RestoreLastRandomPerks();
			UpdatePerks(_player.Perks.CurrentLevelUpPerkIds);
			SelectPerk(_viewDescription.SelectedItem.GetLabel(_manager.Player, _manager.EntityContext.Arguments));
			UpdatePoints((int)_pointsAmount.Generate(_player));
			UpdateRefreshButton();
			Attach();
			_viewDescription.OnShowReward.Award(_manager.Player, _manager.EntityContext.Arguments);
		}

		// PORTED_RVA: 0x4edc5d4
		private void OnRerollButtonClick()
		{
			PlaySound();
			SkipUpdateCollection();
			UpdateRefreshButton();
		}

		// PORTED_RVA: 0x4edca04
		private async void OnRerollByAdsButtonClick()
		{
			if (!CheckRefreshPerksByAds())
			{
				return;
			}
			PlaySound();
			IActionDescription action = _manager.References.Actions[_playerPerks.RefreshPerksByAdsActionId];
			(bool ok, IRewardResult result) = await action.MakeAsync(_player);
			if (ok)
			{
				RefreshPerks();
				UpdateRefreshButton();
			}
			else
			{
				_ = (result.Success.IsLeft ? result.Success.AsLeft : result.Success.AsRight).ToString();
			}
		}

		// PORTED_RVA: 0x4edcaac
		private bool CheckRefreshPerksByAds()
		{
			if (_manager.References.Actions.TryGetValue(_playerPerks.RefreshPerksByAdsActionId, out IActionDescription action))
			{
				return action.Check(_player);
			}
			return false;
		}

		// PORTED_RVA: 0x4edbf64
		private void UpdateRefreshButton()
		{
			bool hasMoreThanThree = _player.Perks.HasAvailablePerksMoreThan(3);
			bool requirementMet = _viewDescription.RerollRequirement.Check(_manager.Player, _manager.EntityContext.Arguments);
			RerollButton.gameObject.SetSafeActive(hasMoreThanThree && _commandModel.IsEmpty);
			RerollButton.interactable = requirementMet;
			if (!hasMoreThanThree)
			{
				_adsButtonController.SetInteractable(false);
				return;
			}
			_adsButtonController.SetInteractable(requirementMet && CheckRefreshPerksByAds());
			RerollPrice.text = _refreshPrice.GetAmount(_player).ToString(CultureInfo.InvariantCulture);
		}

		// PORTED_RVA: 0x4edc650
		private void SkipUpdateCollection()
		{
			if (!_player.ServerCommandModel.IsEmpty)
			{
				return;
			}
			if (!_refreshPrice.Check(_player))
			{
				Hide();
				_manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog("shop", new Dictionary<string, object>
				{
					{ "category", "money" }
				});
			}
			else
			{
				RerollPerksCommand command = new RerollPerksCommand("perks", _player, _refreshPrice);
				_player.ServerCommandModel.OnExecuted += OnExecuted;
				_player.ServerCommandModel.AddAction(command);
			}
		}

		// PORTED_RVA: 0x4edcbbc
		private void OnExecuted()
		{
			_player.ServerCommandModel.OnExecuted -= OnExecuted;
			UpdatePerks(_player.Perks.CurrentLevelUpPerkIds);
		}

		// PORTED_RVA: 0x4edcccc
		private void RefreshPerks()
		{
			IReadOnlyList<string> previousPerks = _player.Perks.CurrentLevelUpPerkIds;
			_player.Perks.SetNextRandomPerks();
			DebugSendErrorIfPerksEquals(previousPerks, _player.Perks.CurrentLevelUpPerkIds);
			UpdatePerks(_player.Perks.CurrentLevelUpPerkIds);
		}

		// PORTED_RVA: 0x4edcd38
		private void DebugSendErrorIfPerksEquals(IReadOnlyList<string> previousPerks, IReadOnlyList<string> currentPerks)
		{
			if (previousPerks.SequenceEqual(currentPerks))
			{
				string message = "New random perks are identical to previous: " + currentPerks.ToBeautifiedString();
				string stackTrace = new StackTrace().ToString();
				CrashlyticsManager.LogException(new FirstCustomException("[perks]", message, stackTrace));
			}
		}

		// PORTED_RVA: 0x4edbb90
		private void UpdatePerks(IReadOnlyList<string> perkIds)
		{
			if (perkIds.Count < 1)
			{
				_selection.Item = null;
				return;
			}
			for (int i = 0; i < PerkSelectionButtons.Count; i++)
			{
				if (i < perkIds.Count)
				{
					PerkSelectionButtons[i].Init(_manager, _selection);
					PerkSelectionButtons[i].Show(perkIds[i], i);
				}
				else
				{
					PerkSelectionButtons[i].Dispose();
				}
			}
			_selection.Item = null;
		}

		// PORTED_RVA: 0x4edbda0
		private void SelectPerk(string perkId)
		{
			_selection.Item = _player.Perks.CurrentLevelUpPerkIds.Contains(perkId) ? perkId : null;
			SetSelectItemState(_selection.Item != null);
		}

		// PORTED_RVA: 0x4edbe5c
		private void UpdatePoints(int amount)
		{
			string caption = LocalizationManager.GetTermTranslation("ui_perk_cards_points_caption") + " {0}";
			PointsCountLabel.text = string.Format(caption, amount);
		}

		// PORTED_RVA: 0x4edd0dc
		private void OnSelect(Selection<string> self, string oldItem, string newItem)
		{
			SetSelectItemState(newItem != null);
		}

		// PORTED_RVA: 0x4edd04c
		private void SetSelectItemState(bool isPerkSelected)
		{
			ConfirmButton.interactable = isPerkSelected;
			if (isPerkSelected)
			{
				_player.AddStateTrigger("perk_selected");
			}
			else
			{
				_player.RemoveStateTrigger("perk_selected");
			}
		}

		// PORTED_RVA: 0x4edd0e8
		protected override void OnConfirmButtonClick()
		{
			if (_selection.Item == null)
			{
				return;
			}
			PlaySound();
			PlayerPerk perk = _player.Perks[_selection.Item];
			CrashlyticsManager.GetPerk(perk);
			if (_pointsAmount.Generate(_player) <= 0.0)
			{
				return;
			}
			if (perk.CurrentGradeIndex == perk.Description.Grades.Count - 1)
			{
				return;
			}
			perk.Upgrade(_player);
			_player.Perks.SetNextRandomPerks();
			if (_upgradeAction.Check(_player))
			{
				_upgradeAction.Make(_player);
			}
			double points = _pointsAmount.Generate(_player);
			if (points <= 0.0)
			{
				BlockInteraction();
				return;
			}
			UpdatePoints((int)points);
			UpdateRefreshButton();
			UpdatePerks(_player.Perks.CurrentLevelUpPerkIds);
		}

		// PORTED_RVA: 0x4edced8
		private void BlockInteraction()
		{
			_selection.Item = null;
			foreach (PerkSelectionButtonController button in PerkSelectionButtons)
			{
				button.Enabled(false);
			}
			OnBackgroundButtonClick();
		}

		// PORTED_RVA: 0x4edd4b8
		protected override void OnNativeReturn()
		{
			OnBackgroundButtonClick();
		}

		// PORTED_RVA: 0x4edd4c8
		protected override void OnShown()
		{
			base.OnShown();
			int points = (int)_pointsAmount.Generate(_player);
			CanvasGroup.interactable = points > 0;
		}

		// PORTED_RVA: 0x4edd5a8
		protected override void OnHide()
		{
			base.OnHide();
			Detach();
			_adsButtonController.Deactivate();
		}

		// PORTED_RVA: 0x4edc27c
		private void Attach()
		{
			_selection.Selected += OnSelect;
			_manager.ModelView.SecondsRate.OnTick += OnSecondRateTick;
			_adsButtonController.Clicked += OnRerollByAdsButtonClick;
			CloseButton.onClick.AddListener(OnNativeReturn);
			RerollButton.onClick.AddListener(OnRerollButtonClick);
			_commandModel.OnActionAdded += OnActionAdded;
			_commandModel.OnActionClear += OnActionClear;
		}

		// PORTED_RVA: 0x4edd9f4
		private void OnSecondRateTick()
		{
			UpdateRefreshButton();
		}

		// PORTED_RVA: 0x4edd5d8
		private void Detach()
		{
			_selection.Selected -= OnSelect;
			_player.RemoveStateTrigger("perk_selected");
			_manager.ModelView.SecondsRate.OnTick -= OnSecondRateTick;
			if (_adsButtonController != null)
			{
				_adsButtonController.Clicked -= OnRerollByAdsButtonClick;
			}
			CloseButton.onClick.RemoveListener(OnNativeReturn);
			RerollButton.onClick.RemoveListener(OnRerollButtonClick);
			_commandModel.OnExecuted -= OnExecuted;
			_commandModel.OnActionAdded -= OnActionAdded;
			_commandModel.OnActionClear -= OnActionClear;
		}

		// PORTED_RVA: 0x4edd9f8
		private void InnerDispose()
		{
			Detach();
			if (_adsButtonController != null)
			{
				_adsButtonController.Deactivate();
			}
			CanvasGroup.interactable = false;
			foreach (PerkSelectionButtonController button in PerkSelectionButtons)
			{
				button.Dispose();
			}
		}

		// PORTED_RVA: 0x4eddb58
		private void OnActionClear()
		{
			_commandModel.OnExecuted -= OnExecuted;
			UpdateRefreshButton();
		}

		// PORTED_RVA: 0x4eddc58
		private void OnActionAdded(IClientCommand command)
		{
			UpdateRefreshButton();
		}

		// PORTED_RVA: 0x4eddc54
		private void UpdateView()
		{
			UpdateRefreshButton();
		}

		// PORTED_RVA: 0x4edc5f4
		private void PlaySound()
		{
			_manager.SoundManager.PlaySound("sounds/interface/main_click");
		}

		// PORTED_RVA: 0x4eddc5c
		public override void Dispose()
		{
			InnerDispose();
			base.Dispose();
		}

		// PORTED_RVA: 0x4eddc78
		protected override IAwaiter<(bool, object)> GetResult()
		{
			return CompletedAwaiter.Default<(bool, object)>();
		}

		// PORTED_RVA: 0x4eddd0c
		public PerksDialog()
		{
		}
	}
}
