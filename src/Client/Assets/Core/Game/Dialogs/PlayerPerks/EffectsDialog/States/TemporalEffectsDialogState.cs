// PORTED_CLASS: Assets.Core.Game.Dialogs.PlayerPerks.EffectsDialog.States.TemporalEffectsDialogState
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.PlayerPerks.EffectsDialog.States
{
	public class TemporalEffectsDialogState : CharacterEffectsDialogStateBase
	{
		[Space]
		public BuffsInfoController BuffsInfoController;

		// PORTED_RVA: 0x4ee5338
		public override void Init(GameManager manager, Selection<CharacterEffectsDialogStateBase> selection)
		{
			base.Init(manager, selection);
			BuffsInfoController.Init(_manager);
		}

		// PORTED_RVA: 0x4ee5360
		protected override void OnActivate()
		{
			BuffsInfoController.Rebuild();
			AttachToSyncBuffs();
		}

		// PORTED_RVA: 0x4ee5384
		private void AttachToSyncBuffs()
		{
			_manager.Player.Context.SyncModels.UserModel.BuffsModel.Updated += OnSyncBuffsUpdated;
		}

		// PORTED_RVA: 0x4ee5524
		private void DetachFromSyncBuffs()
		{
			_manager.Player.Context.SyncModels.UserModel.BuffsModel.Updated -= OnSyncBuffsUpdated;
		}

		// PORTED_RVA: 0x4ee56c4
		private void OnSyncBuffsUpdated()
		{
			BuffsInfoController.Rebuild();
		}

		// PORTED_RVA: 0x4ee56d8
		protected override void OnDeactivate()
		{
			DetachFromSyncBuffs();
		}

		// PORTED_RVA: 0x4ee56dc
		public override void Dispose()
		{
			DetachFromSyncBuffs();
			BuffsInfoController.Dispose();
			base.Dispose();
		}

		// PORTED_RVA: 0x4ee570c
		public TemporalEffectsDialogState()
		{
		}
	}
}
