// PORTED_CLASS: Assets.Core.Game.Dialogs.PlayerPerks.EffectsDialog.States.PassiveEffectsDialogState
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.PlayerPerks.Views;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.PlayerPerks.EffectsDialog.States
{
	public class PassiveEffectsDialogState : CharacterEffectsDialogStateBase
	{
		public ScrollRect ScrollRect;
		public List<EffectsDialogPassivePerkController> Perks;
		private int _perksCount;

		// PORTED_RVA: 0x4ee4bd0
		public override void Init(GameManager manager, Selection<CharacterEffectsDialogStateBase> selection)
		{
			base.Init(manager, selection);
			List<string> activePerks = new List<string>();
			activePerks.AddRange(_manager.Player.PerkSlots["left"].Description.Perks);
			activePerks.AddRange(_manager.Player.PerkSlots["right"].Description.Perks);
			HashSet<string> activePerksSet = new HashSet<string>(activePerks);
			int i = 0;
			foreach (KeyValuePair<string, PlayerPerkView> perk in _manager.References.PlayerPerkViews.Perks)
			{
				if (!activePerksSet.Contains(perk.Key) && !perk.Value.IsWeaponPerk)
				{
					Perks[i].Init(_manager, perk.Value);
					_perksCount = i;
					i++;
				}
			}
			while (i < Perks.Count)
			{
				Perks[i].Dispose();
				i++;
			}
		}

		// PORTED_RVA: 0x4ee03c4
		public void SetScrollPosition(string perkId)
		{
			int index = Perks.FindIndex(item => item.PerkId == perkId);
			ScrollRect.verticalNormalizedPosition = 1f - (float)(index / 2) / (float)((_perksCount - 1) / 2);
		}

		// PORTED_RVA: 0x4ee507c
		protected override void OnActivate()
		{
			ScrollRect.verticalNormalizedPosition = 1f;
			foreach (EffectsDialogPassivePerkController perk in Perks)
			{
				perk.UpdatePerk();
			}
		}

		// PORTED_RVA: 0x4ee51bc
		protected override void OnDeactivate()
		{
		}

		// PORTED_RVA: 0x4ee51c0
		public override void Dispose()
		{
			foreach (EffectsDialogPassivePerkController perk in Perks)
			{
				perk.Dispose();
			}
			base.Dispose();
		}

		// PORTED_RVA: 0x4ee5304
		public PassiveEffectsDialogState()
		{
		}
	}
}
