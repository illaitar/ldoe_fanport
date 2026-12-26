// PORTED_CLASS: Assets.Core.Game.Dialogs.PlayerPerks.EffectsDialog.CharacterEffectsDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Dialogs.PlayerPerks.EffectsDialog.States;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Arguments;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.PlayerPerks.EffectsDialog
{
	public class CharacterEffectsDialog : DialogController
	{
		public CharacterEffectsDialogContainer Container;
		private Arguments _arguments;
		private readonly Selection<CharacterEffectsDialogStateBase> _selection = new Selection<CharacterEffectsDialogStateBase>();
		private CharacterEffectsDialogStateBase _lastState;
		private string _parentDialogId;

		// PORTED_RVA: 0x4edff70
		public override string DialogId => "character_effects";

		// PORTED_RVA: 0x4edffb0
		protected override void OnInit()
		{
			foreach (CharacterEffectsDialogStateBase state in Container.States)
			{
				state.Init(Manager, _selection);
			}
			Container.CloseButton.onClick.AddListener(OnCloseClick);
		}

		// PORTED_RVA: 0x4ee0170
		protected override GameObject GetRoot()
		{
			return Container.Root;
		}

		// PORTED_RVA: 0x4ee0188
		protected override void OnShow()
		{
			Container.Root.SetActive(true);
			_parentDialogId = GetParam<string>("parent_dialog_id");
			string perkId = GetParam<string>("perk_id");
			if (!string.IsNullOrEmpty(perkId))
			{
				_selection.Item = Container.States[1];
				((PassiveEffectsDialogState)Container.States[1]).SetScrollPosition(perkId);
			}
			else
			{
				_selection.Item = _lastState != null ? _lastState : Container.States[0];
			}

			Manager.AnalyticsManager.OpenPerksDialogWindow();
		}

		// PORTED_RVA: 0x4ee04f0
		protected override void OnHide()
		{
			_lastState = _selection.Item;
			_selection.Item = null;
			InnerDispose();
			Container.Root.SetActive(false);
		}

		// PORTED_RVA: 0x4ee05bc
		private void OnCloseClick()
		{
			Manager.SoundManager.PlaySound("sounds/interface/main_click");
			if (!string.IsNullOrEmpty(_parentDialogId))
			{
				Manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams(_parentDialogId));
			}
			else
			{
				DialogsController.HideDialog();
			}
		}

		// PORTED_RVA: 0x4ee06d0
		protected override void OnNativeReturn()
		{
			OnCloseClick();
		}

		// PORTED_RVA: 0x4ee0590
		private void InnerDispose()
		{
			Manager.ModelView.TooltipModelView.HideTooltip();
		}

		// PORTED_RVA: 0x4ee06d4
		protected override void OnDispose()
		{
			if (IsShow)
			{
				InnerDispose();
			}
			foreach (CharacterEffectsDialogStateBase state in Container.States)
			{
				state.Dispose();
			}
			Container.CloseButton.onClick.RemoveListener(OnCloseClick);
		}

		// PORTED_RVA: 0x4ee089c
		public CharacterEffectsDialog()
		{
		}
	}
}
