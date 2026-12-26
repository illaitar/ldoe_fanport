// PORTED_CLASS: Assets.Core.Game.Dialogs.PlayerPerks.EffectsDialog.States.CharacterEffectsDialogStateBase
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.PlayerPerks.EffectsDialog.States
{
	public abstract class CharacterEffectsDialogStateBase : ControllerBase
	{
		[Space]
		public GameObject Root;
		[Space]
		public Image Marck;
		public Image ButtonBackground;
		[Space]
		public Button Button;
		protected GameManager _manager;
		private readonly Color32 _activeColor = new Color32(0x21, 0xec, 0xea, 0x32);
		private readonly Color32 _inactiveColor = new Color32(0, 0, 0, 0x32);
		private bool _isActive;
		private Selection<CharacterEffectsDialogStateBase> _selection;

		// PORTED_RVA: 0x4ee0e90
		public virtual void Init(GameManager manager, Selection<CharacterEffectsDialogStateBase> selection)
		{
			_manager = manager;
			_selection = selection;
			_selection.Selected += OnSelected;
			Button.onClick.AddListener(OnSelect);
		}

		// PORTED_RVA: 0x4ee4230
		private void OnSelected(Selection<CharacterEffectsDialogStateBase> self, CharacterEffectsDialogStateBase olditem, CharacterEffectsDialogStateBase newitem)
		{
			if (olditem == newitem)
			{
				return;
			}
			if (newitem == this)
			{
				Activate();
			}
			else
			{
				Deactivate();
			}
		}

		// PORTED_RVA: 0x4ee42f0
		private void Activate()
		{
			Root.SetSafeActive(true);
			Marck.enabled = true;
			ButtonBackground.SetPreparedColor(_activeColor);
			if (!_isActive)
			{
				_isActive = true;
				OnActivate();
			}
		}

		// PORTED_RVA: 0x4ee43a0
		private void Deactivate()
		{
			Marck.enabled = false;
			ButtonBackground.SetPreparedColor(_inactiveColor);
			Root.SetSafeActive(false);
			if (_isActive)
			{
				_isActive = false;
				OnDeactivate();
			}
		}

		// PORTED_RVA: 0x4ee4440
		private void OnSelect()
		{
			_selection.Item = this;
		}

		protected abstract void OnActivate();

		protected abstract void OnDeactivate();

		// PORTED_RVA: 0x4ee21e0
		public override void Dispose()
		{
			if (_selection != null)
			{
				_selection.Selected -= OnSelected;
			}
			Button.onClick.RemoveListener(OnSelect);
			Deactivate();
		}

		// PORTED_RVA: 0x4ee24c0
		protected CharacterEffectsDialogStateBase()
		{
		}
	}
}
