// PORTED_CLASS: Assets.Core.Game.Dialogs.PlayerPerks.PerkRequiredDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Models.PlayerPerks;
using Assets.Core.Models.PlayerPerks.Views;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.PlayerPerks
{
	public class PerkRequiredDialog : OkNotifyDialog
	{
		[Space]
		public Image Icon;
		public Image Background;
		[Space]
		public Transform IconTransform;
		[Space]
		public CustomText Caption;
		public CustomText Description;
		private PlayerPerkView _playerPerkView;

		// PORTED_RVA: 0x4eda448
		public void Setup(PlayerPerkView view)
		{
			_playerPerkView = view;
			Icon.sprite = _manager.LoadManager.GetSprite(view.Icon);
			Icon.SetNativeSize();
			Background.SetPreparedColor(view.BackgroundColor);
			Caption.text = "\"" + LocalizationManager.GetTermTranslation(view.Caption) + "\"";
			PlayerPerk perk = _manager.Player.Perks[view.Id];
			string descrTerm;
			object[] descrAmounts;
			if (view.Grades.TryGetValue(perk.CurrentGradeIndex.ToString(), out PlayerPerkGradeView gradeView))
			{
				descrTerm = gradeView.Description;
				descrAmounts = gradeView.DescriptionAmounts;
			}
			else
			{
				descrTerm = view.Description;
				descrAmounts = view.DescriptionAmounts;
			}
			Description.text = string.Format(LocalizationManager.GetTermTranslation(descrTerm), descrAmounts);
		}

		// PORTED_RVA: 0x4eda6d4
		public PerkRequiredDialog()
		{
		}
	}
}
