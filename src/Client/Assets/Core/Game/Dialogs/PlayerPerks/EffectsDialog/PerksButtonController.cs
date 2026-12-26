// PORTED_CLASS: Assets.Core.Game.Dialogs.PlayerPerks.EffectsDialog.PerksButtonController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.PlayerPerks.EffectsDialog
{
	public class PerksButtonController : ControllerBase
	{
		[Space]
		public GameObject RootGo;
		[Space]
		public Button BuffsInfoButton;
		private GameManager _manager;

		// PORTED_RVA: 0x4ee092c
		public void Init(GameManager manager)
		{
			_manager = manager;
			BuffsInfoButton.onClick.AddListener(OnBuffsInfoButtonClick);
		}

		// PORTED_RVA: 0x4ee09d4
		private void OnBuffsInfoButtonClick()
		{
			if (_manager.ModelView.DialogsModel.CurrentDialogId != "character_effects")
			{
				_manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams("character_effects", new Dictionary<string, object>
				{
					{ "parent_dialog_id", "stats" }
				}));
			}
		}

		// PORTED_RVA: 0x4ee0b60
		public override void Dispose()
		{
			BuffsInfoButton.onClick.RemoveListener(OnBuffsInfoButtonClick);
		}

		// PORTED_RVA: 0x4ee0bf0
		public PerksButtonController()
		{
		}
	}
}
