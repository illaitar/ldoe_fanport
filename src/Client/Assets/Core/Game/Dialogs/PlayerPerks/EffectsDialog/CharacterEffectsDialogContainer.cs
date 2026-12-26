// PORTED_CLASS: Assets.Core.Game.Dialogs.PlayerPerks.EffectsDialog.CharacterEffectsDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Dialogs.PlayerPerks.EffectsDialog.States;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.PlayerPerks.EffectsDialog
{
	public class CharacterEffectsDialogContainer : MonoBehaviour
	{
		[Space]
		public GameObject Root;
		[Space]
		public Button CloseButton;
		[Space]
		public List<CharacterEffectsDialogStateBase> States;

		// PORTED_RVA: 0x4ee0924
		public CharacterEffectsDialogContainer()
		{
		}
	}
}
