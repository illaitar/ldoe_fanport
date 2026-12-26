// PORTED_CLASS: Assets.Core.Game.Dialogs.PlayerPerks.EffectsDialog.States.ActiveEffectsDialogState
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.PlayerPerks;
using Assets.Core.Models.PlayerPerks.Views;

namespace Assets.Core.Game.Dialogs.PlayerPerks.EffectsDialog.States
{
	public class ActiveEffectsDialogState : CharacterEffectsDialogStateBase
	{
		public List<EffectsDialogActivePerkController> LeftButtonPerks;
		public List<EffectsDialogActivePerkController> RightButtonPerks;
		private IPlayerPerkSlot _leftSlot;
		private IPlayerPerkSlot _rightSlot;
		private Selection<string> _leftSelection = new Selection<string>();
		private Selection<string> _rightSelection = new Selection<string>();
		private Dictionary<string, List<PlayerPerkView>> _perks = new Dictionary<string, List<PlayerPerkView>>
		{
			{ "left", new List<PlayerPerkView>() },
			{ "right", new List<PlayerPerkView>() }
		};
		private IButtonViewModel _leftButton;
		private IButtonViewModel _rightButton;

		// PORTED_RVA: 0x4ee0bf8
		public override void Init(GameManager manager, Selection<CharacterEffectsDialogStateBase> selection)
		{
			base.Init(manager, selection);
			_leftSlot = _manager.Player.PerkSlots["left"];
			_rightSlot = _manager.Player.PerkSlots["right"];
			InitPerks(_leftSlot, LeftButtonPerks, _leftSelection);
			InitPerks(_rightSlot, RightButtonPerks, _rightSelection);
			_leftButton = _manager.ModelView.UiButtonsModelView.GetButton<IButtonViewModel>("left_perk_button");
			_rightButton = _manager.ModelView.UiButtonsModelView.GetButton<IButtonViewModel>("right_perk_button");
			_leftButton.CallChangeState();
			_rightButton.CallChangeState();
		}

		// PORTED_RVA: 0x4ee0fcc
		private void InitPerks(IPlayerPerkSlot perkSlot, List<EffectsDialogActivePerkController> controllers, Selection<string> selection)
		{
			int i = 0;
			foreach (string perkId in perkSlot.Description.Perks)
			{
				controllers[i].Init(_manager, _manager.References.PlayerPerkViews.Perks[perkId], selection);
				i++;
			}
			while (i < controllers.Count)
			{
				controllers[i].Dispose();
				i++;
			}
		}

		// PORTED_RVA: 0x4ee14bc
		protected override void OnActivate()
		{
			foreach (EffectsDialogActivePerkController controller in LeftButtonPerks)
			{
				controller.UpdatePerk();
			}
			foreach (EffectsDialogActivePerkController controller in RightButtonPerks)
			{
				controller.UpdatePerk();
			}
			_leftSelection.Item = _leftSlot.CurrentPerkId;
			_rightSelection.Item = _rightSlot.CurrentPerkId;
			_leftSelection.Selected += OnLeftSelected;
			_rightSelection.Selected += OnRightSelected;
		}

		// PORTED_RVA: 0x4ee1b40
		private void OnLeftSelected(Selection<string> self, string olditem, string newitem)
		{
			if (_leftSlot.CheckSetPerk(_manager.Player, newitem))
			{
				_leftSlot.SetPerk(_manager.Player, newitem);
				_leftButton.CallChangeState();
			}
		}

		// PORTED_RVA: 0x4ee1d14
		private void OnRightSelected(Selection<string> self, string olditem, string newitem)
		{
			if (_rightSlot.CheckSetPerk(_manager.Player, newitem))
			{
				_rightSlot.SetPerk(_manager.Player, newitem);
				_rightButton.CallChangeState();
			}
		}

		// PORTED_RVA: 0x4ee1ee8
		protected override void OnDeactivate()
		{
			_leftSelection.Selected -= OnLeftSelected;
			_rightSelection.Selected -= OnRightSelected;
		}

		// PORTED_RVA: 0x4ee1fdc
		public override void Dispose()
		{
			foreach (EffectsDialogActivePerkController controller in LeftButtonPerks)
			{
				controller.Dispose();
			}
			foreach (EffectsDialogActivePerkController controller in RightButtonPerks)
			{
				controller.Dispose();
			}
			base.Dispose();
		}

		// PORTED_RVA: 0x4ee22f0
		public ActiveEffectsDialogState()
		{
		}
	}
}
