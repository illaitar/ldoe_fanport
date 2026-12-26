// PORTED_CLASS: Assets.Core.Game.Dialogs.PlayerPerks.EffectsDialog.States.EffectsDialogPassivePerkController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Extensions;
using Assets.Core.Manager;
using Assets.Core.Models.PlayerPerks;
using Assets.Core.Models.PlayerPerks.Views;
using Extensions;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.PlayerPerks.EffectsDialog.States
{
	public class EffectsDialogPassivePerkController : ControllerBase
	{
		[Space]
		public GameObject Root;
		public Transform RootTransform;
		[Space]
		public Image Icon;
		public Image Background;
		public Image LockIcon;
		public RectTransform IconTransform;
		[Space]
		public CanvasGroup Group;
		[Space]
		public CustomText Caption;
		public CustomText Description;
		public CustomText Grade;
		private Color32 _maxGradeColor = Color.green;
		private Color32 _defaultColor = new Color32(0xff, 0xff, 0xff, 0x96);
		private PlayerPerkView _view;
		private GameManager _manager;
		private bool _initialized;

		public string PerkId
		{
			// PORTED_RVA: 0x4ee46e0
			get;
			// PORTED_RVA: 0x4ee46e8
			private set;
		}

		// PORTED_RVA: 0x4ee46f0
		public void Init(GameManager manager, PlayerPerkView view)
		{
			_view = view;
			_manager = manager;
			PerkId = _view.Id;
			Icon.sprite = _manager.LoadManager.GetSprite(_view.Icon);
			Background.SetPreparedColor(_view.BackgroundColor);
			Root.SetSafeActive(true);
			_initialized = true;
		}

		// PORTED_RVA: 0x4ee47fc
		public void UpdatePerk()
		{
			if (!_initialized)
			{
				return;
			}
			Caption.text = LocalizationManager.GetTermTranslation(_view.Caption);
			PlayerPerk perk = _manager.Player.Perks[_view.Id];
			int gradeIndex = perk.CurrentGradeIndex;
			int maxGrade = perk.Description.Grades.Count - 1;
			Grade.text = gradeIndex == 0 ? string.Empty : gradeIndex.ToString() + "/" + maxGrade.ToString();
			Grade.color = maxGrade == gradeIndex ? _maxGradeColor : _defaultColor;
			Group.alpha = gradeIndex == 0 ? 0.5f : 1f;
			LockIcon.enabled = gradeIndex == 0;
			if (gradeIndex == 0)
			{
				RootTransform.SetAsLastSibling();
			}
			string descrTerm;
			object[] descrAmounts;
			if (_view.Grades.TryGetValue(gradeIndex.ToString(), out PlayerPerkGradeView gradeView))
			{
				descrTerm = gradeView.Description;
				descrAmounts = gradeView.DescriptionAmounts;
			}
			else
			{
				descrTerm = _view.Description;
				descrAmounts = _view.DescriptionAmounts;
			}
			Description.text = string.Format(LocalizationManager.GetTermTranslation(descrTerm), descrAmounts);
		}

		// PORTED_RVA: 0x4ee4b80
		public override void Dispose()
		{
			_initialized = false;
			if (Root.activeSelf)
			{
				Root.SetActive(false);
			}
		}

		// PORTED_RVA: 0x4ee4b98
		public EffectsDialogPassivePerkController()
		{
		}
	}
}
